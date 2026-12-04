// API'nin camelCase bölge anahtarları korunur; yalnızca pozitif bölge skorları eşleşmedir.
export function matchedZones(item) {
  return Object.entries(item.zoneScores ?? {}).filter(([, score]) => score > 0).map(([zone]) => zone)
}

export function matchLabel(item) {
  const zones = matchedZones(item)
  if (zones.length === 1 && zones.includes('review')) return 'Yalnızca yorumda geçiyor'
  if (zones.length === 1 && zones.includes('description')) return 'Yalnızca açıklamada geçiyor'
  if (zones.length === 2 && zones.includes('review') && zones.includes('description')) {
    return 'Başlık ve markada geçmiyor'
  }
  return null
}

// Eşik yalnızca görüntülenen kümenin bilgilendirme mesajını belirler; sıralama değişmez.
export function isWeakResultSet(items) {
  return items.length > 0 && items.every(item => item.score < 0.2)
}
