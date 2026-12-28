import { z } from 'zod'

const releaseSchema = z.object({
  version: z.string(),
  next: z.string().nullable(),
  isChecked: z.boolean(),
})
const restartChecks = 60
const restartPauseMs = 500

export type Release = z.infer<typeof releaseSchema>

const post: RequestInit = {
  method: 'POST',
  headers: { 'content-type': 'application/json' },
  body: '{}',
}

const read = async (route: string, init?: RequestInit): Promise<Release | undefined> => {
  try {
    const response = await fetch(route, init)
    return response.ok ? releaseSchema.parse(await response.json()) : undefined
  } catch {
    return undefined
  }
}

export const searchRelease = async (): Promise<Release | undefined> =>
  await read('/api/release/search', post)

const waitForRestart = async (previous: string, checksLeft: number): Promise<boolean> => {
  if (checksLeft === 0) return false
  // eslint-disable-next-line promise/avoid-new -- setTimeout has no promise version in browsers
  await new Promise((resolve) => {
    setTimeout(resolve, restartPauseMs)
  })
  const release = await read('/api/release')
  const hasRestarted = release !== undefined && release.version !== previous
  return hasRestarted || (await waitForRestart(previous, checksLeft - 1))
}

export const installRelease = async (current: string): Promise<boolean> => {
  try {
    const response = await fetch('/api/release', post)
    return response.ok && (await waitForRestart(current, restartChecks))
  } catch {
    return false
  }
}
