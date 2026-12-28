import { useCallback, useEffect, useState } from 'react'
import { installRelease, searchRelease, type Release } from './release.ts'

export type Progress = 'searching' | 'found' | 'latest' | 'unreachable' | 'installing' | 'failed'

interface Update {
  readonly progress: Progress
  readonly version: string | undefined
  readonly search: () => void
  readonly install: () => void
}

const progressOf = (release: Release | undefined): Progress => {
  if (release?.isChecked !== true) return 'unreachable'
  return release.next === null ? 'latest' : 'found'
}

export const useUpdate = (): Update => {
  const [release, setRelease] = useState<Release>()
  const [progress, setProgress] = useState<Progress>('searching')
  const load = useCallback(async (): Promise<void> => {
    const found = await searchRelease()
    setRelease(found)
    setProgress(progressOf(found))
  }, [])
  useEffect(() => {
    void load()
  }, [load])
  const version = release?.version
  return {
    progress,
    version,
    search: () => {
      setProgress('searching')
      void load()
    },
    install: () => {
      if (version === undefined) return
      setProgress('installing')
      void installRelease(version).then((isInstalled) => {
        if (isInstalled) window.location.reload()
        else setProgress('failed')
      })
    },
  }
}
