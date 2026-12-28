import { sessionViewSchema, type SessionView } from '../shared/study-record.ts'

const parseView = async (response: Response): Promise<SessionView> => {
  if (!response.ok) throw new Error(`The local server answered ${response.status}`)
  return sessionViewSchema.parse(await response.json())
}

export const fetchView = async (): Promise<SessionView> =>
  await parseView(await fetch('/api/session'))

export const post = async (
  route: 'decks' | 'doubts' | 'events' | 'records' | 'tasks' | 'tickets',
  body: unknown,
): Promise<SessionView> =>
  await parseView(
    await fetch(`/api/${route}`, {
      method: 'POST',
      headers: { 'content-type': 'application/json' },
      body: JSON.stringify(body),
    }),
  )
