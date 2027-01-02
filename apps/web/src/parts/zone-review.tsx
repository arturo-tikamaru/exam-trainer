import type { ReactElement } from 'react'
import type { Zone, ZoneResult } from 'contract/sketch-schema.ts'
import { cropOf } from './sketch-geometry.ts'
import type { Photo } from './sketch-photo.tsx'
import { ZoneCrop } from './zone-crop.tsx'
import styles from './zone-review.module.css'

const verdicts = { right: 'Bien', close: 'Casi', wrong: 'Mal', missing: 'Sin marcar' } as const

const ZoneCrops = ({
  photo,
  zone,
  result: { verdict, sea, land },
}: {
  readonly photo: Photo
  readonly zone: Zone
  readonly result: ZoneResult
}): ReactElement => {
  if (sea === null || land === null) {
    const viewBox = cropOf(photo.sketch, [zone.solution])
    return (
      <ZoneCrop
        photo={photo}
        zone={zone}
        viewBox={viewBox}
        title="Solución"
        stroke={zone.solution}
      />
    )
  }
  const marked = { from: sea.marked, to: land.marked }
  const expected = { from: sea.expected, to: land.expected }
  const common = { photo, zone, viewBox: cropOf(photo.sketch, [marked, expected]) }
  return (
    <>
      <ZoneCrop {...common} title="Tu marca" stroke={marked} ends={[sea, land]} />
      {verdict === 'right' ? null : <ZoneCrop {...common} title="Solución" stroke={expected} />}
    </>
  )
}

export const ZoneReview = ({
  photo,
  zone,
  result,
}: {
  readonly photo: Photo
  readonly zone: Zone
  readonly result: ZoneResult
}): ReactElement => {
  const { verdict, sea, land } = result
  const problems = [sea?.problem, land?.problem].filter((problem) => typeof problem === 'string')
  return (
    <li className={styles.zone}>
      <p>
        <strong>{zone.name}</strong> <b data-verdict={verdict}>{verdicts[verdict]}</b>
      </p>
      {problems.map((problem) => (
        <p key={problem}>{problem}</p>
      ))}
      {verdict === 'right' ? <p>Empieza y acaba dentro del margen.</p> : null}
      <div className={styles.figures}>
        <ZoneCrops photo={photo} zone={zone} result={result} />
      </div>
    </li>
  )
}
