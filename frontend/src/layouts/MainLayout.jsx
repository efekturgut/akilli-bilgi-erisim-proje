import { Outlet } from 'react-router-dom'
import Header from '../components/Header.jsx'
import Footer from '../components/Footer.jsx'

// Tüm sayfalar için ortak iskelet: Header, sayfa içeriği (Outlet) ve Footer.
export default function MainLayout() {
  return (
    <div className="layout">
      <Header />
      <main className="container layout-main">
        <Outlet />
      </main>
      <Footer />
    </div>
  )
}
