import { createHash, timingSafeEqual } from 'node:crypto'

interface Env {
  readonly ASSETS: { readonly fetch: (request: Request) => Promise<Response> }
  readonly UPDATES_KEY?: string
}

const digest = (text: string): Buffer => createHash('sha256').update(text).digest()

export default {
  async fetch(request: Request, { ASSETS: assets, UPDATES_KEY: key }: Env): Promise<Response> {
    const sent = request.headers.get('x-updates-key')
    const isAllowed =
      key !== undefined && key !== '' && sent !== null && timingSafeEqual(digest(sent), digest(key))
    if (!isAllowed) return new Response(null, { status: 404 })
    const { headers, body, status } = await assets.fetch(request)
    const privateHeaders = new Headers(headers)
    privateHeaders.set('cache-control', 'private, no-store')
    return new Response(body, { status, headers: privateHeaders })
  },
}
