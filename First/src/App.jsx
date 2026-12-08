import './App.css'
import Intro from './conteiner/Intro.jsx'
import HowToStart from './conteiner/HowToStart.jsx'
import EndNote from './conteiner/EndNote.jsx'

function App() {
  const guildName = 'Гильдия Бесстрашных Крабов'
  const startPlace = 'таверну у старова дуба'

  return (
    <div>
      <h1>Добро пожаловат в гильдию!</h1>
      <Intro guildName={guildName} />
      <HowToStart startPlace={startPlace} />
      <EndNote />
    </div>
  )
}

export default App
