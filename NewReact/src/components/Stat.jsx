import { step } from '../station.js';

export default function Stat({ label, value, onChange, remaining, min, max, blockMinus, blockPlus }) {
  const minusReason = value <= min ? `Минимум — ${min}.` : blockMinus;
  const plusReason = value >= max ? `Максимум — ${max}.`
    : remaining < step ? 'Нет свободной энергии.' : blockPlus;

  return (
    <div className="row">
      <span>{label}</span>
      <div className="controls">
        <button
          aria-label={'Уменьшить — ' + label}
          title={minusReason || undefined}
          disabled={Boolean(minusReason)}
          onClick={() => onChange(prev => prev - step)}
        >−</button>
        <b>{value}</b>
        <button
          aria-label={'Увеличить — ' + label}
          title={plusReason || undefined}
          disabled={Boolean(plusReason)}
          onClick={() => onChange(prev => prev + step)}
        >+</button>
      </div>
    </div>
  );
}