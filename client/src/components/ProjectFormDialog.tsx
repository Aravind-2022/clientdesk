import { useEffect, useRef, useState, type FormEvent, type ReactNode } from 'react'
import { validateProject, type ProjectErrors, type ProjectForm } from '../lib/validateProject'
import type { ProjectStatus } from '../types/projects'

const STATUSES: ProjectStatus[] = ['Planning', 'Active', 'On hold', 'Completed']
const clients = ['Acme Corp', 'Globex', 'Initech', 'Umbrella', 'Stark Labs', 'Wayne Tech']
const empty: ProjectForm = { name: '', client: '', budget: '', dueDate: '', status: 'Planning' }

const inputCls = (error?: string) =>
  `w-full rounded-lg border px-3 py-2 text-sm outline-none focus:border-indigo-400 ${
    error ? 'border-red-400' : 'border-slate-200'
  }`

function Field({ id, label, error, children }: { id: string; label: string; error?: string; children: ReactNode }) {
  return (
    <div>
      <label htmlFor={id} className="mb-1 block text-sm font-medium">
        {label}
      </label>
      {children}
      {error && (
        <p id={`${id}-error`} role="alert" className="mt-1 text-xs text-red-600">
          {error}
        </p>
      )}
    </div>
  )
}

type Props = { onSubmit: (values: ProjectForm) => void; onCancel: () => void }

export default function ProjectFormDialog({ onSubmit, onCancel }: Props) {
  const ref = useRef<HTMLDialogElement>(null)
  const [form, setForm] = useState<ProjectForm>(empty)
  const [errors, setErrors] = useState<ProjectErrors>({})
  const [submitted, setSubmitted] = useState(false)

  useEffect(() => {
    const el = ref.current
    if (el && !el.open) el.showModal()
  }, [])

  function update<K extends keyof ProjectForm>(key: K, value: ProjectForm[K]) {
    const next = { ...form, [key]: value }
    setForm(next)
    if (submitted) setErrors(validateProject(next))
  }

  function handleSubmit(e: FormEvent) {
    e.preventDefault()
    setSubmitted(true)
    const found = validateProject(form)
    setErrors(found)
    if (Object.keys(found).length === 0) onSubmit(form)
  }

  const a11y = (id: keyof ProjectForm) => ({
    'aria-invalid': !!errors[id],
    'aria-describedby': errors[id] ? `${id}-error` : undefined,
  })

  return (
    <dialog
      ref={ref}
      onClose={onCancel}
      className="m-auto w-full max-w-md rounded-xl p-0 shadow-xl backdrop:bg-black/40"
    >
      <form noValidate onSubmit={handleSubmit} className="space-y-4 p-6">
        <h2 className="text-lg font-semibold">New project</h2>

        <Field id="name" label="Project name" error={errors.name}>
          <input id="name" maxLength={80} value={form.name} onChange={(e) => update('name', e.target.value)}
            className={inputCls(errors.name)} {...a11y('name')} />
        </Field>

        <Field id="client" label="Client" error={errors.client}>
          <select id="client" value={form.client} onChange={(e) => update('client', e.target.value)}
            className={inputCls(errors.client)} {...a11y('client')}>
            <option value="">Select a client</option>
            {clients.map((c) => (
              <option key={c} value={c}>{c}</option>
            ))}
          </select>
        </Field>

        <div className="grid gap-4 sm:grid-cols-2">
          <Field id="budget" label="Budget (₹)" error={errors.budget}>
            <input id="budget" type="number" min={1} inputMode="numeric" value={form.budget}
              onChange={(e) => update('budget', e.target.value)} className={inputCls(errors.budget)} {...a11y('budget')} />
          </Field>
          <Field id="dueDate" label="Due date" error={errors.dueDate}>
            <input id="dueDate" type="date" value={form.dueDate}
              onChange={(e) => update('dueDate', e.target.value)} className={inputCls(errors.dueDate)} {...a11y('dueDate')} />
          </Field>
        </div>

        <Field id="status" label="Status">
          <select id="status" value={form.status} onChange={(e) => update('status', e.target.value as ProjectStatus)}
            className={inputCls()}>
            {STATUSES.map((s) => (
              <option key={s} value={s}>{s}</option>
            ))}
          </select>
        </Field>

        <div className="flex justify-end gap-2 pt-2">
          <button type="button" onClick={onCancel}
            className="rounded-lg border border-slate-200 px-4 py-2 text-sm hover:bg-slate-50">
            Cancel
          </button>
          <button type="submit" className="rounded-lg bg-indigo-600 px-4 py-2 text-sm font-medium text-white hover:bg-indigo-700">
            Create project
          </button>
        </div>
      </form>
    </dialog>
  )
}