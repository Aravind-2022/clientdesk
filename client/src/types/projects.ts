export type ProjectStatus = 'Planning' | 'Active' | 'On hold' | 'Completed'

export type Project = {
  id: number
  name: string
  client: string
  status: ProjectStatus
  budget: number
  dueDate: string // ISO date, yyyy-mm-dd
}