function CommunityMission({ mission }) {
  return (
    <div className="mission-card">
      <h3>{mission.title}</h3>
      <p>{mission.text}</p>
      <ul className="values-list">
        {mission.values.map((value) => (
          <li key={value}>{value}</li>
        ))}
      </ul>
    </div>
  )
}

export default CommunityMission
