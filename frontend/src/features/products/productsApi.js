import { getJson } from '../../services/apiClient.js'

// Sayfalı ürün listesi: { items, page, pageSize, totalCount, totalPages }
export function getProducts(page, pageSize, { signal } = {}) {
  const query = new URLSearchParams({ page, pageSize })
  return getJson(`/products?${query}`, { signal })
}

// Tek ürün detayı
export function getProduct(id, { signal } = {}) {
  return getJson(`/products/${encodeURIComponent(id)}`, { signal })
}
