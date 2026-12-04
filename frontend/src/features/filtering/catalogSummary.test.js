import { describe, expect, it } from 'vitest'
import { summarizeCatalog } from './catalogSummary.js'

describe('summarizeCatalog', () => {
  it('kategori sayımlarını toplayarak ürün sayısını bulur', () => {
    const options = {
      categories: [{ value: 'Telefon', count: 318 }, { value: 'Kulaklık', count: 131 }],
      brands: [{ value: 'Samsung', count: 118 }, { value: 'Apple', count: 105 }, { value: 'Asus', count: 45 }],
    }

    expect(summarizeCatalog(options)).toEqual({ productCount: 449, categoryCount: 2, brandCount: 3 })
  })

  it('boş veya eksik seçeneklerde sıfır döner', () => {
    const empty = { productCount: 0, categoryCount: 0, brandCount: 0 }
    expect(summarizeCatalog({ categories: [], brands: [] })).toEqual(empty)
    expect(summarizeCatalog(null)).toEqual(empty)
  })
})
