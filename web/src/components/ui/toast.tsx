import { useEffect } from 'react'
import { Toaster as Sonner, type ToasterProps } from 'sonner'

export function Toaster(props: ToasterProps) {
  // Sonner doesn't set a live region — announce toast arrivals to screen readers.
  useEffect(() => {
    const id = window.setInterval(() => {
      document
        .querySelectorAll<HTMLElement>('[data-sonner-toaster]')
        .forEach((el) => el.setAttribute('aria-live', 'polite'))
    }, 500)
    return () => window.clearInterval(id)
  }, [])
  return (
    <Sonner
      theme="light"
      position="top-right"
      toastOptions={{
        style: {
          fontFamily: "'Plus Jakarta Sans', 'Segoe UI', system-ui, sans-serif",
          borderRadius: 'var(--vp-radius-control)',
          border: '1px solid var(--vp-line)',
          boxShadow: 'var(--vp-shadow-pop)',
          fontSize: '0.875rem',
        },
        classNames: {
          success:
            'vp-toast-success',
          error: 'vp-toast-error',
          warning: 'vp-toast-warning',
          info: 'vp-toast-info',
        },
      }}
      {...props}
    />
  )
}
