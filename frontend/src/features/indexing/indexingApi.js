import { getJson } from '../../services/apiClient.js'

export function getIndexStats(top = 5, { signal } = {}) {
  return getJson(`/index/stats?top=${encodeURIComponent(top)}`, { signal })
}

export function getZoneTerms(zone, prefix = '', take = 50, { signal } = {}) {
  const query = `prefix=${encodeURIComponent(prefix)}&take=${encodeURIComponent(take)}`
  return getJson(`/index/${encodeURIComponent(zone)}/terms?${query}`, { signal })
}

export function getPostings(zone, term, take = 100, { signal } = {}) {
  const path = `/index/${encodeURIComponent(zone)}/postings/${encodeURIComponent(term)}`
  return getJson(`${path}?take=${encodeURIComponent(take)}`, { signal })
}
