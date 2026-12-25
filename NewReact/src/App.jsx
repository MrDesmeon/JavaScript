import { useState } from 'react';
import Stat from './components/Stat.jsx';
import Summary from './components/Summary.jsx';
import { capacity, getStationState, step } from './station.js';

export default function App() {
  const [life, setLife] = useState(30);
  const [cooling, setCooling] = useState(20);
  const [signal, setSignal] = useState(10);
  const [lab, setLab] = useState(0);

  const station = getStationState(life, cooling, signal, lab);
  const { spent, remaining, emergency } = station;

  function reset() {
    setLife(30);
    setCooling(20);
    setSignal(10);
    setLab(0);
  }

  return (
    <main>
      <h1>Панель оператора станции</h1>
      <Summary spent={spent} remaining={remaining} emergency={emergency} />
      <p className="rules">
        <strong>Правила:</strong> распределяйте до {capacity} единиц энергии с шагом {step}.
        Лаборатории нужны охлаждение от 20 и связь от 10. При мощности лаборатории
        от 30 нужно охлаждение от 30. При жизнеобеспечении 20 лаборатория должна быть выключена.
      </p>
      <Stat label="Жизнеобеспечение" value={life} min={20} max={50}
        onChange={setLife} remaining={remaining}
        blockMinus={station.blockLife} />
      <Stat label="Охлаждение" value={cooling} min={10} max={40}
        onChange={setCooling} remaining={remaining}
        blockMinus={station.blockCooling} />
      <Stat label="Связь" value={signal} min={0} max={30}
        onChange={setSignal} remaining={remaining}
        blockMinus={station.blockSignal} />
      <Stat label="Лаборатория" value={lab} min={0} max={40}
        onChange={setLab} remaining={remaining} blockPlus={station.blockLab} />
      <button onClick={reset}>Сбросить настройки</button>
    </main>
  );
}
