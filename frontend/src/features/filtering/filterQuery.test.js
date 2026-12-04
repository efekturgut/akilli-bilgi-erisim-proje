import { describe, expect, it } from 'vitest'
import {
  emptyFilters,
  filtersToSearchParams,
  isEmptyFilters,
  searchParamsToFilters,
} from './filterQuery.js'

describe('filterQuery', () => {
  it('writes categories and brands as repeated parameters', () => {
    const params = filtersToSearchParams({
      ...emptyFilters,
      categories: ['Telefon', 'Kulaklık'],
      brands: ['Samsung'],
    })

    expect(params.getAll('category')).toEqual(['Telefon', 'Kulaklık'])
    expect(params.getAll('brand')).toEqual(['Samsung'])
  })

  it('skips empty values', () => {
    expect(filtersToSearchParams(emptyFilters).toString()).toBe('')
    expect(isEmptyFilters(emptyFilters)).toBe(true)
  })

  it('round-trips filters through the URL', () => {
    const filters = {
      minPrice: 10000,
      maxPrice: 30000,
      minRating: 4.5,
      categories: ['Telefon', 'Kulaklık'],
      brands: ['Apple'],
    }
    const params = new URLSearchParams(filtersToSearchParams(filters).toString())

    expect(searchParamsToFilters(params)).toEqual(filters)
    expect(isEmptyFilters(filters)).toBe(false)
  })

  it('ignores invalid numbers and blank values', () => {
    const filters = searchParamsToFilters(
      new URLSearchParams('minPrice=abc&maxPrice=&minRating=4&category=%20&page=3'),
    )

    expect(filters).toEqual({ ...emptyFilters, minRating: 4 })
  })
})
