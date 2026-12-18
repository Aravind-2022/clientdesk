import { STATUS_LABELS, type ProjectStatus } from "../types/projects"

const styles: Record<ProjectStatus, string> = {
  Planning: 'bg-sky-50 text-sky-700',
  Active: 'bg-emerald-50 text-emerald-700',
  OnHold: 'bg-amber-50 text-amber-700',
  Completed: 'bg-slate-100 text-slate-600',
}

export default function StatusBadge({ status }: { status: ProjectStatus }) {
  return (
    <span className={`rounded-full px-2.5 py-0.5 text-xs font-medium ${styles[status]}`}>
      {STATUS_LABELS[status]}
    </span>
  )
}