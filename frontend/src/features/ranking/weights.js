export const ZONE_LABELS = Object.freeze({
  title: 'Başlık',
  brand: 'Marka',
  description: 'Açıklama',
  review: 'Yorum',
})

const ZONES = Object.keys(ZONE_LABELS)
export const DEFAULT_WEIGHTS = Object.freeze({ title: 0.4, brand: 0.3, description: 0.2, review: 0.1 })
const TOLERANCE = 0.001

export function sumWeights(weights) {
  return ZONES.reduce((sum, zone) => sum + weights[zone], 0)
}

export function isValidWeights(weights) {
  const inRange = ZONES.every((zone) => {
    const weight = weights[zone]
    return Number.isFinite(weight) && weight >= 0 && weight <= 1
  })

  // Kayan nokta hatası, tolerans sınırındaki toplamı geçersiz yapmasın.
  return inRange && Math.abs(sumWeights(weights) - 1) <= TOLERANCE + Number.EPSILON
}

export function normalizeWeights(weights) {
  const total = sumWeights(weights)
  if (total === 0) return { ...DEFAULT_WEIGHTS }

  return Object.fromEntries(ZONES.map((zone) => [zone, weights[zone] / total]))
}

export function roundWeights(weights, precision = 2) {
  const scale = 10 ** precision
  return Object.fromEntries(ZONES.map((zone) => [
    zone, Math.round((weights[zone] + Number.EPSILON) * scale) / scale,
  ]))
}
