import * as React from 'react'
import { cn } from '../../lib/utils'

/** Glass card surface (vp-card token styles). */
export const Card = React.forwardRef<
  HTMLDivElement,
  React.HTMLAttributes<HTMLDivElement> & { padded?: boolean }
>(({ className, padded = true, ...props }, ref) => (
  <div ref={ref} className={cn('vp-card', padded && 'p-5', className)} {...props} />
))
Card.displayName = 'Card'

export { Card as default }
