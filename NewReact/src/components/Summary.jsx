import { capacity } from '../station.js';

export default function Summary({ spent, remaining, emergency }) {
  const mode = emergency ? 'Аварийный'
    : remaining === 0 ? 'Резерв исчерпан' : 'Штатный';

  return (
    <div className="summary" aria-live="polite">
      <strong className={emergency ? 'alarm' : remaining ? 'free' : 'done'}>
        Режим: {mode}
      </strong>
      <div>Мощность: {capacity} · Потребление: {spent} · Свободно: {remaining}</div>
    </div>
  );
}