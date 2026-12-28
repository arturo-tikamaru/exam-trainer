let lastMessage = ''

const describe = (error: unknown): string =>
  error instanceof Error ? (error.stack ?? error.message) : String(error)

export const keepError = (error: unknown): void => {
  const message = describe(error)
  if (message === lastMessage) return
  lastMessage = message
  void fetch('/api/errors', {
    method: 'POST',
    headers: { 'content-type': 'application/json' },
    body: JSON.stringify({ message }),
  }).catch(() => undefined)
}
