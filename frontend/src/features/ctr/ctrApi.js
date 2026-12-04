import { getJson, postJson } from '../../services/apiClient.js'

export function getClickModelParameters({ signal } = {}) {
  return getJson('/experiments/ctr/parameters', { signal })
}

// Henüz kaydedilmiş tahmini CTR deneyi yoksa null döner.
export async function getLatestCtr({ signal } = {}) {
  try {
    return await getJson('/experiments/ctr/latest', { signal })
  } catch (error) {
    if (error.status === 404) return null
    throw error
  }
}

export function runCtrExperiment({ signal } = {}) {
  return postJson('/experiments/ctr/run', {}, { signal })
}

// Controller'ın gerçek yanıtı: { precisionRunAt, ctrRunAt, results: [...] }.
export async function getExperimentSummary({ signal } = {}) {
  try {
    return await getJson('/experiments/summary', { signal })
  } catch (error) {
    if (error.status === 404) return null
    throw error
  }
}
