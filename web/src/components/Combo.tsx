import { useQuery } from '@tanstack/react-query'
import { useMemo } from 'react'
import Select, { type SingleValue, type StylesConfig } from 'react-select'
import { api, type ApiResult } from '../lib/api'

export interface ComboOption {
  value: string | number
  label: string
}

interface LookupItem {
  [key: string]: unknown
}

// Column names differ per lookup SP; these match the legacy DataValueField/DataTextField pairs.
const LOOKUP_FIELDS: Record<string, { value: string; label: string }> = {
  status: { value: 'INYSCODE', label: 'VCYSDESC' },
  department: { value: 'INDPCODE', label: 'VCDPDESC' },
  customer: { value: 'INCUCODE', label: 'VCCUDESC' },
  item: { value: 'INITMCODE', label: 'VITMDESC' },
  costCenter: { value: 'INCNCCODE', label: 'VCCNDESC' },
  accountHeadParent: { value: 'INACCODE', label: 'VCACNAME' },
  service: { value: 'INAMCODE', label: 'VCAMDESC' },
  object: { value: 'INOBCODE', label: 'VCOBDESC' },
  operation: { value: 'VCOPCODE', label: 'VCOPDESC' },
  purchaseorder: { value: 'INPOCODE', label: 'VCPONMBR' },
  quotation: { value: 'INQTCODE', label: 'VCQTNMBR' },
  deliverychallan: { value: 'INDCCODE', label: 'VCDCNMBR' },
  vctype: { value: 'INVTCODE', label: 'VCVTDESC' },
  invoice: { value: 'INICCODE', label: 'VCICNMBR' },
  employee: { value: 'INEMCODE', label: 'VCEMNAME' },
  vendor: { value: 'INVNCODE', label: 'VCVNNAME' },
  accounttrans: { value: 'INACCODE', label: 'VCACNAME' },
  accountgjrnl: { value: 'INACCODE', label: 'VCACNAME' },
}

/** react-select theme matching .vp-input (12px radius, line border, blue focus). */
const selectStyles: StylesConfig<ComboOption> = {
  control: (base, state) => ({
    ...base,
    minHeight: '3rem',
    height: '3rem',
    borderRadius: 'var(--vp-radius-control)',
    borderColor: state.isFocused ? 'var(--vp-blue)' : 'var(--vp-line)',
    boxShadow: state.isFocused ? 'var(--vp-shadow-focus)' : 'none',
    backgroundColor: 'var(--vp-input-bg)',
    fontSize: '0.875rem',
    fontFamily: 'inherit',
    ':hover': { borderColor: 'var(--vp-blue)' },
  }),
  valueContainer: (base) => ({ ...base, padding: '0 0.875rem' }),
  input: (base) => ({ ...base, margin: 0, padding: 0 }),
  indicatorSeparator: () => ({ display: 'none' }),
  dropdownIndicator: (base) => ({ ...base, color: 'var(--vp-ink-muted)', padding: '0 0.75rem' }),
  clearIndicator: (base) => ({ ...base, color: 'var(--vp-ink-muted)', padding: '0 0.25rem' }),
  menu: (base) => ({
    ...base,
    borderRadius: 'var(--vp-radius-control)',
    border: '1px solid var(--vp-line)',
    boxShadow: 'var(--vp-shadow-pop)',
    overflow: 'hidden',
    zIndex: 60,
  }),
  option: (base, state) => ({
    ...base,
    fontSize: '0.875rem',
    backgroundColor: state.isSelected
      ? 'var(--vp-option-selected)'
      : state.isFocused
        ? 'var(--vp-grid-hover)'
        : 'transparent',
    color: 'var(--vp-ink)',
    cursor: 'pointer',
  }),
  placeholder: (base) => ({ ...base, color: 'var(--vp-placeholder)' }),
  singleValue: (base) => ({ ...base, color: 'var(--vp-ink)' }),
  loadingMessage: (base) => ({ ...base, color: 'var(--vp-muted)' }),
  noOptionsMessage: (base) => ({ ...base, color: 'var(--vp-muted)' }),
}

export interface ComboProps {
  /** DB lookup name (loads /api/lookups/{name}) OR provide `options` directly. */
  lookup?: string
  options?: ComboOption[]
  value: string | number | null | undefined
  onChange: (value: string | number | null) => void
  placeholder?: string
  isDisabled?: boolean
  isClearable?: boolean
  className?: string
  /** Override value/label field names for non-standard SPs. */
  valueField?: string
  labelField?: string
}

async function fetchLookup(name: string): Promise<LookupItem[]> {
  const res = await api.get<ApiResult<{ items: LookupItem[] }>>(
    `/lookups/${encodeURIComponent(name)}`,
  )
  return res.data.data?.items ?? []
}

export function Combo({
  lookup,
  options,
  value,
  onChange,
  placeholder = 'Select…',
  isDisabled,
  isClearable = true,
  className,
  valueField,
  labelField,
}: ComboProps) {
  const fields = lookup ? LOOKUP_FIELDS[lookup.toLowerCase()] : undefined
  const vf = valueField ?? fields?.value ?? 'value'
  const lf = labelField ?? fields?.label ?? 'label'

  const query = useQuery({
    queryKey: ['lookup', lookup],
    queryFn: () => fetchLookup(lookup!),
    enabled: !!lookup && !options,
    staleTime: 5 * 60 * 1000, // 5 min cache per spec
  })

  const selectOptions = useMemo<ComboOption[]>(() => {
    if (options) return options
    return (query.data ?? []).map((row) => ({
      value: row[vf] as string | number,
      label: String(row[lf] ?? ''),
    }))
  }, [options, query.data, vf, lf])

  const selected = selectOptions.find((o) => String(o.value) === String(value)) ?? null

  function handleChange(opt: SingleValue<ComboOption>) {
    onChange(opt ? opt.value : null)
  }

  return (
    <Select<ComboOption>
      className={className}
      options={selectOptions}
      value={selected}
      onChange={handleChange}
      placeholder={query.isLoading ? 'Loading…' : placeholder}
      isDisabled={isDisabled || query.isLoading}
      isClearable={isClearable}
      isSearchable
      loadingMessage={() => 'Loading…'}
      noOptionsMessage={() => 'No options'}
      styles={selectStyles}
      theme={(t) => ({
        ...t,
        colors: {
          ...t.colors,
          primary: 'var(--vp-blue)',
          primary50: 'var(--vp-grid-hover)',
          primary25: 'var(--vp-primary-25)',
          neutral0: 'var(--vp-card-solid)',
          neutral80: 'var(--vp-ink)',
          neutral20: 'var(--vp-line)',
          neutral30: 'var(--vp-line)',
          neutral40: 'var(--vp-muted)',
          neutral50: 'var(--vp-muted)',
          neutral60: 'var(--vp-placeholder)',
          neutral70: 'var(--vp-placeholder)',
          neutral90: 'var(--vp-ink)',
        },
      })}
    />
  )
}
