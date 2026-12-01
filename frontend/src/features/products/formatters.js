// Kart ve detay sayfasında ortak kullanılan biçimlendiriciler.

const priceFormatter = new Intl.NumberFormat('tr-TR', {
  style: 'currency',
  currency: 'TRY',
})

// 1299.9 → "₺1.299,90"
export function formatPrice(price) {
  return priceFormatter.format(price)
}

// 4.25 → "★ 4.3"
export function formatRating(rating) {
  return `★ ${Number(rating).toFixed(1)}`
}
