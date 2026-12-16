import * as React from 'react'
import { cn } from '../../lib/utils'

const Input = React.forwardRef<HTMLInputElement, React.InputHTMLAttributes<HTMLInputElement>>(
  ({ className, type, ...props }, ref) => {
    return (
      <input
        type={type}
        className={cn(
          'flex h-12 w-full rounded-[var(--vp-radius-control)] border border-line bg-white/90 px-3.5 py-2 text-sm text-ink placeholder:text-vp-muted transition-shadow focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-vp-blue/50 focus-visible:border-vp-blue disabled:cursor-not-allowed disabled:opacity-50',
          className,
        )}
        ref={ref}
        {...props}
      />
    )
  },
)
Input.displayName = 'Input'

export { Input }
