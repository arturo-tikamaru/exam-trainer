import type { ReactElement } from 'react'
import { ReportButton } from './parts/report-button.tsx'
import { AnsweringScreen } from './screens/answering-screen.tsx'
import { ChoosingCardsScreen } from './screens/choosing-cards-screen.tsx'
import { ChoosingScreen } from './screens/choosing-screen.tsx'
import { DisconnectedScreen } from './screens/disconnected-screen.tsx'
import { MoreScreen } from './screens/more-screen.tsx'
import { PracticingScreen } from './screens/practicing-screen.tsx'
import { ReadyScreen } from './screens/ready-screen.tsx'
import { ReviewingScreen } from './screens/reviewing-screen.tsx'
import { StudyingCardsScreen } from './screens/studying-cards-screen.tsx'
import { TicketScreen } from './screens/ticket-screen.tsx'
import { WaitingScreen } from './screens/waiting-screen.tsx'
import { useStudy, type Study } from './use-study.ts'

const renderScreen = (study: Study): ReactElement => {
  const {
    view: { state },
  } = study
  switch (state.name) {
    case 'choosing':
      return <ChoosingScreen {...study} state={state} />
    case 'choosing-cards':
      return <ChoosingCardsScreen {...study} state={state} />
    case 'grading':
      return <WaitingScreen />
    case 'ready':
      return <ReadyScreen {...study} state={state} />
    case 'answering':
      return <AnsweringScreen {...study} state={state} />
    case 'practicing':
      return <PracticingScreen {...study} state={state} />
    case 'reviewing':
      return <ReviewingScreen {...study} state={state} />
    case 'studying-cards':
      return <StudyingCardsScreen {...study} state={state} />
    case 'browsing-tickets':
      return <MoreScreen {...study} state={state} />
    case 'writing-report':
    case 'checking-report':
      return <TicketScreen {...study} state={state} />
  }
}

export const App = (): ReactElement | null => {
  const { view, isDisconnected, ...actions } = useStudy()
  if (isDisconnected) return <DisconnectedScreen />
  if (view === undefined) return null
  return (
    <>
      {renderScreen({ ...actions, view })}
      <ReportButton state={view.state} send={actions.send} />
    </>
  )
}
