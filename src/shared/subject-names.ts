import type { Subject } from './exam-schema.ts'

export const subjectNames: Readonly<Record<Subject, string>> = {
  'coastal-planning': 'Planificación y Gestión Litoral',
  'physical-oceanography': 'Oceanografía Física',
  'cetacean-biology': 'Biología de Cetáceos',
}

export const shortNames: Readonly<Record<Subject, string>> = {
  'coastal-planning': 'Litoral',
  'physical-oceanography': 'Física',
  'cetacean-biology': 'Cetáceos',
}
