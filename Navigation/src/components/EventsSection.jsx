import CommunityNotice from './CommunityNotice.jsx'

function EventsSection({ events, notice }) {
  return (
    <section id="events" className="section">
      <div className="container">
        <div className="section-header">
          <h2>{events.title}</h2>
          <p>{events.subtitle}</p>
        </div>

        <div className="cards-grid">
          {events.items.map((event) => (
            <article key={`${event.date}-${event.title}`} className="card">
              <span className="card-tag">{event.format}</span>
              <h3>{event.title}</h3>
              <span className="card-subtitle">{event.date}</span>
              <p>{event.place}</p>
            </article>
          ))}
        </div>

        <div className="events-footer-notice">
          <CommunityNotice label={notice.label} text={notice.text} />
        </div>
      </div>
    </section>
  )
}

export default EventsSection
