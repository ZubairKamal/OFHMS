import { ClipboardPen } from 'lucide-react'
import type { ReactNode } from 'react'
import { Button } from './ui/button'
import {
  Dialog,
  DialogContent,
  DialogDescription,
  DialogFooter,
  DialogHeader,
  DialogTitle,
} from './ui/dialog'

export interface FormDialogProps {
  open: boolean
  onOpenChange: (open: boolean) => void
  title: string
  description?: string
  children: ReactNode
  onSubmit?: () => void
  submitLabel?: string
  cancelLabel?: string
  submitting?: boolean
  /** Hide the footer buttons (fully custom body). */
  hideFooter?: boolean
  /** Wider dialog for grid-like forms. */
  wide?: boolean
}

export function FormDialog({
  open,
  onOpenChange,
  title,
  description,
  children,
  onSubmit,
  submitLabel = 'Save',
  cancelLabel = 'Cancel',
  submitting = false,
  hideFooter = false,
  wide = false,
}: FormDialogProps) {
  return (
    <Dialog open={open} onOpenChange={onOpenChange}>
      <DialogContent className={wide ? 'max-w-3xl' : undefined}>
        <DialogHeader className="flex-row items-center gap-3">
          <span className="flex h-10 w-10 shrink-0 items-center justify-center rounded-[var(--vp-radius-control)] bg-vp-grad text-white shadow-sm">
            <ClipboardPen className="h-5 w-5" />
          </span>
          <div>
            <DialogTitle className="text-lg">{title}</DialogTitle>
            {description && (
              <DialogDescription className="mt-0.5">{description}</DialogDescription>
            )}
          </div>
        </DialogHeader>
        <div className="max-h-[70vh] overflow-y-auto">{children}</div>
        {!hideFooter && (
          <DialogFooter className="border-t border-vp-line pt-4">
            <Button variant="ghost" onClick={() => onOpenChange(false)}>
              {cancelLabel}
            </Button>
            {onSubmit && (
              <Button onClick={onSubmit} disabled={submitting}>
                {submitting ? 'Saving…' : submitLabel}
              </Button>
            )}
          </DialogFooter>
        )}
      </DialogContent>
    </Dialog>
  )
}
