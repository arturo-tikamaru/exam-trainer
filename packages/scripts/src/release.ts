import { execFileSync } from 'node:child_process'
import { createHash, sign } from 'node:crypto'
import { mkdirSync, readFileSync, rmSync, writeFileSync } from 'node:fs'
import { homedir } from 'node:os'
import path from 'node:path'
import { gzipSync } from 'node:zlib'
import { z } from 'zod'

const { dirname } = import.meta
const root = path.join(dirname, '../../..')
const signed = path.join(root, 'dist', 'signed')
const buildFolder = path.join(root, 'dist', 'release')

const { version } = z
  .object({ version: z.string().regex(/^\d+\.\d+\.\d+$/v) })
  .parse(JSON.parse(readFileSync(path.join(root, 'package.json'), 'utf8')))
const { env } = process
const { RELEASE_RUNTIME: runtime = 'win-x64' } = env

execFileSync(
  path.join(root, '.tools/dotnet/dotnet'),
  [
    'publish',
    'apps/server',
    '-c',
    'Release',
    '-r',
    runtime,
    `-p:Version=${version}`,
    '-o',
    buildFolder,
  ],
  { cwd: root, stdio: 'inherit' },
)
const extension = runtime.startsWith('win') ? '.exe' : ''
const program = gzipSync(readFileSync(path.join(buildFolder, `exam-trainer${extension}`)))

const file = `exam-trainer-${version}${extension}.gz`
const sha256 = createHash('sha256').update(program).digest('hex')
const manifest = Buffer.from(JSON.stringify({ version, file, sha256 }))
const key = readFileSync(path.join(homedir(), '.config/exam-trainer/release-key.pem'))

rmSync(signed, { recursive: true, force: true })
mkdirSync(signed, { recursive: true })
writeFileSync(path.join(signed, file), program)
writeFileSync(path.join(signed, 'latest.json'), manifest)
writeFileSync(path.join(signed, 'latest.json.sig'), sign('sha256', manifest, key))
