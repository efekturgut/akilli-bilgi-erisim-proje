// Filtre nesnesi ↔ URL sorgu parametreleri dönüşümleri (saf fonksiyonlar).
// Filtre biçimi: { minPrice, maxPrice, minRating, categories: [], brands: [] }

const NUMBER_KEYS = ['minPrice', 'maxPrice', 'minRating']

export const emptyFilters = Object.freeze({
  minPrice: null,
  maxPrice: null,
  minRating: null,
  categories: [],
  brands: [],
})

export function isEmptyFilters(filters) {
  return (
    NUMBER_KEYS.every((key) => filters[key] == null) &&
    filters.categories.length === 0 &&
    filters.brands.length === 0
  )
}

// Filtreleri verilen URLSearchParams'a yazar (önceki filtre parametreleri silinir).
// category/brand backend'in beklediği gibi tekrarlanan parametre olur: ?category=A&category=B
export function filtersToSearchParams(filters, params = new URLSearchParams()) {
  for (const key of [...NUMBER_KEYS, 'category', 'brand']) params.delete(key)

  for (const key of NUMBER_KEYS) {
    if (filters[key] != null) params.set(key, String(filters[key]))
  }
  for (const category of filters.categories) params.append('category', category)
  for (const brand of filters.brands) params.append('brand', brand)

  return params
}

// URL'den filtre nesnesi üretir; sayıya çevrilemeyen değerler ve boş metinler yok sayılır.
export function searchParamsToFilters(params) {
  const readNumber = (key) => {
    const raw = params.get(key)?.trim()
    if (!raw) return null
    const number = Number(raw)
    return Number.isFinite(number) ? number : null
  }
  const readList = (key) => [
    ...new Set(params.getAll(key).map((value) => value.trim()).filter(Boolean)),
  ]

  return {
    minPrice: readNumber('minPrice'),
    maxPrice: readNumber('maxPrice'),
    minRating: readNumber('minRating'),
    categories: readList('category'),
    brands: readList('brand'),
  }
}
