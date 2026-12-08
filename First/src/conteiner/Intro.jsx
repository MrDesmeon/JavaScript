import MainRule from '../MainRule.jsx'

function Intro({ guildName }) {
  return (
    <div>
      <h2>Куда ты ваще попал</h2>
      <p>
        Здарова новичок. Ты зашол в {guildName}. Тут мы ходим на босов, собираем шмот и иногда проигрываем но не страшно.
      </p>
      <MainRule />
    </div>
  )
}

export default Intro
