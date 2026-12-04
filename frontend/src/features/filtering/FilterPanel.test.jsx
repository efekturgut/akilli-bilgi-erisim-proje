import { Children, isValidElement } from 'react'
import { describe, expect, it, vi } from 'vitest'
import FilterPanel from './FilterPanel.jsx'
import { emptyFilters } from './filterQuery.js'

// Node ortamında ilk render'ın öğelerini incelemek için hook'ları taklit et.
vi.mock('react', async (importOriginal) => ({
  ...(await importOriginal()),
  useEffect: vi.fn(),
  useId: () => 'filter-panel',
  useRef: (current) => ({ current }),
  useState: (initial) => [typeof initial === 'function' ? initial() : initial, vi.fn()],
}))

const options = {
  categories: [{ value: 'Telefon', count: 2 }],
  brands: [],
  minPrice: 100,
  maxPrice: 5000,
}
const value = { ...emptyFilters, minPrice: 200 }

function findCheckbox(element) {
  if (!isValidElement(element)) return undefined
  if (element.type === 'input' && element.props.type === 'checkbox') return element

  for (const child of Children.toArray(element.props.children)) {
    const checkbox = findCheckbox(child)
    if (checkbox) return checkbox
  }
}

describe('FilterPanel', () => {
  it('applies a category selection immediately in instant mode', () => {
    const onApply = vi.fn()
    const panel = FilterPanel({ options, value, onApply, applyMode: 'instant' })

    findCheckbox(panel).props.onChange()

    expect(onApply).toHaveBeenCalledExactlyOnceWith({ ...value, categories: ['Telefon'] })
  })

  it('waits for form submission in the default mode', () => {
    const onApply = vi.fn()
    const panel = FilterPanel({ options, value, onApply })

    findCheckbox(panel).props.onChange()

    expect(onApply).not.toHaveBeenCalled()
  })
})
