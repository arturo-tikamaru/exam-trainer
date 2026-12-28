import type { StateName, StateNamed } from 'contract/study-state.ts'
import type { Study } from '../use-study.ts'

export interface ScreenProps<Name extends StateName> extends Study {
  readonly state: StateNamed<Name>
}
