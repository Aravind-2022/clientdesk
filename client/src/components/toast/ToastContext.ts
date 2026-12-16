import { createContext } from 'react'

export type ToastKind = 'success' | 'error' | 'info'

export type ToastContextType = {
  notify: (message: string, kind?: ToastKind) => void
}

export const ToastContext = createContext<ToastContextType | undefined>(
  undefined
)