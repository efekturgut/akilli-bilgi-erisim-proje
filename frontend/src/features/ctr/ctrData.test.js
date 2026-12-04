import { expect, it } from 'vitest'
import { toCtrChartRows, toScatterPoints, toLatencyRows, bestBy, formatMs, formatProbability } from './ctrData.js'

const latest = { results: [
  { name: 'A', mode: 'Proportional', meanEstimatedCtr: 0.4, meanExpectedClicks: 2, meanFirstResultCtr: 0.7 },
  { name: 'B', mode: 'Boolean', meanEstimatedCtr: 0.9, meanExpectedClicks: 3, meanFirstResultCtr: 0.1 },
  { name: 'B', mode: 'Proportional', meanEstimatedCtr: 0.8, meanExpectedClicks: 1, meanFirstResultCtr: 0.3 },
] }

it.each([
  ['ctr', [{ name: 'B', proportional: 0.8, boolean: 0.9 }, { name: 'A', proportional: 0.4, boolean: null }]],
  ['expected', [{ name: 'A', proportional: 2, boolean: null }, { name: 'B', proportional: 1, boolean: 3 }]],
  ['first', [{ name: 'A', proportional: 0.7, boolean: null }, { name: 'B', proportional: 0.3, boolean: 0.1 }]],
])('groups and sorts the %s metric without mutating input', (metric, expected) => {
  const before = structuredClone(latest)
  expect(toCtrChartRows(latest, metric)).toEqual(expected)
  expect(latest).toEqual(before)
})

it('omits null scatter metrics but keeps zeros from summary.results', () => {
  expect(toScatterPoints({ results: [
    { name: 'A', mode: 'Boolean', precisionAt10: 0, estimatedCtr: 0 },
    { name: 'B', precisionAt10: null, estimatedCtr: 0.8 },
    { name: 'C', precisionAt10: 0.8, estimatedCtr: null },
  ] })).toEqual([{ name: 'A', mode: 'Boolean', x: 0, y: 0 }])
})

it('combines latency modes and keeps absent modes null', () => {
  expect(toLatencyRows({ latencies: [
    { name: 'A', mode: 'Boolean', medianMs: 0.2, p95Ms: 0.4 },
    { name: 'A', mode: 'Proportional', medianMs: 0.1, p95Ms: 0.3 },
    { name: 'B', mode: 'Boolean', medianMs: 0, p95Ms: 0 },
  ] })).toEqual([
    { name: 'A', proportionalMedian: 0.1, booleanMedian: 0.2, proportionalP95: 0.3, booleanP95: 0.4 },
    { name: 'B', proportionalMedian: null, booleanMedian: 0, proportionalP95: null, booleanP95: 0 },
  ])
})

it('finds the maximum ignoring nulls and keeping the first tie', () => {
  const rows = [{ value: null }, { value: 0 }, { value: 0.9 }, { value: 0.9 }]
  expect(bestBy(rows, 'value')).toBe(rows[2])
  expect(bestBy(rows.slice(0, 2), 'value')).toBe(rows[1])
  expect(bestBy([{ value: null }], 'value')).toBeNull()
})

it('handles missing data', () => {
  expect(toCtrChartRows(null, 'ctr')).toEqual([])
  expect(toScatterPoints(null)).toEqual([])
  expect(toLatencyRows(null)).toEqual([])
  expect(bestBy([], 'value')).toBeNull()
})

it('formats finite numbers with two decimals and missing values as a dash', () => {
  expect(formatMs(0.166)).toBe('0.17 ms')
  expect(formatProbability(0.9322)).toBe('0.93')
  expect(formatMs(0)).toBe('0.00 ms')
  expect(formatProbability(1)).toBe('1.00')
  for (const value of [null, undefined, NaN, Infinity]) {
    expect(formatMs(value)).toBe('—')
    expect(formatProbability(value)).toBe('—')
  }
})
