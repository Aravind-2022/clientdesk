import type { ProjectStatus } from "../types/projects"

export type ProjectForm = {
  name: string
  client: string
  budget: string
  dueDate: string
  status: ProjectStatus
}
export type ProjectErrors = Partial<Record<keyof ProjectForm, string>>

function localIsoDate(d: Date) {
  const m = String(d.getMonth() + 1).padStart(2, '0')
  const day = String(d.getDate()).padStart(2, '0')
  return `${d.getFullYear()}-${m}-${day}`
}

export function validateProject(v: ProjectForm, today = new Date()): ProjectErrors {
  const e: ProjectErrors = {}
  const name = v.name.trim()
  if (name.length < 3 || name.length > 80) e.name = 'Name must be 3–80 characters.'
  if (!v.client) e.client = 'Select a client.'
  const budget = Number(v.budget)
  if (v.budget.trim() === '' || !Number.isFinite(budget) || budget <= 0 || budget > 100_000_000) {
    e.budget = 'Enter a budget between 1 and 10,00,00,000.'
  }
  if (!v.dueDate) e.dueDate = 'Pick a due date.'
  else if (v.dueDate < localIsoDate(today)) e.dueDate = 'Due date cannot be in the past.'
  return e
}