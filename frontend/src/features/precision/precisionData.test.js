import { describe, expect, it } from 'vitest'
import { bestResult, formatPrecision, queryMatrix, toChartRows } from './precisionData.js'

function item(name, mode, p5, p10, queries = []) {
  return { name, description: '', weights: {}, mode, meanPrecisionAt5: p5, meanPrecisionAt10: p10, queries }
}

const q = (queryId, p5, p10) => ({ queryId, query: `sorgu ${queryId}`, relevantCount: 3, precisionAt5: p5, precisionAt10: p10, retrievedAt10: [] })

const result = {
  runAt: '2026-12-03T22:28:55Z',
  queryCount: 2,
  productCount: 10,
  results: [
    item('A', 'Proportional', 0.6, 0.5, [q('q1', 0.8, 0.6), q('q2', 0.4, 0.4)]),
    item('A', 'Boolean', 0.5, 0.4, [q('q1', 0.6, 0.5), q('q2', 0.4, 0.3)]),
    item('B', 'Proportional', 0.7, 0.8, [q('q1', 1, 0.9), q('q2', 0.4, 0.7)]),
    item('B', 'Boolean', 0.9, 0.8, [q('q1', 1, 0.8), q('q2', 0.8, 0.8)]),
  ],
}

describe('toChartRows', () => {
  it('merges modes per combination and sorts by proportional P@10 descending', () => {
    expect(toChartRows(result)).toEqual([
      { name: 'B', proportionalP5: 0.7, proportionalP10: 0.8, booleanP5: 0.9, booleanP10: 0.8 },
      { name: 'A', proportionalP5: 0.6, proportionalP10: 0.5, booleanP5: 0.5, booleanP10: 0.4 },
    ])
  })

  it('returns an empty list for a missing result', () => {
    expect(toChartRows(null)).toEqual([])
  })
})

describe('bestResult', () => {
  it('picks the highest P@10 and breaks ties with P@5', () => {
    const best = bestResult(result)
    expect(best.name).toBe('B')
    expect(best.mode).toBe('Boolean')
  })

  it('returns null when there are no results', () => {
    expect(bestResult({ results: [] })).toBeNull()
  })
})

describe('queryMatrix', () => {
  it('builds query rows with one column per combination for the chosen mode and metric', () => {
    expect(queryMatrix(result, 'Boolean', 'p5')).toEqual({
      columns: ['A', 'B'],
      rows: [
        { queryId: 'q1', query: 'sorgu q1', values: { A: 0.6, B: 1 } },
        { queryId: 'q2', query: 'sorgu q2', values: { A: 0.4, B: 0.8 } },
      ],
    })
    expect(queryMatrix(result, 'Proportional', 'p10').rows[1].values).toEqual({ A: 0.4, B: 0.7 })
  })
})

describe('formatPrecision', () => {
  it('formats with two decimals', () => {
    expect(formatPrecision(0.7666)).toBe('0.77')
    expect(formatPrecision(1)).toBe('1.00')
    expect(formatPrecision(undefined)).toBe('—')
  })
})
