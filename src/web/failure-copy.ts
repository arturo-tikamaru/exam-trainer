import type { FailureReason } from '../shared/task-schema.ts'

export const failureCopy: Readonly<Record<FailureReason, string>> = {
  'claude-missing': 'Falta el programa del agente en este ordenador. Avisa a Arturo.',
  'notes-missing': 'No encuentro los apuntes de esta asignatura. Avisa a Arturo.',
  'signed-out': 'Abre «Iniciar sesión en Claude» en la carpeta Estudiar y vuelve a probar.',
  'limit-reached': 'Has llegado al límite de uso del agente por ahora. Prueba más tarde.',
  'timed-out': 'Ha tardado demasiado. Prueba otra vez.',
  offline: 'Comprueba que tienes internet y prueba otra vez.',
  'invalid-draft': 'El agente lo ha intentado tres veces y no estaba bien hecho.',
  unexpected: 'Algo ha fallado. Prueba otra vez y, si sigue igual, avisa a Arturo.',
}
