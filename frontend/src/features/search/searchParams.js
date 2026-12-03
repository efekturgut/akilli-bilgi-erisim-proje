import { emptyFilters, filtersToSearchParams, searchParamsToFilters } from '../filtering/filterQuery.js'
import { DEFAULT_WEIGHTS, isValidWeights } from '../ranking/weights.js'

const WEIGHT_PARAMS = Object.entries({
  title: 'wTitle',
  brand: 'wBrand',
  description: 'wDescription',
  review: 'wReview',
})

export function defaultSearchState() {
  return {
    q: '',
    page: 1,
    mode: 'proportional',
    weights: { ...DEFAULT_WEIGHTS },
    filters: emptyFilters,
  }
}

function normalizePage(page) {
  return Number.isInteger(page) && page > 0 && page <= 2_147_483_647 ? page : 1
}

export function searchStateToParams({
  q = '',
  page = 1,
  mode = 'proportional',
  weights = DEFAULT_WEIGHTS,
  filters = emptyFilters,
}) {
  const params = new URLSearchParams({ q })
  const searchPage = normalizePage(page)
  if (searchPage > 1) params.set('page', String(searchPage))
  if (mode === 'boolean') params.set('mode', mode)

  const hasAllWeights = WEIGHT_PARAMS.every(([zone]) => Number.isFinite(weights?.[zone]))
  const hasChangedWeights = hasAllWeights && WEIGHT_PARAMS.some(([zone]) => weights[zone] !== DEFAULT_WEIGHTS[zone])
  if (hasChangedWeights) {
    for (const [zone, key] of WEIGHT_PARAMS) params.set(key, String(weights[zone]))
  }

  return filtersToSearchParams(filters, params)
}

export function paramsToSearchState(params) {
  const state = defaultSearchState()
  const weights = Object.fromEntries(WEIGHT_PARAMS.map(([zone, key]) => {
    const value = params.get(key)?.trim()
    return [zone, value ? Number(value) : NaN]
  }))
  const filters = searchParamsToFilters(params)

  if (filters.minPrice < 0) filters.minPrice = null
  if (filters.maxPrice < 0) filters.maxPrice = null
  if (filters.minRating < 0 || filters.minRating > 5) filters.minRating = null
  if (filters.minPrice !== null && filters.maxPrice !== null && filters.minPrice > filters.maxPrice) {
    filters.minPrice = null
    filters.maxPrice = null
  }

  return {
    q: params.get('q') ?? state.q,
    page: normalizePage(Number(params.get('page'))),
    mode: params.get('mode')?.toLowerCase() === 'boolean' ? 'boolean' : state.mode,
    weights: isValidWeights(weights) ? weights : state.weights,
    filters,
  }
}
