import { describe, expect, it } from 'vitest'
import { isValidWeights, normalizeWeights, roundWeights, sumWeights } from './weights.js'

const defaults = { title: 0.4, brand: 0.3, description: 0.2, review: 0.1 }

describe('ranking weights', () => {
  it('sums the four zones', () => {
    expect(sumWeights(defaults)).toBeCloseTo(1)
  })

  it.each([
    [0.1, true],
    [0.1004, true],
    [0.099, true],
    [0.101, true],
    [0.102, false],
    [Number.NaN, false],
  ])('validates the sum with review weight %s', (review, expected) => {
    expect(isValidWeights({ ...defaults, review })).toBe(expected)
  })

  it('rejects a negative weight even when the sum is one', () => {
    expect(isValidWeights({ title: -0.1, brand: 0.5, description: 0.3, review: 0.3 })).toBe(false)
  })

  it('normalizes proportionally without changing the source weights', () => {
    const weights = { title: 0.5, brand: 0.5, description: 0.5, review: 0 }
    const normalized = normalizeWeights(weights)

    expect(normalized).toEqual({ title: 1 / 3, brand: 1 / 3, description: 1 / 3, review: 0 })
    expect(isValidWeights(normalized)).toBe(true)
    expect(sumWeights(weights)).toBe(1.5)
  })

  it('returns defaults when the total is zero', () => {
    expect(normalizeWeights({ title: 0, brand: 0, description: 0, review: 0 })).toEqual(defaults)
  })

  it('rounds each weight to two decimal places', () => {
    expect(roundWeights({ title: 0.145, brand: 0.334, description: 0.2, review: 0 }, 2)).toEqual({
      title: 0.15, brand: 0.33, description: 0.2, review: 0,
    })
  })
})
