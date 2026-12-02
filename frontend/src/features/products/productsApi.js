import { getJson } from '../../services/apiClient.js'
import { filtersToSearchParams } from '../filtering/filterQuery.js'

// Sayfalı ürün listesi: { items, page, pageSize, totalCount, totalPages }
// filters verilirse parametrik filtre parametreleri de sorguya eklenir.
export function getProducts(page, pageSize, { signal, filters } = {}) {
  const query = new URLSearchParams({ page, pageSize })
  if (filters) filtersToSearchParams(filters, query)
  return getJson(`/products?${query}`, { signal })
}

// Tek ürün detayı
export function getProduct(id, { signal } = {}) {
  return getJson(`/products/${encodeURIComponent(id)}`, { signal })
}
