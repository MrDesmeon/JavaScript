$(document).ready(function () {
  const STORAGE_KEY = 'space_app_current_section';
  const $track = $('#sections-track');
  const $sections = $('.page-section');
  const $dots = $('.nav-dot');
  const $currentNum = $('#current-section-num');
  const $totalNum = $('#total-section-num');
  const $progress = $('#scroll-progress');

  const totalSections = $sections.length;
  let currentSection = 0;
  let isAnimating = false;
  const layers = $sections.toArray().map(section =>
    Array.from(section.querySelectorAll('.parallax-layer'), el => ({ el, speed: Number(el.dataset.speed) }))
  );
  let frame = 0;
  let pointerX = 0;
  let pointerY = 0;

  let planetsData = [];
  let isLoadingPlanets = false;
  let isLoadingMissions = false;
  let isSubmittingForm = false;

  $totalNum.text(totalSections);

  function goToSection(index, immediate = false) {
    if (index < 0 || index >= totalSections) {
      return;
    }
    if (!immediate && (isAnimating || index === currentSection)) {
      return;
    }

    resetParallax();
    const previous = currentSection;
    currentSection = index;
    localStorage.setItem(STORAGE_KEY, String(currentSection));

    $sections.removeClass('active').eq(currentSection).addClass('active');
    $dots.removeClass('active').eq(currentSection).addClass('active');
    $currentNum.text(currentSection + 1);
    $('#stat-saved-section').text(currentSection + 1);

    const progressPercent = ((currentSection + 1) / totalSections) * 100;
    $progress.css('width', progressPercent + '%');

    const transform = `translateY(${-index * 100}%)`;
    $track.css('transform', transform);
    if (!immediate && !window.matchMedia('(prefers-reduced-motion: reduce)').matches) {
      isAnimating = true;
      const transition = $track[0].animate([
        { transform: `translateY(${-previous * 100}%)` }, { transform }
      ], { duration: 450, easing: 'ease-in-out' });
      transition.onfinish = transition.oncancel = () => { isAnimating = false; };
    }
    onSectionEnter(index);
  }

  function onSectionEnter(index) {
    if (index === 1 && planetsData.length === 0) {
      loadPlanets();
    }
  }

  $(document).on('keydown', function (e) {
    if (e.key === 'Escape' && $('#planet-modal').is(':visible')) {
      closeModal();
      return;
    }
    if ($('#planet-modal').is(':visible')) {
      return;
    }
    if ($(e.target).is('input, textarea, select')) {
      return;
    }

    if (e.key === 'ArrowDown' || e.key === 'PageDown') {
      e.preventDefault();
      goToSection(currentSection + 1);
    } else if (e.key === 'ArrowUp' || e.key === 'PageUp') {
      e.preventDefault();
      goToSection(currentSection - 1);
    } else if (e.key === 'Home') {
      e.preventDefault();
      goToSection(0);
    } else if (e.key === 'End') {
      e.preventDefault();
      goToSection(totalSections - 1);
    }
  });

  $dots.on('click', function () {
    const targetIndex = Number($(this).attr('data-index'));
    goToSection(targetIndex);
  });

  $(document).on('click', '.js-go-section', function () {
    const targetIndex = Number($(this).data('target'));
    goToSection(targetIndex);
  });

  function resetParallax() {
    cancelAnimationFrame(frame);
    frame = 0;
    for (const { el } of layers[currentSection]) el.style.transform = '';
  }

  $('#viewport').on('mousemove', function (e) {
    if (isAnimating) return;
    pointerX = e.clientX;
    pointerY = e.clientY;
    if (frame) return;
    frame = requestAnimationFrame(() => {
      frame = 0;
      const x = window.innerWidth / 2 - pointerX;
      const y = window.innerHeight / 2 - pointerY;
      for (const { el, speed } of layers[currentSection]) {
        el.style.transform = `translate(${x * speed}px, ${y * speed}px)`;
      }
    });
  });

  $('#viewport').on('mouseleave', function () {
    resetParallax();
  });

  function loadPlanets() {
    if (isLoadingPlanets) {
      return;
    }
    isLoadingPlanets = true;

    $('#planets-status').hide().removeClass('error');
    $('#planets-loader').stop(true, false).fadeIn(200);

    $.ajax({
      url: 'data/planets.json',
      method: 'GET',
      dataType: 'json',
      success: function (data) {
        if (!Array.isArray(data) || data.length === 0) {
          planetsData = [];
          $('#planets-grid').empty();
          $('#planets-status').text('Список планет пуст.').fadeIn(200);
          return;
        }
        planetsData = data;
        $('#stat-planets-count').text(planetsData.length);
        renderPlanets();
      },
      error: function () {
        $('#planets-status')
          .addClass('error')
          .text('Не удалось загрузить планеты. Убедитесь, что проект запущен через локальный сервер (Live Server).')
          .fadeIn(200);
      },
      complete: function () {
        isLoadingPlanets = false;
        $('#planets-loader').stop(true, false).fadeOut(200);
      }
    });
  }

  function renderPlanets() {
    const query = $('#planet-search').val().trim().toLowerCase();
    const typeFilter = $('#planet-filter').val();
    const sortBy = $('#planet-sort').val();

    let filtered = planetsData.filter(function (item) {
      const matchesSearch = item.name.toLowerCase().includes(query);
      const matchesType = typeFilter === 'all' || item.type === typeFilter;
      return matchesSearch && matchesType;
    });

    filtered.sort(function (a, b) {
      if (sortBy === 'distance-asc') return a.distance - b.distance;
      if (sortBy === 'distance-desc') return b.distance - a.distance;
      return a.name.localeCompare(b.name, 'ru');
    });

    const $grid = $('#planets-grid');
    $grid.empty();

    if (filtered.length === 0) {
      $('#planets-status').removeClass('error').text('По вашему запросу ничего не найдено.').show();
      return;
    }

    $('#planets-status').hide();

    filtered.forEach(function (planet) {
      const $card = $(`
        <article class="planet-card" data-id="${planet.id}">
          <img class="planet-thumb" src="${planet.image}" alt="${planet.name}" />
          <span class="card-tag">${planet.type}</span>
          <h3>${planet.name}</h3>
          <p class="card-meta">От Солнца: ${planet.distance} млн км</p>
          <p class="card-meta">Температура: ${planet.temperature}</p>
        </article>
      `);
      $grid.append($card);
    });
  }

  $('#planet-search').on('input', renderPlanets);
  $('#planet-filter, #planet-sort').on('change', renderPlanets);
  $('#reload-planets-btn').on('click', loadPlanets);

  $('#planets-grid').on('click', '.planet-card', function () {
    const id = Number($(this).data('id'));
    const planet = planetsData.find((p) => p.id === id);
    if (!planet) return;

    const html = `
      <div class="modal-details">
        <img class="modal-planet-img" src="${planet.image}" alt="${planet.name}" />
        <span class="card-tag">${planet.type}</span>
        <h2>${planet.name}</h2>
        <p>${planet.description}</p>
        <p class="card-meta"><strong>Расстояние от Солнца:</strong> ${planet.distance} млн км</p>
        <p class="card-meta"><strong>Средняя температура:</strong> ${planet.temperature}</p>
        <p class="card-meta"><strong>Спутники:</strong> ${planet.moons}</p>
      </div>
    `;
    $('#modal-body').html(html);
    $('#planet-modal').stop(true, false).fadeIn(220);
  });

  function closeModal() {
    $('#planet-modal').stop(true, false).fadeOut(200);
  }

  $('#modal-close-btn').on('click', closeModal);
  $('#planet-modal').on('click', function (e) {
    if ($(e.target).is('#planet-modal')) {
      closeModal();
    }
  });

  function loadMissions() {
    if (isLoadingMissions) {
      return;
    }
    isLoadingMissions = true;

    $('#missions-status').hide().removeClass('error');
    $('#missions-loader').stop(true, false).fadeIn(200);

    $.ajax({
      url: 'data/missions.json',
      method: 'GET',
      dataType: 'json',
      success: function (data) {
        const $list = $('#missions-list');
        $list.empty();

        if (!Array.isArray(data) || data.length === 0) {
          $('#missions-status').text('Список миссий пуст.').fadeIn(200);
          return;
        }

        $('#stat-missions-count').text(data.length);

        data.forEach(function (mission) {
          const $item = $(`
            <article class="mission-card">
              <span class="card-tag">${mission.status}</span>
              <h3>${mission.title}</h3>
              <p class="card-meta">${mission.agency} • ${mission.year}</p>
              <p class="card-meta">${mission.summary}</p>
            </article>
          `);
          $list.append($item);
        });

        $list.stop(true, false).hide().slideDown(300);
      },
      error: function () {
        $('#missions-status')
          .addClass('error')
          .text('Ошибка загрузки миссий.')
          .fadeIn(200);
      },
      complete: function () {
        isLoadingMissions = false;
        $('#missions-loader').stop(true, false).fadeOut(200);
      }
    });
  }

  $('#load-missions-btn').on('click', loadMissions);
  $('#toggle-missions-btn').on('click', function () {
    const $list = $('#missions-list');
    if ($list.children().length === 0) {
      loadMissions();
      return;
    }
    $list.stop(true, false).slideToggle(250);
  });

  function validateForm() {
    let valid = true;

    const $name = $('#candidate-name');
    const $email = $('#candidate-email');
    const $role = $('#candidate-role');
    const $comment = $('#candidate-comment');

    $('.field-error').text('');
    $name.add($email).add($role).add($comment).removeClass('invalid');

    if ($name.val().trim().length < 2) {
      $name.addClass('invalid');
      $('#error-name').text('Введите имя (минимум 2 символа)');
      valid = false;
    }

    const emailRegex = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;
    if (!emailRegex.test($email.val().trim())) {
      $email.addClass('invalid');
      $('#error-email').text('Введите корректный email');
      valid = false;
    }

    if (!$role.val()) {
      $role.addClass('invalid');
      $('#error-role').text('Выберите специализацию');
      valid = false;
    }

    if ($comment.val().trim().length < 10) {
      $comment.addClass('invalid');
      $('#error-comment').text('Напишите минимум 10 символов');
      valid = false;
    }

    return valid;
  }

  $('#mission-form').on('submit', function (e) {
    e.preventDefault();
    if (isSubmittingForm) {
      return;
    }
    if (!validateForm()) {
      return;
    }

    isSubmittingForm = true;
    $('#submit-form-btn').prop('disabled', true);
    $('#form-result').hide().removeClass('success error');
    $('#form-loader').stop(true, false).fadeIn(200);

    const payload = {
      name: $('#candidate-name').val().trim(),
      email: $('#candidate-email').val().trim(),
      role: $('#candidate-role').val(),
      comment: $('#candidate-comment').val().trim()
    };

    $.ajax({
      url: 'https://jsonplaceholder.typicode.com/posts',
      method: 'POST',
      contentType: 'application/json; charset=UTF-8',
      data: JSON.stringify(payload),
      success: function (response) {
        $('#form-result')
          .addClass('success')
          .text(`Заявка успешно отправлена! Присвоен номер #${response.id || 'OK'}.`)
          .stop(true, false)
          .slideDown(250);
        $('#mission-form')[0].reset();
      },
      error: function () {
        $('#form-result')
          .addClass('error')
          .text('Ошибка отправки формы. Проверьте подключение к интернету.')
          .stop(true, false)
          .slideDown(250);
      },
      complete: function () {
        isSubmittingForm = false;
        $('#submit-form-btn').prop('disabled', false);
        $('#form-loader').stop(true, false).fadeOut(200);
      }
    });
  });

  $('#reset-storage-btn').on('click', function () {
    localStorage.removeItem(STORAGE_KEY);
    goToSection(0);
  });

  const savedRaw = localStorage.getItem(STORAGE_KEY);
  const savedIndex = savedRaw !== null ? Number(savedRaw) : 0;
  const initialIndex = Number.isInteger(savedIndex) && savedIndex >= 0 && savedIndex < totalSections ? savedIndex : 0;

  goToSection(initialIndex, true);
});
