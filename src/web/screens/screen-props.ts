import type { StateName, StateNamed } from '../../shared/study-state.ts'
import type { Study } from '../use-study.ts'

export interface ScreenProps<Name extends StateName> extends Study {
  readonly state: StateNamed<Name>
}
