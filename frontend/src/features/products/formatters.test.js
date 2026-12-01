import { describe, expect, it } from 'vitest'
import { formatPrice, formatRating } from './formatters.js'

describe('formatPrice', () => {
  it('formats the price as Turkish lira with thousands and decimal separators', () => {
    // Intl çıktısında görünmez boşluk karakterleri olabileceği için normalleştirilir.
    const text = formatPrice(1299.9).replace(/\s/g, '')
    expect(text).toBe('₺1.299,90')
  })

  it('always shows two decimal places', () => {
    expect(formatPrice(5).replace(/\s/g, '')).toBe('₺5,00')
  })
})

describe('formatRating', () => {
  it('rounds the rating to one decimal place with a star', () => {
    expect(formatRating(4.25)).toBe('★ 4.3')
  })

  it('accepts numeric strings and integers', () => {
    expect(formatRating('4')).toBe('★ 4.0')
  })
})
