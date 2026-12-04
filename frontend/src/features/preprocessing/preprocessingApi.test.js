import { afterEach, describe, expect, it, vi } from 'vitest'
import { analyzeText } from './preprocessingApi.js'

afterEach(() => vi.unstubAllGlobals())

describe('analyzeText', () => {
  it('POSTs the text as JSON to the analyze URL', async () => {
    const result = {
      original: 'iPhone 15',
      normalized: 'iphone 15',
      tokens: ['iphone', '15'],
      removedStopWords: [],
      tokenCount: 2,
    }
    const fetch = vi.fn().mockResolvedValue(Response.json(result))
    vi.stubGlobal('fetch', fetch)

    await expect(analyzeText('iPhone 15')).resolves.toEqual(result)
    expect(fetch).toHaveBeenCalledTimes(1)

    const [url, options] = fetch.mock.calls[0]
    expect(url).toBe('/api/preprocessing/analyze')
    expect(options.method).toBe('POST')
    expect(options.headers['Content-Type']).toBe('application/json')
    expect(JSON.parse(options.body)).toEqual({ text: 'iPhone 15' })
  })
})
