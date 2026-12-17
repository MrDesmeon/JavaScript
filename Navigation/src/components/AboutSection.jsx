import CommunityMission from './about/CommunityMission.jsx'
import CommunityStats from './about/CommunityStats.jsx'
import CommunityLeaders from './about/CommunityLeaders.jsx'
import CommunityNotice from './CommunityNotice.jsx'

function AboutSection({ about, notice }) {
  return (
    <section id="about" className="section">
      <div className="container">
        <div className="section-header">
          <h2>{about.title}</h2>
          <p>{about.subtitle}</p>
        </div>

        <div className="about-layout">
          <CommunityMission mission={about.mission} />
          <CommunityStats stats={about.stats} />
          <CommunityLeaders leaders={about.leaders} />
          <CommunityNotice label={notice.label} text={notice.text} />
        </div>
      </div>
    </section>
  )
}

export default AboutSection
