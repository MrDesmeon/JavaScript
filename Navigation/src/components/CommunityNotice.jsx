function CommunityNotice({ label, text }) {
  return (
    <div className="notice-box">
      <span className="notice-label">{label}</span>
      <p className="notice-text">{text}</p>
    </div>
  )
}

export default CommunityNotice
