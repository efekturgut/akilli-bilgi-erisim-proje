import { useEffect, useId, useRef, useState } from 'react'
import { formatCompactPrice } from '../products/formatters.js'
import { emptyFilters, filtersToSearchParams } from './filterQuery.js'

const VISIBLE_BRAND_COUNT = 10
const RATING_CHOICES = [
  { label: 'Hepsi', value: null },
  { label: '3+', value: 3 },
  { label: '4+', value: 4 },
  { label: '4.5+', value: 4.5 },
]

// URL'deki değeri listedeki orijinal yazıma çevirir (harf duyarsız: "samsung" → "Samsung").
// Listede olmayan değer olduğu gibi kalır.
function toOriginalSpelling(values, facets) {
  return values.map(
    (value) =>
      facets.find((facet) => facet.value.toLocaleLowerCase('tr-TR') === value.toLocaleLowerCase('tr-TR'))
        ?.value ?? value,
  )
}

// Fiyat input'ları metin olarak tutulur; boş bırakılan alan "sınır yok" demektir.
function toDraft(filters, options) {
  return {
    ...filters,
    minPrice: filters.minPrice ?? '',
    maxPrice: filters.maxPrice ?? '',
    categories: toOriginalSpelling(filters.categories, options.categories),
    brands: toOriginalSpelling(filters.brands, options.brands),
  }
}

function fromDraft(draft) {
  const toNumber = (text) => (text === '' ? null : Number(text))
  return { ...draft, minPrice: toNumber(draft.minPrice), maxPrice: toNumber(draft.maxPrice) }
}

// Listede varsa değeri çıkarır, yoksa ekler (checkbox davranışı).
function toggle(list, value) {
  return list.includes(value) ? list.filter((item) => item !== value) : [...list, value]
}

export default function FilterPanel({ options, value, onApply, onClear, applyMode = 'button' }) {
  const panelId = useId()
  const [draft, setDraft] = useState(() => toDraft(value, options))
  const [brandQuery, setBrandQuery] = useState('')
  const [showAllBrands, setShowAllBrands] = useState(false)
  const lastInstantApply = useRef(null)
  const appliesInstantly = applyMode === 'instant'
  const priceRangeId = `${panelId}-price-range`

  useEffect(() => {
    const nextDraft = toDraft(value, options)
    const echoesSelection = lastInstantApply.current === filtersToSearchParams(value).toString()
    lastInstantApply.current = null

    // Anında uygulanan seçimin dönüşünde henüz gönderilmemiş fiyatları koru.
    setDraft((current) => echoesSelection
      ? { ...nextDraft, minPrice: current.minPrice, maxPrice: current.maxPrice }
      : nextDraft)
  }, [value, options])

  const query = brandQuery.trim().toLocaleLowerCase('tr-TR')
  const matchingBrands = options.brands.filter((brand) =>
    brand.value.toLocaleLowerCase('tr-TR').includes(query),
  )
  // Seçili markalar ilk 10'un dışında kalsa da görünür olsun.
  const visibleBrands = showAllBrands
    ? matchingBrands
    : matchingBrands.filter(
        (brand, index) => index < VISIBLE_BRAND_COUNT || draft.brands.includes(brand.value),
      )

  const changeSelection = (changes) => {
    const nextDraft = { ...draft, ...changes }
    setDraft(nextDraft)
    if (appliesInstantly) {
      const applied = { ...nextDraft, minPrice: value.minPrice, maxPrice: value.maxPrice }
      lastInstantApply.current = filtersToSearchParams(applied).toString()
      onApply(applied)
    }
  }

  const handleSubmit = (event) => {
    event.preventDefault()
    lastInstantApply.current = null
    onApply(fromDraft(draft))
  }

  const handleClear = () => {
    lastInstantApply.current = null
    setDraft(toDraft(emptyFilters, options))
    setBrandQuery('')
    onClear()
  }

  return (
    <form className="filter-panel" onSubmit={handleSubmit}>
      <fieldset>
        <legend>Fiyat (₺)</legend>
        <div className="filter-price">
          <label>
            <span className="visually-hidden">En düşük fiyat</span>
            <input
              type="number"
              min={0}
              inputMode="decimal"
              placeholder="En az"
              aria-describedby={priceRangeId}
              value={draft.minPrice}
              onChange={(event) => setDraft({ ...draft, minPrice: event.target.value })}
            />
          </label>
          <label>
            <span className="visually-hidden">En yüksek fiyat</span>
            <input
              type="number"
              min={0}
              inputMode="decimal"
              placeholder="En çok"
              aria-describedby={priceRangeId}
              value={draft.maxPrice}
              onChange={(event) => setDraft({ ...draft, maxPrice: event.target.value })}
            />
          </label>
        </div>
        <small id={priceRangeId} className="filter-count">
          {formatCompactPrice(options.minPrice)} – {formatCompactPrice(options.maxPrice)}
        </small>
      </fieldset>

      <fieldset>
        <legend>Kategori</legend>
        <ul className="filter-options">
          {options.categories.map((category) => (
            <li key={category.value}>
              <label>
                <input
                  type="checkbox"
                  checked={draft.categories.includes(category.value)}
                  onChange={() =>
                    changeSelection({ categories: toggle(draft.categories, category.value) })
                  }
                />
                {category.value} <span className="filter-count">({category.count})</span>
              </label>
            </li>
          ))}
        </ul>
      </fieldset>

      <fieldset>
        <legend>Marka</legend>
        <input
          type="search"
          className="filter-search"
          placeholder="Marka ara"
          aria-label="Marka ara"
          value={brandQuery}
          onChange={(event) => setBrandQuery(event.target.value)}
        />
        <ul className="filter-options">
          {visibleBrands.map((brand) => (
            <li key={brand.value}>
              <label>
                <input
                  type="checkbox"
                  checked={draft.brands.includes(brand.value)}
                  onChange={() => changeSelection({ brands: toggle(draft.brands, brand.value) })}
                />
                {brand.value} <span className="filter-count">({brand.count})</span>
              </label>
            </li>
          ))}
        </ul>
        {matchingBrands.length === 0 && <p className="filter-count">Marka bulunamadı.</p>}
        {matchingBrands.length > VISIBLE_BRAND_COUNT && (
          <button type="button" className="link-button" onClick={() => setShowAllBrands(!showAllBrands)}>
            {showAllBrands ? 'Daha az göster' : `Tümünü göster (${matchingBrands.length})`}
          </button>
        )}
      </fieldset>

      <fieldset>
        <legend>Minimum puan</legend>
        <div className="filter-rating">
          {RATING_CHOICES.map((choice) => (
            <label key={choice.label}>
              <input
                type="radio"
                name={`${panelId}-rating`}
                checked={draft.minRating === choice.value}
                onChange={() => changeSelection({ minRating: choice.value })}
              />
              {choice.label}
            </label>
          ))}
        </div>
      </fieldset>

      <div className="filter-actions">
        <button type="submit">{appliesInstantly ? 'Uygula' : 'Filtrele'}</button>
        <button type="button" onClick={handleClear}>Filtreleri temizle</button>
      </div>
    </form>
  )
}
