function CommunityLeaders({ leaders }) {
  return (
    <div className="leaders-block">
      <h3>Команда организаторов</h3>
      <div className="cards-grid">
        {leaders.map((leader) => (
          <article key={leader.name} className="card">
            <h4>{leader.name}</h4>
            <span className="card-subtitle">{leader.role}</span>
            <p>{leader.bio}</p>
          </article>
        ))}
      </div>
    </div>
  )
}

export default CommunityLeaders
