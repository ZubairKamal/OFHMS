import { Loader2 } from 'lucide-react'
import { cn } from '../../lib/utils'

interface SpinnerProps {
  /** Pixel size of the spinner. */
  size?: number
  className?: string
  label?: string
}

/** Inline loading spinner (respects prefers-reduced-motion via global CSS). */
export function Spinner({ size = 20, className, label = 'Loading' }: SpinnerProps) {
  return (
    <span role="status" aria-label={label} className={cn('inline-flex', className)}>
      <Loader2
        className="animate-spin text-vp-blue"
        style={{ width: size, height: size }}
      />
    </span>
  )
}
