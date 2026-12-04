import { expect, it } from 'vitest'
import { matchedZones, matchLabel, isWeakResultSet } from './matchInfo.js'

it('returns only zones with a positive score without changing the input', () => {
  const item = { zoneScores: { title: 0, brand: -1, description: 0.2, review: 1 } }
  const before = structuredClone(item)
  expect(matchedZones(item)).toEqual(['description', 'review'])
  expect(item).toEqual(before)
  expect(matchedZones({})).toEqual([])
})

it.each([
  [{ review: 1, title: 0 }, 'Yalnızca yorumda geçiyor'],
  [{ description: 0.1 }, 'Yalnızca açıklamada geçiyor'],
  [{ review: 0.2, description: 0.1 }, 'Başlık ve markada geçmiyor'],
  [{ title: 0.1 }, null],
  [{ title: 0.1, review: 1 }, null],
  [{ brand: 0.1, description: 1 }, null],
  [{}, null],
])('describes matching zones %j', (zoneScores, expected) => {
  expect(matchLabel({ zoneScores })).toBe(expected)
})

it('uses a strict 0.2 maximum threshold and excludes empty sets', () => {
  expect(isWeakResultSet([])).toBe(false)
  expect(isWeakResultSet([{ score: 0 }, { score: 0.19999 }])).toBe(true)
  expect(isWeakResultSet([{ score: 0.1 }, { score: 0.2 }])).toBe(false)
  expect(isWeakResultSet([{ score: 0.9 }, { score: 0.1 }])).toBe(false)
})
