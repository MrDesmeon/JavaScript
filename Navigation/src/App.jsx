import { communityData } from './data/communityData.js'
import Header from './components/Header.jsx'
import HeroSection from './components/HeroSection.jsx'
import AboutSection from './components/AboutSection.jsx'
import ActivitiesSection from './components/ActivitiesSection.jsx'
import EventsSection from './components/EventsSection.jsx'
import Footer from './components/Footer.jsx'

function App() {
  return (
    <div className="app-shell">
      <Header
        name={communityData.name}
        tagline={communityData.tagline}
        navigation={communityData.navigation}
      />

      <main className="app-main">
        <HeroSection
          communityName={communityData.name}
          hero={communityData.hero}
          notice={communityData.notice}
        />
        <AboutSection
          about={communityData.about}
          notice={communityData.notice}
        />
        <ActivitiesSection activities={communityData.activities} />
        <EventsSection
          events={communityData.events}
          notice={communityData.notice}
        />
      </main>

      <Footer
        name={communityData.name}
        shortDescription={communityData.shortDescription}
        location={communityData.location}
        email={communityData.email}
        foundedYear={communityData.foundedYear}
        footer={communityData.footer}
      />
    </div>
  )
}

export default App
