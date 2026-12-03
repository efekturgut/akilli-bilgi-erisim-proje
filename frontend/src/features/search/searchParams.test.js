import { describe, expect, it } from 'vitest'
import { DEFAULT_WEIGHTS } from '../ranking/weights.js'
import { defaultSearchState, paramsToSearchState, searchStateToParams } from './searchParams.js'

const customWeights = { title: 0.1, brand: 0.2, description: 0.3, review: 0.4 }

describe('searchParams', () => {
  it('round-trips a query with custom weights, mode, page, and filters', () => {
    const state = {
      q: 'samsung kılıf',
      page: 3,
      mode: 'boolean',
      weights: customWeights,
      filters: {
        minPrice: 500,
        maxPrice: 30000,
        minRating: 4.5,
        categories: ['Telefon', 'Teknolojik Aksesuarlar'],
        brands: ['Samsung', 'Spigen'],
      },
    }

    const params = new URLSearchParams(searchStateToParams(state).toString())

    expect(paramsToSearchState(params)).toEqual(state)
  })

  it('writes q while omitting page one, proportional mode, and default weights', () => {
    expect(searchStateToParams(defaultSearchState()).toString()).toBe('q=')
  })

  it('writes all four values for custom weights, including zero', () => {
    const weights = { title: 0, brand: 0.2, description: 0.3, review: 0.5 }
    const params = searchStateToParams({ ...defaultSearchState(), weights })

    expect(Object.fromEntries(params)).toEqual({
      q: '',
      wTitle: '0',
      wBrand: '0.2',
      wDescription: '0.3',
      wReview: '0.5',
    })
  })

  it('uses the default weights when one weight is missing', () => {
    const params = new URLSearchParams('wTitle=0&wBrand=0.3&wDescription=0.7')

    expect(paramsToSearchState(params).weights).toEqual(DEFAULT_WEIGHTS)
  })

  it('preserves repeated category parameters', () => {
    const params = new URLSearchParams('category=Telefon&category=Teknolojik+Aksesuarlar')
    const state = paramsToSearchState(params)

    expect(state.filters.categories).toEqual(['Telefon', 'Teknolojik Aksesuarlar'])
    expect(searchStateToParams(state).getAll('category')).toEqual(state.filters.categories)
  })

  it('uses defaults for missing or invalid values', () => {
    expect(paramsToSearchState(new URLSearchParams())).toEqual(defaultSearchState())

    const params = new URLSearchParams(
      'page=1.5&mode=xyz&wTitle=1&wBrand=1&wDescription=0&wReview=0&minPrice=5000&maxPrice=100&minRating=6',
    )

    expect(paramsToSearchState(params)).toEqual(defaultSearchState())
  })
})
