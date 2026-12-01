import { useEffect, useState } from 'react'
import { Link, useParams } from 'react-router-dom'
import { getProduct } from '../features/products/productsApi.js'
import { formatPrice, formatRating } from '../features/products/formatters.js'

// Ürün detay sayfası: URL'deki id ile ürünü getirir; tüm bölgeleri (başlık, marka,
// açıklama, yorumlar) ve parametrik alanları (kategori, fiyat, puan) gösterir.
export default function ProductDetailPage() {
  const { id } = useParams()

  const [product, setProduct] = useState(null)
  const [error, setError] = useState(null)
  const [notFound, setNotFound] = useState(false)
  const [loading, setLoading] = useState(true)
  // "Tekrar dene" bu sayacı artırarak isteği yeniden tetikler.
  const [reloadKey, setReloadKey] = useState(0)

  useEffect(() => {
    // id değişirse veya sayfadan çıkılırsa önceki istek iptal edilir.
    const controller = new AbortController()
    setLoading(true)
    setError(null)
    setNotFound(false)

    getProduct(id, { signal: controller.signal })
      .then((result) => {
        setProduct(result)
        setLoading(false)
      })
      .catch((err) => {
        if (err.name === 'AbortError') return
        if (err.status === 404) setNotFound(true)
        else setError(err.message || 'Ürün yüklenemedi.')
        setLoading(false)
      })

    return () => controller.abort()
  }, [id, reloadKey])

  const reviews = product?.reviews ?? []

  return (
    <>
      <Link className="back-link" to="/products">
        ← Ürünlere dön
      </Link>

      {loading && <p>Yükleniyor…</p>}

      {!loading && notFound && (
        <>
          <h1>Ürün bulunamadı</h1>
          <p>Bu id ile kayıtlı bir ürün yok.</p>
        </>
      )}

      {!loading && error && (
        <div className="error-box" role="alert">
          <p>{error}</p>
          <button type="button" onClick={() => setReloadKey((k) => k + 1)}>
            Tekrar dene
          </button>
        </div>
      )}

      {!loading && !notFound && !error && product && (
        <article className="product-detail">
          <h1>{product.title}</h1>
          <p className="product-detail-meta">
            {product.brand} · {product.category}
          </p>
          <p className="product-detail-price">{formatPrice(product.price)}</p>
          <p>{formatRating(product.rating)}</p>

          <h2>Açıklama</h2>
          <p className="product-detail-description">{product.description}</p>

          <h2>Yorumlar ({reviews.length})</h2>
          {reviews.length === 0 ? (
            <p>Henüz yorum yok.</p>
          ) : (
            <ul className="review-list">
              {reviews.map((review, index) => (
                <li key={index}>{review}</li>
              ))}
            </ul>
          )}
        </article>
      )}
    </>
  )
}
