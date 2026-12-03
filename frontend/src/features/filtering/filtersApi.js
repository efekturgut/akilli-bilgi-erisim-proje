import { getJson } from '../../services/apiClient.js'

// Filtre seçenekleri: { categories: [{ value, count }], brands: [{ value, count }], minPrice, maxPrice }
export function getFilterOptions({ signal } = {}) {
  return getJson('/filters/options', { signal })
}
