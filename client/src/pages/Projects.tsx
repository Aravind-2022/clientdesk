import { useMemo, useState } from 'react'
import Pagination from '../components/Pagination'
import StatusBadge from '../components/StatusBadge'
import { mockProjects } from '../data/mockProjects'
import { ArrowDown, ArrowUp, Plus, Search } from 'lucide-react'
import ProjectFormDialog from '../components/ProjectFormDialog'
import type { ProjectForm } from '../lib/validateProject'
import { useToast } from '../components/toast/useToast'
import type { Project, ProjectStatus } from '../types/projects'

type SortKey = 'name' | 'client' | 'budget' | 'dueDate'
type SortDir = 'asc' | 'desc'
type StatusFilter = 'All' | ProjectStatus

const PAGE_SIZE = 8
const STATUSES: StatusFilter[] = ['All', 'Planning', 'Active', 'On hold', 'Completed']
const columns: { key: SortKey; label: string }[] = [
  { key: 'name', label: 'Project' },
  { key: 'client', label: 'Client' },
  { key: 'budget', label: 'Budget' },
  { key: 'dueDate', label: 'Due date' },
]

const money = new Intl.NumberFormat('en-IN', {
  style: 'currency',
  currency: 'INR',
  maximumFractionDigits: 0,
})
const formatDate = (iso: string) =>
  new Date(iso).toLocaleDateString('en-IN', { day: '2-digit', month: 'short', year: 'numeric', timeZone: 'UTC' })

export default function Projects() {
  const [search, setSearch] = useState('')
  const [status, setStatus] = useState<StatusFilter>('All')
  const [sortKey, setSortKey] = useState<SortKey>('dueDate')
  const [sortDir, setSortDir] = useState<SortDir>('asc')
  const [page, setPage] = useState(1)
  const { notify } = useToast()
  const [projects, setProjects] = useState<Project[]>(mockProjects)
  const [creating, setCreating] = useState(false)

  const rows = useMemo(() => {
    const q = search.trim().toLowerCase()
    const filtered = projects.filter(
      (p) =>
        (status === 'All' || p.status === status) &&
        (q === '' || p.name.toLowerCase().includes(q) || p.client.toLowerCase().includes(q)),
    )
    const dir = sortDir === 'asc' ? 1 : -1
    return [...filtered].sort((a, b) => {
      const av = a[sortKey]
      const bv = b[sortKey]
      const cmp =
        typeof av === 'number' && typeof bv === 'number' ? av - bv : String(av).localeCompare(String(bv))
      return cmp * dir
    })
  }, [projects, search, status, sortKey, sortDir])

  const totalPages = Math.max(1, Math.ceil(rows.length / PAGE_SIZE))
  const safePage = Math.min(page, totalPages)
  const start = (safePage - 1) * PAGE_SIZE
  const pageRows = rows.slice(start, start + PAGE_SIZE)

  function handleCreate(form: ProjectForm) {
  const name = form.name.trim()
  setProjects((prev) => [
    {
      id: Math.max(0, ...prev.map((p) => p.id)) + 1,
      name,
      client: form.client,
      status: form.status,
      budget: Number(form.budget),
      dueDate: form.dueDate,
    },
    ...prev,
  ])
  setCreating(false)
  setPage(1)
  notify(`Project "${name}" created.`)
}

  function toggleSort(key: SortKey) {
    if (key === sortKey) {
      setSortDir(sortDir === 'asc' ? 'desc' : 'asc')
    } else {
      setSortKey(key)
      setSortDir('asc')
    }
    setPage(1)
  }

  return (
    <div>
      <div className="flex items-center justify-between">
  <h1 className="text-2xl font-semibold">Projects</h1>
  <button
    type="button"
    onClick={() => setCreating(true)}
    className="inline-flex items-center gap-1 rounded-lg bg-indigo-600 px-3 py-2 text-sm font-medium text-white hover:bg-indigo-700"
  >
    <Plus size={16} /> New project
  </button>
</div>

      <div className="mt-6 flex flex-col gap-3 sm:flex-row">
        <div className="relative flex-1">
          <Search size={16} className="absolute left-3 top-2.5 text-slate-400" />
          <input
            type="search"
            aria-label="Search projects"
            placeholder="Search by project or client"
            value={search}
            onChange={(e) => {
              setSearch(e.target.value)
              setPage(1)
            }}
            className="w-full rounded-lg border border-slate-200 bg-white py-2 pl-9 pr-3 text-sm outline-none focus:border-indigo-400"
          />
        </div>
        <select
          aria-label="Filter by status"
          value={status}
          onChange={(e) => {
            setStatus(e.target.value as StatusFilter)
            setPage(1)
          }}
          className="rounded-lg border border-slate-200 bg-white px-3 py-2 text-sm"
        >
          {STATUSES.map((s) => (
            <option key={s} value={s}>
              {s === 'All' ? 'All statuses' : s}
            </option>
          ))}
        </select>
      </div>

      <div className="mt-4 overflow-x-auto rounded-xl border border-slate-200 bg-white shadow-sm">
        <table className="w-full text-sm">
          <thead className="border-b border-slate-200 bg-slate-50 text-slate-500">
            <tr>
              {columns.map(({ key, label }) => (
                <th
                  key={key}
                  scope="col"
                  aria-sort={sortKey === key ? (sortDir === 'asc' ? 'ascending' : 'descending') : 'none'}
                  className="px-4 py-3 text-left font-medium"
                >
                  <button
                    type="button"
                    onClick={() => toggleSort(key)}
                    className="inline-flex items-center gap-1 hover:text-slate-900"
                  >
                    {label}
                    {sortKey === key && (sortDir === 'asc' ? <ArrowUp size={14} /> : <ArrowDown size={14} />)}
                  </button>
                </th>
              ))}
              <th scope="col" className="px-4 py-3 text-left font-medium">
                Status
              </th>
            </tr>
          </thead>
          <tbody className="divide-y divide-slate-100">
            {pageRows.map((p) => (
              <tr key={p.id} className="hover:bg-slate-50">
                <td className="px-4 py-3 font-medium">{p.name}</td>
                <td className="px-4 py-3">{p.client}</td>
                <td className="px-4 py-3">{money.format(p.budget)}</td>
                <td className="whitespace-nowrap px-4 py-3">{formatDate(p.dueDate)}</td>
                <td className="px-4 py-3">
                  <StatusBadge status={p.status} />
                </td>
              </tr>
            ))}
            {pageRows.length === 0 && (
              <tr>
                <td colSpan={5} className="px-4 py-10 text-center text-slate-500">
                  No projects match your filters.
                </td>
              </tr>
            )}
          </tbody>
        </table>
      </div>

      <div className="mt-4 flex flex-col items-start justify-between gap-3 sm:flex-row sm:items-center">
        <p className="text-sm text-slate-500">
          {rows.length === 0 ? '0 results' : `Showing ${start + 1}–${start + pageRows.length} of ${rows.length}`}
        </p>
        <Pagination page={safePage} totalPages={totalPages} onChange={setPage} />
        {creating && <ProjectFormDialog onCancel={() => setCreating(false)} onSubmit={handleCreate} />}
      </div>
    </div>
  )
}