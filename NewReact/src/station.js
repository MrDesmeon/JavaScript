export const capacity = 100;
export const step = 10;

function requiredCooling(power) {
  return power >= 30 ? 30 : 20;
}

function labRestriction(emergency, cooling, signal, lab) {
  if (emergency) return 'В аварийном режиме лаборатория отключена.';
  const needed = requiredCooling(lab + step);
  if (cooling < needed) return `Увеличьте охлаждение до ${needed}.`;
  if (signal < 10) return 'Для лаборатории нужна связь от 10.';
  return '';
}

export function getStationState(life, cooling, signal, lab) {
  const spent = life + cooling + signal + lab;
  const remaining = capacity - spent;
  const emergency = life === 20;
  const needed = requiredCooling(lab);

  return {
    spent,
    remaining,
    emergency,
    blockLife: life === 30 && lab > 0 && 'Перед переходом в аварийный режим выключите лабораторию.',
    blockCooling: lab > 0 && cooling - step < needed && `Лаборатории нужно охлаждение от ${needed}.`,
    blockSignal: lab > 0 && signal === 10 && 'Работающей лаборатории нужна связь от 10.',
    blockLab: labRestriction(emergency, cooling, signal, lab),
  };
}