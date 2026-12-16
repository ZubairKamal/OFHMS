import { TriangleAlert } from 'lucide-react'
import type { ReactNode } from 'react'
import { cn } from '../../lib/utils'
import { Label } from './label'

interface FieldProps {
  label: string
  htmlFor?: string
  required?: boolean
  error?: string
  children: ReactNode
  className?: string
}

/** Form field wrapper: 13px/600 label, magenta required star, red error line. */
export function Field({
  label,
  htmlFor,
  required,
  error,
  children,
  className,
}: FieldProps) {
  return (
    <div className={cn('space-y-1.5', className)}>
      <Label htmlFor={htmlFor} className="text-[13px] font-semibold text-vp-ink">
        {label}
        {required && <span className="ml-0.5 text-brand-magenta">*</span>}
      </Label>
      {children}
      {error && (
        <p role="alert" className="flex items-center gap-1 text-xs font-medium text-vp-danger">
          <TriangleAlert className="h-3.5 w-3.5 shrink-0" />
          {error}
        </p>
      )}
    </div>
  )
}
