import { useParams } from 'react-router-dom'

// Ürün detay sayfası (şimdilik yalnızca başlık ve URL'deki id).
export default function ProductDetailPage() {
  const { id } = useParams()

  return (
    <>
      <h1>Ürün Detayı</h1>
      <p>Ürün id: {id}</p>
    </>
  )
}
