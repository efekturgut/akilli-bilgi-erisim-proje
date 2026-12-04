import { getJson, postJson } from '../../services/apiClient.js'

// Serbest metni ön işler: { original, normalized, tokens, removedStopWords, tokenCount }
export function analyzeText(text, { signal } = {}) {
  return postJson('/preprocessing/analyze', { text }, { signal })
}

// Bir ürünün bölgelerini ön işler: { productId, title, brand, description, review }
// (her bölge analyzeText ile aynı yapıdadır)
export function getProductPreprocessing(id, { signal } = {}) {
  return getJson(`/preprocessing/products/${encodeURIComponent(id)}`, { signal })
}
