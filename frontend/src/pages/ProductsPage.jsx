import { useEffect, useMemo, useState } from 'react'
import { useSearchParams } from 'react-router-dom'
import { getProducts } from '../features/products/productsApi.js'
import ProductCard from '../features/products/ProductCard.jsx'
import FilterPanel from '../features/filtering/FilterPanel.jsx'
import FilterSidebar from '../features/filtering/FilterSidebar.jsx'
import { getFilterOptions } from '../features/filtering/filtersApi.js'
import {
  emptyFilters,
  filtersToSearchParams,
  searchParamsToFilters,
} from '../features/filtering/filterQuery.js'

const PAGE_SIZE = 20

// URL'deki ?page= değerini okur; geçersizse 1 kabul edilir.
function readPage(searchParams) {
  const page = Number.parseInt(searchParams.get('page'), 10)
  return Number.isInteger(page) && page > 0 ? page : 1
}

// Ürün listesi sayfası: sayfa numarası ve filtreler URL'de tutulur, ürünler grid halinde gösterilir.
export default function ProductsPage() {
  const [searchParams, setSearchParams] = useSearchParams()
  const page = readPage(searchParams)

  // Filtrelerin URL'deki metin hali; nesne yalnızca bu metin değişince yeniden üretilir.
  const filterKey = filtersToSearchParams(searchParamsToFilters(searchParams)).toString()
  const filters = useMemo(() => searchParamsToFilters(new URLSearchParams(filterKey)), [filterKey])

  const [data, setData] = useState(null)
  const [error, setError] = useState(null)
  const [loading, setLoading] = useState(true)
  // "Tekrar dene" bu sayacı artırarak aynı sayfa için isteği yeniden tetikler.
  const [reloadKey, setReloadKey] = useState(0)

  const [options, setOptions] = useState(null)
  const [optionsError, setOptionsError] = useState(null)

  // Filtre seçenekleri bir kez yüklenir; hata olursa liste yine çalışır.
  useEffect(() => {
    const controller = new AbortController()
    getFilterOptions({ signal: controller.signal })
      .then(setOptions)
      .catch((err) => {
        if (err.name !== 'AbortError') setOptionsError('Filtre seçenekleri yüklenemedi.')
      })
    return () => controller.abort()
  }, [])

  useEffect(() => {
    // Sayfa/filtre değişirse veya bileşen kaldırılırsa önceki istek iptal edilir.
    const controller = new AbortController()
    setLoading(true)
    setError(null)

    getProducts(page, PAGE_SIZE, { signal: controller.signal, filters })
      .then((result) => {
        setData(result)
        setLoading(false)
      })
      .catch((err) => {
        if (err.name === 'AbortError') return
        // 400'de backend'in Türkçe doğrulama mesajı gösterilir.
        setError(err.detail || err.message || 'Ürünler yüklenemedi.')
        setLoading(false)
      })

    return () => controller.abort()
  }, [page, filters, reloadKey])

  // Filtre değişince page parametresi yazılmaz, yani sayfa 1'e dönülür.
  const applyFilters = (nextFilters) => setSearchParams(filtersToSearchParams(nextFilters))

  const goToPage = (nextPage) => {
    const params = filtersToSearchParams(filters)
    params.set('page', String(nextPage))
    setSearchParams(params)
  }

  return (
    <>
      <h1>Ürünler</h1>

      <div className="products-layout">
        <FilterSidebar>
          {optionsError && <p className="filter-error">{optionsError}</p>}
          {!optionsError && !options && <p>Filtreler yükleniyor…</p>}
          {options && (
            <FilterPanel
              options={options}
              value={filters}
              onApply={applyFilters}
              onClear={() => applyFilters(emptyFilters)}
            />
          )}
        </FilterSidebar>

        <section>
          {loading && <p>Yükleniyor…</p>}

          {!loading && error && (
            <div className="error-box" role="alert">
              <p>{error}</p>
              <button type="button" onClick={() => setReloadKey((k) => k + 1)}>
                Tekrar dene
              </button>
            </div>
          )}

          {!loading && !error && data && (
            <>
              <p className="result-count">{data.totalCount} ürün bulundu</p>

              {data.items.length === 0 ? (
                <p>Bu sayfada ürün yok.</p>
              ) : (
                <div className="product-grid">
                  {data.items.map((product) => (
                    <ProductCard key={product.id} product={product} />
                  ))}
                </div>
              )}

              <nav className="pagination" aria-label="Sayfalama">
                <button type="button" disabled={page <= 1} onClick={() => goToPage(page - 1)}>
                  Önceki
                </button>
                <span>
                  Sayfa {data.page} / {data.totalPages} · toplam {data.totalCount} ürün
                </span>
                <button
                  type="button"
                  disabled={page >= data.totalPages}
                  onClick={() => goToPage(page + 1)}
                >
                  Sonraki
                </button>
              </nav>
            </>
          )}
        </section>
      </div>
    </>
  )
}
