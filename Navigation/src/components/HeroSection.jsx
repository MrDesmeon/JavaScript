import CommunityNotice from './CommunityNotice.jsx'

function HeroSection({ communityName, hero, notice }) {
  return (
    <section id="hero" className="section hero-section">
      <div className="container">
        <div className="hero-content">
          <span className="hero-badge">{hero.badge}</span>
          <h1>
            {communityName}: {hero.title}
          </h1>
          <p className="hero-description">{hero.description}</p>

          <div className="hero-actions">
            <a href={hero.primaryAction.href} className="btn btn-primary">
              {hero.primaryAction.label}
            </a>
            <a href={hero.secondaryAction.href} className="btn btn-outline">
              {hero.secondaryAction.label}
            </a>
          </div>

          <CommunityNotice label={notice.label} text={notice.text} />
        </div>
      </div>
    </section>
  )
}

export default HeroSection
