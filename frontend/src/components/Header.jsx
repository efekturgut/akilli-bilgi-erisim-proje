import { Link, NavLink } from 'react-router-dom'

// Sitenin üst kısmı: proje adı (ana sayfaya link) ve ana gezinme bağlantıları.
export default function Header() {
  return (
    <header className="site-header">
      <div className="container site-header-inner">
        <Link to="/" className="site-title">
          Ürün Arama Motoru
        </Link>
        <nav aria-label="Ana gezinme">
          <NavLink to="/search" className="nav-link">
            Arama
          </NavLink>
          <NavLink to="/products" className="nav-link">
            Ürünler
          </NavLink>
          <NavLink to="/preprocessing" className="nav-link">
            Metin İşleme
          </NavLink>
          <NavLink to="/indexing" className="nav-link">
            İndeks
          </NavLink>
          <NavLink to="/ranking" className="nav-link">
            Sıralama
          </NavLink>
          <NavLink to="/precision" className="nav-link">
            Precision
          </NavLink>
          <NavLink to="/analysis" className="nav-link">
            Analiz
          </NavLink>
        </nav>
      </div>
    </header>
  )
}
