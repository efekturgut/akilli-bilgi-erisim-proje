import { afterEach, expect, it, vi } from 'vitest'
import { getClickModelParameters, getLatestCtr, getExperimentSummary, runCtrExperiment } from './ctrApi.js'

afterEach(() => vi.unstubAllGlobals())

it.each([
  ['latest', getLatestCtr, '/api/experiments/ctr/latest'],
  ['summary', getExperimentSummary, '/api/experiments/summary'],
])('%s returns null for 404 and preserves other errors', async (_, call, url) => {
  const fetch = vi.fn().mockResolvedValue(new Response(null, { status: 404 }))
  vi.stubGlobal('fetch', fetch)
  await expect(call()).resolves.toBeNull()
  expect(fetch).toHaveBeenCalledWith(url, expect.any(Object))
  fetch.mockResolvedValue(new Response(null, { status: 500 }))
  await expect(call()).rejects.toMatchObject({ status: 500 })
})

it('posts the experiment to the correct URL with its abort signal', async () => {
  const result = { results: [], savedFile: 'ctr.json' }
  const fetch = vi.fn().mockResolvedValue(Response.json(result))
  vi.stubGlobal('fetch', fetch)
  const signal = new AbortController().signal
  await expect(runCtrExperiment({ signal })).resolves.toEqual(result)
  expect(fetch).toHaveBeenCalledExactlyOnceWith('/api/experiments/ctr/run', {
    method: 'POST', headers: { Accept: 'application/json', 'Content-Type': 'application/json' }, body: '{}', signal,
  })
})

it('gets parameters and preserves the actual summary response shape', async () => {
  const fetch = vi.fn().mockResolvedValue(Response.json({ depth: 10, positions: [] }))
  vi.stubGlobal('fetch', fetch)
  const signal = new AbortController().signal
  await expect(getClickModelParameters({ signal })).resolves.toEqual({ depth: 10, positions: [] })
  expect(fetch).toHaveBeenCalledWith('/api/experiments/ctr/parameters', {
    headers: { Accept: 'application/json' }, signal,
  })
  const summary = { precisionRunAt: null, ctrRunAt: null, results: [] }
  fetch.mockResolvedValue(Response.json(summary))
  await expect(getExperimentSummary()).resolves.toEqual(summary)
})
