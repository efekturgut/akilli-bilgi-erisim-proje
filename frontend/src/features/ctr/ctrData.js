import { formatPrecision } from '../precision/precisionData.js'

const MODES = { Proportional: 'proportional', Boolean: 'boolean' }
const METRICS = { ctr: 'meanEstimatedCtr', expected: 'meanExpectedClicks', first: 'meanFirstResultCtr' }

// Tahmini CTR metriklerini ad bazında birleştirir; eksik modlar null kalır.
export function toCtrChartRows(latest, metric) {
  const rows = new Map()
  for (const item of latest?.results ?? []) {
    const mode = MODES[item.mode]
    if (!mode) continue
    const row = rows.get(item.name) ?? { name: item.name, proportional: null, boolean: null }
    row[mode] = item[METRICS[metric]] ?? null
    rows.set(item.name, row)
  }
  return [...rows.values()].sort((a, b) => (b.proportional ?? -Infinity) - (a.proportional ?? -Infinity))
}

// Summary endpoint'i satırları results alanında döndürür; sıfır geçerli bir metriktir.
export function toScatterPoints(summary) {
  return (summary?.results ?? [])
    .filter(row => row.precisionAt10 != null && row.estimatedCtr != null)
    .map(row => ({ name: row.name, mode: row.mode, x: row.precisionAt10, y: row.estimatedCtr }))
}

export function toLatencyRows(latest) {
  const rows = new Map()
  for (const item of latest?.latencies ?? []) {
    const mode = MODES[item.mode]
    if (!mode) continue
    const row = rows.get(item.name) ?? {
      name: item.name, proportionalMedian: null, booleanMedian: null,
      proportionalP95: null, booleanP95: null,
    }
    row[`${mode}Median`] = item.medianMs ?? null
    row[`${mode}P95`] = item.p95Ms ?? null
    rows.set(item.name, row)
  }
  return [...rows.values()]
}

// Null metrikleri atlar; eşitlikte ilk satırı korur.
export function bestBy(rows, key) {
  let best = null
  for (const row of rows ?? []) {
    if (row[key] != null && (best === null || row[key] > best[key])) best = row
  }
  return best
}

export function formatProbability(x) {
  return formatPrecision(x)
}

export function formatMs(x) {
  const formatted = formatPrecision(x)
  return formatted === '—' ? formatted : `${formatted} ms`
}
