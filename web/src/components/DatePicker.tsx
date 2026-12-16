import { format } from 'date-fns'
import { CalendarIcon } from 'lucide-react'
import { useState } from 'react'
import { DayPicker } from 'react-day-picker'
import 'react-day-picker/style.css'
import * as Popover from '@radix-ui/react-popover'
import { cn } from '../lib/utils'

export interface DatePickerProps {
  /** Date value; null = empty. */
  value: Date | null | undefined
  /** Emits ISO date string (yyyy-MM-dd) or null. */
  onChange: (iso: string | null) => void
  placeholder?: string
  disabled?: boolean
  className?: string
  /** Show a time input too (replaces RadDateTimePicker). */
  withTime?: boolean
  id?: string
}

function toDisplay(d: Date | null | undefined, withTime: boolean): string {
  if (!d) return ''
  return withTime ? format(d, 'dd-MMM-yyyy HH:mm') : format(d, 'dd-MMM-yyyy')
}

export function DatePicker({
  value,
  onChange,
  placeholder = 'dd-MMM-yyyy',
  disabled,
  className,
  withTime = false,
  id,
}: DatePickerProps) {
  const [open, setOpen] = useState(false)
  const date = value ?? null

  function emit(d: Date | null) {
    if (!d) {
      onChange(null)
      return
    }
    onChange(withTime ? d.toISOString() : format(d, 'yyyy-MM-dd'))
  }

  return (
    <Popover.Root open={open} onOpenChange={setOpen}>
      <Popover.Trigger asChild>
        <button
          id={id}
          type="button"
          disabled={disabled}
          className={cn(
            'flex h-12 w-full items-center gap-2 rounded-[var(--vp-radius-control)] border border-vp-line bg-white/90 px-3.5 text-sm text-vp-ink',
            'focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-vp-blue/50 focus-visible:border-vp-blue',
            'disabled:cursor-not-allowed disabled:opacity-50',
            !date && 'text-vp-placeholder',
            className,
          )}
        >
          <CalendarIcon className="h-4 w-4 text-vp-muted" />
          <span className="truncate">{toDisplay(date, withTime) || placeholder}</span>
        </button>
      </Popover.Trigger>
      <Popover.Portal>
        <Popover.Content
          align="start"
          className="vp-datepicker z-50 rounded-[var(--vp-radius-card)] border border-vp-line bg-white/95 p-3 shadow-[var(--vp-shadow-pop)] backdrop-blur-md"
        >
          <DayPicker
            mode="single"
            selected={date ?? undefined}
            onSelect={(d) => {
              emit(d ?? null)
              if (!withTime) setOpen(false)
            }}
          />
          {withTime && date && (
            <input
              type="time"
              className="mt-2 h-9 w-full rounded-[var(--vp-radius-control)] border border-vp-line bg-white px-2 text-sm text-vp-ink"
              value={format(date, 'HH:mm')}
              onChange={(e) => {
                const [h, m] = e.target.value.split(':').map(Number)
                const nd = new Date(date)
                nd.setHours(h || 0, m || 0, 0, 0)
                emit(nd)
              }}
            />
          )}
        </Popover.Content>
      </Popover.Portal>
    </Popover.Root>
  )
}
