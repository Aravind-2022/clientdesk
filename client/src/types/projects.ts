export type ProjectStatus = 'Planning' | 'Active' | 'OnHold' | 'Completed'

export const PROJECT_STATUSES: ProjectStatus[] = ['Planning', 'Active', 'OnHold', 'Completed']

export const STATUS_LABELS: Record<ProjectStatus, string> = {
  Planning: 'Planning',
  Active: 'Active',
  OnHold: 'On hold',
  Completed: 'Completed',
}

export type Project = {
  id: string
  name: string
  clientId: string
  clientName: string
  status: ProjectStatus
  budget: number
  dueDate: string // yyyy-mm-dd
}

export type Client = { id: string; name: string }

export type PagedResult<T> = { items: T[]; page: number; pageSize: number; totalCount: number }

export type SortKey = 'name' | 'client' | 'budget' | 'dueDate'
export type SortDir = 'asc' | 'desc'

export type ProjectRequest = {
  name: string
  clientId: string
  status: ProjectStatus
  budget: number
  dueDate: string
}