import { getJson } from '../../services/apiClient.js'
import { searchStateToParams } from './searchParams.js'

export function searchProducts(state, { signal } = {}) {
  const params = searchStateToParams(state)
  return getJson(`/search?${params}`, { signal })
}
