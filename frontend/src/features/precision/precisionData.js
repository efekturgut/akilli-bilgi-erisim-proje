// Precision deney sonucunu grafik ve tablolar için dönüştüren saf fonksiyonlar.
// result: GET /experiments/precision/latest yanıtı ({ results: [{ name, mode, meanPrecisionAt5, ... }] })

const MODES = { Proportional: 'proportional', Boolean: 'boolean' }

// Kombinasyon başına bir satır: { name, proportionalP5, proportionalP10, booleanP5, booleanP10 }
// Sıralama: Proportional P@10'a göre azalan.
export function toChartRows(result) {
  const rows = new Map()
  for (const item of result?.results ?? []) {
    const prefix = MODES[item.mode]
    if (!prefix) continue
    const row = rows.get(item.name) ?? { name: item.name }
    row[`${prefix}P5`] = item.meanPrecisionAt5
    row[`${prefix}P10`] = item.meanPrecisionAt10
    rows.set(item.name, row)
  }
  return [...rows.values()].sort((a, b) => (b.proportionalP10 ?? 0) - (a.proportionalP10 ?? 0))
}

// En yüksek P@10'a sahip sonuç (eşitlikte P@5); sonuç yoksa null.
export function bestResult(result) {
  let best = null
  for (const item of result?.results ?? []) {
    if (
      !best ||
      item.meanPrecisionAt10 > best.meanPrecisionAt10 ||
      (item.meanPrecisionAt10 === best.meanPrecisionAt10 && item.meanPrecisionAt5 > best.meanPrecisionAt5)
    ) {
      best = item
    }
  }
  return best
}

// Sorgu × kombinasyon matrisi (seçilen mod ve metrik için).
// metric: 'p5' | 'p10'
// Dönüş: { columns: [kombinasyon adları], rows: [{ queryId, query, values: { [ad]: değer } }] }
export function queryMatrix(result, mode, metric) {
  const key = metric === 'p5' ? 'precisionAt5' : 'precisionAt10'
  const columns = []
  const rows = new Map()
  for (const item of result?.results ?? []) {
    if (item.mode !== mode) continue
    columns.push(item.name)
    for (const q of item.queries) {
      const row = rows.get(q.queryId) ?? { queryId: q.queryId, query: q.query, values: {} }
      row.values[item.name] = q[key]
      rows.set(q.queryId, row)
    }
  }
  return { columns, rows: [...rows.values()] }
}

// 0.7666 → "0.77"; sayı değilse "—".
export function formatPrecision(x) {
  return typeof x === 'number' && Number.isFinite(x) ? x.toFixed(2) : '—'
}
