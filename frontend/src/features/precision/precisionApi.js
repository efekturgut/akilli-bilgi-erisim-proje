import { getJson, postJson } from '../../services/apiClient.js'

// Ağırlık kombinasyonları: [{ name, description, weights }]
export function getCombinations({ signal } = {}) {
  return getJson('/experiments/precision/combinations', { signal })
}

// Test sorguları: [{ id, query, intent, relevanceRule, relevantCount }]
export function getTestQueries({ signal } = {}) {
  return getJson('/experiments/precision/queries', { signal })
}

// Son kaydedilmiş deney sonucu; henüz deney çalıştırılmadıysa (404) null döner.
export async function getLatestExperiment({ signal } = {}) {
  try {
    return await getJson('/experiments/precision/latest', { signal })
  } catch (error) {
    if (error.status === 404) return null
    throw error
  }
}

// Deneyi yeniden çalıştırır: sonuç + savedFile + elapsedMilliseconds
export function runExperiment({ signal } = {}) {
  return postJson('/experiments/precision/run', {}, { signal })
}
