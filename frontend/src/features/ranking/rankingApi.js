import { getJson, postJson } from '../../services/apiClient.js'

export function getDefaultWeights({ signal } = {}) {
  return getJson('/ranking/weights/default', { signal })
}

export function scoreQuery({ query, weights, mode, top }, { signal } = {}) {
  return postJson('/ranking/score', { query, weights, mode, top }, { signal })
}
