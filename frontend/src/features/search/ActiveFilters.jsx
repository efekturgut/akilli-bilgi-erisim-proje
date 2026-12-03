import { emptyFilters } from '../filtering/filterQuery.js'
import { formatCompactPrice } from '../products/formatters.js'

function getActiveFilters(filters) {
  const chips = [
    ...filters.categories.map((category) => ({
      id: `category:${category}`,
      label: `Kategori: ${category}`,
      remove: () => ({ ...filters, categories: filters.categories.filter((value) => value !== category) }),
    })),
    ...filters.brands.map((brand) => ({
      id: `brand:${brand}`,
      label: `Marka: ${brand}`,
      remove: () => ({ ...filters, brands: filters.brands.filter((value) => value !== brand) }),
    })),
  ]

  const { minPrice, maxPrice, minRating } = filters
  if (minPrice != null || maxPrice != null) {
    let label
    if (minPrice == null) {
      label = `Fiyat ≤ ${formatCompactPrice(maxPrice)}`
    } else if (maxPrice == null) {
      label = `Fiyat ≥ ${formatCompactPrice(minPrice)}`
    } else {
      label = `${formatCompactPrice(minPrice)}–${formatCompactPrice(maxPrice)}`
    }
    chips.push({
      id: 'price',
      label,
      remove: () => ({ ...filters, minPrice: null, maxPrice: null }),
    })
  }
  if (minRating != null) {
    chips.push({
      id: 'rating',
      label: `Puan ≥ ${minRating}`,
      remove: () => ({ ...filters, minRating: null }),
    })
  }

  return chips
}

export default function ActiveFilters({ filters, onChange }) {
  const chips = getActiveFilters(filters)
  if (chips.length === 0) return null

  return (
    <section className="active-filters" aria-label="Uygulanmış filtreler">
      {chips.map(({ id, label, remove }) => (
        <button
          key={id}
          type="button"
          className="chip active-filter-chip"
          aria-label={`${label} filtresini kaldır`}
          onClick={() => onChange(remove())}
        >
          {label} <span aria-hidden="true">✕</span>
        </button>
      ))}
      {chips.length >= 2 && (
        <button type="button" className="link-button active-filters-clear" onClick={() => onChange(emptyFilters)}>
          Tümünü temizle
        </button>
      )}
    </section>
  )
}
