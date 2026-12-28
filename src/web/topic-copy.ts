import type { Subject } from '../shared/exam-schema.ts'
import type { TopicChoice } from '../shared/topic-schema.ts'

const list = new Intl.ListFormat('es')

export const describeTopics = (
  options: TopicChoice['options'],
  chosen: readonly string[],
): string => {
  const ids = options.map(({ id }) => id)
  const known = ids.filter((id) => chosen.includes(id))
  const [first] = known
  const [last] = known.toReversed()
  if (first === undefined || last === undefined) return 'Ningún tema'
  if (known.length === ids.length) return 'Todos los temas'
  if (known.length === 1) return `Tema ${first}`
  const isRun = ids.indexOf(last) - ids.indexOf(first) === known.length - 1
  return isRun && known.length > 2 ? `Temas ${first} al ${last}` : `Temas ${list.format(known)}`
}

export const hasNoTopics = (topics: readonly TopicChoice[], subject: Subject): boolean =>
  topics.some(
    (choice) =>
      choice.subject === subject && choice.options.length > 0 && choice.chosen.length === 0,
  )
