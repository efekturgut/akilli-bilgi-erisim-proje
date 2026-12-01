import { Link } from 'react-router-dom'

// Tanımlı olmayan yollar için basit bilgi sayfası.
export default function NotFoundPage() {
  return (
    <>
      <h1>Sayfa bulunamadı</h1>
      <p>
        <Link to="/">Ana sayfaya dön</Link>
      </p>
    </>
  )
}
