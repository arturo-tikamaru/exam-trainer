import { execFileSync } from 'node:child_process'
import { createHash, sign } from 'node:crypto'
import { mkdirSync, readFileSync, rmSync, writeFileSync } from 'node:fs'
import { homedir } from 'node:os'
import path from 'node:path'
import { gzipSync } from 'node:zlib'
import { z } from 'zod'

const maxCloudflareBytes = 26_214_400
const { dirname } = import.meta
const root = path.join(dirname, '..')
const site = path.join(root, 'release-site', 'public')
const buildFolder = path.join(root, 'dist', 'release')

const { version } = z
  .object({ version: z.string().regex(/^\d+\.\d+\.\d+$/v) })
  .parse(JSON.parse(readFileSync(path.join(root, 'package.json'), 'utf8')))
const { env } = process
const { RELEASE_RUNTIME: runtime = 'win-x64' } = env

execFileSync(
  path.join(root, '.tools/dotnet/dotnet'),
  ['publish', 'server', '-c', 'Release', '-r', runtime, `-p:Version=${version}`, '-o', buildFolder],
  { cwd: root, stdio: 'inherit' },
)
const extension = runtime.startsWith('win') ? '.exe' : ''
const program = gzipSync(readFileSync(path.join(buildFolder, `exam-trainer${extension}`)))
if (program.length > maxCloudflareBytes) throw new Error('Cloudflare only takes files up to 25 MiB')

const file = `exam-trainer-${version}${extension}.gz`
const sha256 = createHash('sha256').update(program).digest('hex')
const manifest = Buffer.from(JSON.stringify({ version, file, sha256 }))
const key = readFileSync(path.join(homedir(), '.config/exam-trainer/release-key.pem'))

rmSync(site, { recursive: true, force: true })
mkdirSync(site, { recursive: true })
writeFileSync(path.join(site, file), program)
writeFileSync(path.join(site, 'latest.json'), manifest)
writeFileSync(path.join(site, 'latest.json.sig'), sign('sha256', manifest, key))
