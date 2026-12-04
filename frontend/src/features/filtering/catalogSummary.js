// Filtre seçeneklerinden katalog özeti çıkarır (ana sayfadaki sayılar için).
// Her ürünün tek bir kategorisi olduğundan kategori sayımlarının toplamı ürün sayısına eşittir.
export function summarizeCatalog(options) {
  const categories = options?.categories ?? []
  const brands = options?.brands ?? []
  return {
    productCount: categories.reduce((total, category) => total + category.count, 0),
    categoryCount: categories.length,
    brandCount: brands.length,
  }
}
