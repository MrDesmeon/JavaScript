using WebA.Models;

namespace WebA.Data
{
    public static class GameData
    {
        public static readonly Game[] Games =
        {
            new Game
            {
                Id = 1,
                Title = "The Witcher 3: Wild Hunt",
                Description = "Сюжетная ролевая игра в открытом мире о ведьмаке Геральте из Ривии.",
                Genre = "RPG",
                Developer = "CD Projekt Red",
                Price = 39.99,
                DiscountPercent = 50,
                Rating = 9.7,
                ReleaseDate = "2015-05-19",
                Platforms = new[] { "PC", "PS5", "Xbox Series X", "Nintendo Switch" },
                IsAvailable = true
            },
            new Game
            {
                Id = 2,
                Title = "Elden Ring",
                Description = "Мрачная экшен-RPG в открытом мире Междуземья от FromSoftware.",
                Genre = "RPG",
                Developer = "FromSoftware",
                Price = 59.99,
                DiscountPercent = 20,
                Rating = 9.5,
                ReleaseDate = "2022-02-25",
                Platforms = new[] { "PC", "PS5", "Xbox Series X" },
                IsAvailable = true
            },
            new Game
            {
                Id = 3,
                Title = "Baldur's Gate 3",
                Description = "Масштабная партийная RPG по правилам Dungeons & Dragons с нелинейным сюжетом.",
                Genre = "RPG",
                Developer = "Larian Studios",
                Price = 59.99,
                DiscountPercent = 0,
                Rating = 9.8,
                ReleaseDate = "2023-08-03",
                Platforms = new[] { "PC", "PS5", "Xbox Series X", "macOS" },
                IsAvailable = true
            },
            new Game
            {
                Id = 4,
                Title = "Cyberpunk 2077",
                Description = "Футуристическая RPG в мегаполисе Найт-Сити с полной свободой развития персонажа.",
                Genre = "RPG",
                Developer = "CD Projekt Red",
                Price = 49.99,
                DiscountPercent = 40,
                Rating = 8.9,
                ReleaseDate = "2020-12-10",
                Platforms = new[] { "PC", "PS5", "Xbox Series X" },
                IsAvailable = true
            },
            new Game
            {
                Id = 5,
                Title = "Hades",
                Description = "Динамичный рогалик о побеге принца Загрея из подземного царства.",
                Genre = "Action",
                Developer = "Supergiant Games",
                Price = 24.99,
                DiscountPercent = 25,
                Rating = 9.3,
                ReleaseDate = "2020-09-17",
                Platforms = new[] { "PC", "PS5", "Xbox Series X", "Nintendo Switch", "macOS" },
                IsAvailable = true
            },
            new Game
            {
                Id = 6,
                Title = "Hollow Knight",
                Description = "Атмосферная метроидвания в заброшенном королевстве насекомых Халлоунест.",
                Genre = "Indie",
                Developer = "Team Cherry",
                Price = 14.99,
                DiscountPercent = 0,
                Rating = 9.3,
                ReleaseDate = "2017-02-24",
                Platforms = new[] { "PC", "Nintendo Switch", "macOS" },
                IsAvailable = true
            },
            new Game
            {
                Id = 7,
                Title = "Stardew Valley",
                Description = "Уютный симулятор фермерской жизни с исследованием шахт и общением с жителями.",
                Genre = "Simulation",
                Developer = "ConcernedApe",
                Price = 14.99,
                DiscountPercent = 0,
                Rating = 9.1,
                ReleaseDate = "2016-02-26",
                Platforms = new[] { "PC", "Nintendo Switch", "macOS", "Mobile" },
                IsAvailable = true
            },
            new Game
            {
                Id = 8,
                Title = "DOOM Eternal",
                Description = "Скоростной шутер от первого лица с напряжёнными сражениями против демонов.",
                Genre = "Shooter",
                Developer = "id Software",
                Price = 39.99,
                DiscountPercent = 60,
                Rating = 8.8,
                ReleaseDate = "2020-03-20",
                Platforms = new[] { "PC", "PS5", "Xbox Series X", "Nintendo Switch" },
                IsAvailable = true
            },
            new Game
            {
                Id = 9,
                Title = "Counter-Strike 2",
                Description = "Командный тактический шутер с соревновательными матчами.",
                Genre = "Shooter",
                Developer = "Valve",
                Price = 0,
                DiscountPercent = 0,
                Rating = 8.4,
                ReleaseDate = "2023-09-27",
                Platforms = new[] { "PC" },
                IsAvailable = true
            },
            new Game
            {
                Id = 10,
                Title = "Civilization VI",
                Description = "Пошаговая глобальная стратегия о развитии собственной империи сквозь века.",
                Genre = "Strategy",
                Developer = "Firaxis Games",
                Price = 59.99,
                DiscountPercent = 75,
                Rating = 8.6,
                ReleaseDate = "2016-10-21",
                Platforms = new[] { "PC", "Nintendo Switch", "macOS" },
                IsAvailable = true
            },
            new Game
            {
                Id = 11,
                Title = "XCOM 2",
                Description = "Тактическая стратегия о сопротивлении инопланетной оккупации Земли.",
                Genre = "Strategy",
                Developer = "Firaxis Games",
                Price = 49.99,
                DiscountPercent = 70,
                Rating = 8.7,
                ReleaseDate = "2016-02-05",
                Platforms = new[] { "PC", "macOS", "Nintendo Switch" },
                IsAvailable = true
            },
            new Game
            {
                Id = 12,
                Title = "God of War Ragnarök",
                Description = "Эпическое приключение Кратоса и Атрея по девяти мирам скандинавской мифологии.",
                Genre = "Action",
                Developer = "Santa Monica Studio",
                Price = 69.99,
                DiscountPercent = 15,
                Rating = 9.4,
                ReleaseDate = "2022-11-09",
                Platforms = new[] { "PS5", "PC" },
                IsAvailable = true
            },
            new Game
            {
                Id = 13,
                Title = "The Legend of Zelda: Tears of the Kingdom",
                Description = "Приключенческая игра с исследованием неба, земли и подземелий Хайрула.",
                Genre = "Adventure",
                Developer = "Nintendo EPD",
                Price = 69.99,
                DiscountPercent = 0,
                Rating = 9.6,
                ReleaseDate = "2023-05-12",
                Platforms = new[] { "Nintendo Switch" },
                IsAvailable = true
            },
            new Game
            {
                Id = 14,
                Title = "Forza Horizon 5",
                Description = "Аркадный автосимулятор в открытом мире солнечной Мексики.",
                Genre = "Racing",
                Developer = "Playground Games",
                Price = 59.99,
                DiscountPercent = 35,
                Rating = 8.9,
                ReleaseDate = "2021-11-09",
                Platforms = new[] { "PC", "Xbox Series X" },
                IsAvailable = true
            },
            new Game
            {
                Id = 15,
                Title = "Resident Evil 4 Remake",
                Description = "Современное переосмысление культового survival horror о спасении дочери президента.",
                Genre = "Horror",
                Developer = "Capcom",
                Price = 59.99,
                DiscountPercent = 25,
                Rating = 9.2,
                ReleaseDate = "2023-03-24",
                Platforms = new[] { "PC", "PS5", "Xbox Series X", "macOS" },
                IsAvailable = true
            },
            new Game
            {
                Id = 16,
                Title = "Alan Wake 2",
                Description = "Психологический хоррор с двумя переплетающимися сюжетными линиями.",
                Genre = "Horror",
                Developer = "Remedy Entertainment",
                Price = 49.99,
                DiscountPercent = 20,
                Rating = 9.0,
                ReleaseDate = "2023-10-27",
                Platforms = new[] { "PC", "PS5", "Xbox Series X" },
                IsAvailable = true
            },
            new Game
            {
                Id = 17,
                Title = "Disco Elysium",
                Description = "Детективная RPG с глубокими диалогами и необычной системой внутренних голосов.",
                Genre = "RPG",
                Developer = "ZA/UM",
                Price = 39.99,
                DiscountPercent = 50,
                Rating = 9.2,
                ReleaseDate = "2019-10-15",
                Platforms = new[] { "PC", "PS5", "Nintendo Switch", "macOS" },
                IsAvailable = true
            },
            new Game
            {
                Id = 18,
                Title = "Celeste",
                Description = "Хардкорный инди-платформер о восхождении на таинственную гору.",
                Genre = "Indie",
                Developer = "Maddy Makes Games",
                Price = 19.99,
                DiscountPercent = 50,
                Rating = 9.0,
                ReleaseDate = "2018-01-25",
                Platforms = new[] { "PC", "Nintendo Switch", "PS5", "macOS" },
                IsAvailable = true
            },
            new Game
            {
                Id = 19,
                Title = "Cities: Skylines II",
                Description = "Градостроительный симулятор с детальной экономикой и транспортной системой.",
                Genre = "Simulation",
                Developer = "Colossal Order",
                Price = 49.99,
                DiscountPercent = 10,
                Rating = 6.8,
                ReleaseDate = "2023-10-24",
                Platforms = new[] { "PC" },
                IsAvailable = true
            },
            new Game
            {
                Id = 20,
                Title = "Overwatch (Classic)",
                Description = "Оригинальная версия командного шутера, снятая с продажи после закрытия серверов.",
                Genre = "Shooter",
                Developer = "Blizzard Entertainment",
                Price = 39.99,
                DiscountPercent = 0,
                Rating = 7.9,
                ReleaseDate = "2016-05-24",
                Platforms = new[] { "PC", "PS5", "Xbox Series X" },
                IsAvailable = false
            },
            new Game
            {
                Id = 21,
                Title = "P.T.",
                Description = "Культовый интерактивный тизер в жанре хоррор, удалённый из цифрового магазина.",
                Genre = "Horror",
                Developer = "Kojima Productions",
                Price = 0,
                DiscountPercent = 0,
                Rating = 9.1,
                ReleaseDate = "2014-08-12",
                Platforms = new[] { "PS5" },
                IsAvailable = false
            },
            new Game
            {
                Id = 22,
                Title = "Dragon Age: Origins (Legacy Edition)",
                Description = "Классическая тёмная фэнтези-RPG, временно снятая с продажи в данном регионе.",
                Genre = "RPG",
                Developer = "BioWare",
                Price = 29.99,
                DiscountPercent = 30,
                Rating = 8.9,
                ReleaseDate = "2009-11-03",
                Platforms = new[] { "PC" },
                IsAvailable = false
            }
        };
    }
}
