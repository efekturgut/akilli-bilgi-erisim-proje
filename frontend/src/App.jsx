import { BrowserRouter, Route, Routes } from 'react-router-dom'
import MainLayout from './layouts/MainLayout.jsx'
import HomePage from './pages/HomePage.jsx'
import SearchPage from './pages/SearchPage.jsx'
import ProductsPage from './pages/ProductsPage.jsx'
import ProductDetailPage from './pages/ProductDetailPage.jsx'
import PreprocessingPage from './pages/PreprocessingPage.jsx'
import IndexingPage from './pages/IndexingPage.jsx'
import RankingPage from './pages/RankingPage.jsx'
import PrecisionPage from './pages/PrecisionPage.jsx'
import AnalysisPage from './pages/AnalysisPage.jsx'
import NotFoundPage from './pages/NotFoundPage.jsx'

// Uygulama yönlendirmesi: tüm sayfalar MainLayout içinde gösterilir.
export default function App() {
  return (
    <BrowserRouter>
      <Routes>
        <Route element={<MainLayout />}>
          <Route path="/" element={<HomePage />} />
          <Route path="/search" element={<SearchPage />} />
          <Route path="/products" element={<ProductsPage />} />
          <Route path="/products/:id" element={<ProductDetailPage />} />
          <Route path="/preprocessing" element={<PreprocessingPage />} />
          <Route path="/indexing" element={<IndexingPage />} />
          <Route path="/ranking" element={<RankingPage />} />
          <Route path="/precision" element={<PrecisionPage />} />
          <Route path="/analysis" element={<AnalysisPage />} />
          <Route path="*"element={<NotFoundPage />} />
        </Route>
      </Routes>
    </BrowserRouter>
  )
}
