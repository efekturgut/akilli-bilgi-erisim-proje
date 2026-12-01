import { Link } from 'react-router-dom'
import { formatPrice, formatRating } from './formatters.js'

// Ürün listesinde tek bir ürünü özetleyen kart.
export default function ProductCard({ product }) {
  const reviewCount = product.reviews?.length ?? 0

  return (
    <article className="product-card">
      <h2 className="product-card-title">
        <Link to={`/products/${product.id}`}>{product.title}</Link>
      </h2>
      <p className="product-card-meta">
        {product.brand} · {product.category}
      </p>
      <p className="product-card-price">{formatPrice(product.price)}</p>
      <p className="product-card-rating">
        {formatRating(product.rating)} <span>({reviewCount} yorum)</span>
      </p>
    </article>
  )
}
