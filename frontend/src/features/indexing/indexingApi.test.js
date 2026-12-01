import { afterEach, describe, expect, it, vi } from 'vitest'
import { getPostings } from './indexingApi.js'

afterEach(() => vi.unstubAllGlobals())

describe('getPostings', () => {
  it('requests the encoded term with the default posting limit', async () => {
    const result = {
      zone: 1,
      inputTerm: 'Kılıf',
      processedTerm: 'kilif',
      documentFrequency: 0,
      postings: [],
    }
    const fetch = vi.fn().mockResolvedValue(Response.json(result))
    vi.stubGlobal('fetch', fetch)

    await expect(getPostings('brand', 'Kılıf')).resolves.toEqual(result)
    expect(fetch).toHaveBeenCalledExactlyOnceWith('/api/index/brand/postings/K%C4%B1l%C4%B1f?take=100', {
      headers: { Accept: 'application/json' },
      signal: undefined,
    })
  })

  it('preserves the backend validation detail', async () => {
    const response = Response.json({ detail: 'tek bir terim girin' }, { status: 400 })
    vi.stubGlobal('fetch', vi.fn().mockResolvedValue(response))

    await expect(getPostings('title', 'iPhone 15')).rejects.toMatchObject({
      status: 400,
      detail: 'tek bir terim girin',
    })
  })
})
