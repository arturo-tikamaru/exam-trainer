import { useCallback, useEffect, useRef, useState } from 'react'
import type { StudyEvent } from '../shared/study-event.ts'
import type { SessionView } from '../shared/study-record.ts'
import { isPending } from '../shared/task-schema.ts'
import { fetchView, post } from './api.ts'
import { keepError } from './keep-error.ts'

const pollMs = 1_000
const waitingStates = new Set(['grading', 'checking-report'])
const statesWithTasks = new Set(['choosing', 'choosing-cards'])

const isWaiting = ({ state: { name }, tasks }: SessionView): boolean =>
  waitingStates.has(name) || (statesWithTasks.has(name) && tasks.some(isPending))

export interface StudyActions {
  readonly send: (event: StudyEvent) => void
  readonly request: (
    route: 'decks' | 'doubts' | 'records' | 'tasks' | 'tickets',
    body: unknown,
  ) => Promise<void>
}

export interface Study extends StudyActions {
  readonly view: SessionView
}

interface LoadingStudy extends StudyActions {
  readonly view: SessionView | undefined
  readonly isDisconnected: boolean
}

export const useStudy = (): LoadingStudy => {
  const [view, setView] = useState<SessionView>()
  const [isDisconnected, setIsDisconnected] = useState(false)
  const queue = useRef(Promise.resolve())

  const load = useCallback(async (fetchNext: () => Promise<SessionView>): Promise<void> => {
    try {
      setView(await fetchNext())
      setIsDisconnected(false)
    } catch (error) {
      keepError(error)
      setIsDisconnected(true)
    }
  }, [])

  const loadInOrder = useCallback(
    (fetchNext: () => Promise<SessionView>): void => {
      queue.current = queue.current.then(async () => {
        await load(fetchNext)
      })
    },
    [load],
  )

  const send = useCallback(
    (event: StudyEvent): void => {
      loadInOrder(async () => await post('events', event))
    },
    [loadInOrder],
  )

  const request = useCallback<StudyActions['request']>(
    async (route, body) => {
      await load(async () => await post(route, body))
    },
    [load],
  )

  const mustPoll = view === undefined || isDisconnected || isWaiting(view)
  useEffect(() => {
    void load(fetchView)
  }, [load])
  useEffect(() => {
    if (!mustPoll) return undefined
    const timer = setInterval(() => {
      loadInOrder(fetchView)
    }, pollMs)
    return () => {
      clearInterval(timer)
    }
  }, [mustPoll, loadInOrder])

  return { view, isDisconnected, send, request }
}
