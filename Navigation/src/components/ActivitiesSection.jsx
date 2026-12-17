function ActivitiesSection({ activities }) {
  return (
    <section id="activities" className="section">
      <div className="container">
        <div className="section-header">
          <h2>{activities.title}</h2>
          <p>{activities.subtitle}</p>
        </div>

        <div className="cards-grid">
          {activities.items.map((item) => (
            <article key={item.title} className="card">
              <span className="card-tag">{item.tag}</span>
              <h3>{item.title}</h3>
              <p>{item.description}</p>
            </article>
          ))}
        </div>
      </div>
    </section>
  )
}

export default ActivitiesSection
