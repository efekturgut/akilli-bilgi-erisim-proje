import { useEffect, useState } from 'react'
import { useSearchParams } from 'react-router-dom'
import { getProducts } from '../features/products/productsApi.js'
import ProductCard from '../features/products/ProductCard.jsx'

const PAGE_SIZE = 20

// URL'deki ?page= değerini okur; geçersizse 1 kabul edilir.
function readPage(searchParams) {
  const page = Number.parseInt(searchParams.get('page'), 10)
  return Number.isInteger(page) && page > 0 ? page : 1
}

// Ürün listesi sayfası: sayfa numarası URL'de tutulur, ürünler grid halinde gösterilir.
export default function ProductsPage() {
  const [searchParams, setSearchParams] = useSearchParams()
  const page = readPage(searchParams)

  const [data, setData] = useState(null)
  const [error, setError] = useState(null)
  const [loading, setLoading] = useState(true)
  // "Tekrar dene" bu sayacı artırarak aynı sayfa için isteği yeniden tetikler.
  const [reloadKey, setReloadKey] = useState(0)

  useEffect(() => {
    // Sayfa değişirse veya bileşen kaldırılırsa önceki istek iptal edilir.
    const controller = new AbortController()
    setLoading(true)
    setError(null)

    getProducts(page, PAGE_SIZE, { signal: controller.signal })
      .then((result) => {
        setData(result)
        setLoading(false)
      })
      .catch((err) => {
        if (err.name === 'AbortError') return
        setError(err.message || 'Ürünler yüklenemedi.')
        setLoading(false)
      })

    return () => controller.abort()
  }, [page, reloadKey])

  const goToPage = (nextPage) => setSearchParams({ page: String(nextPage) })

  return (
    <>
      <h1>Ürünler</h1>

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
    </>
  )
}
