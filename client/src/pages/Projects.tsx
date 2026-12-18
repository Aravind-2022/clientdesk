import { useEffect, useMemo, useState } from 'react'
import axios from 'axios'
import { ArrowDown, ArrowUp, Plus, Search } from 'lucide-react'

import { createProject, listClients, listProjects, type ProjectListParams } from '../api/projects'
import Pagination from '../components/Pagination'
import ProjectFormDialog from '../components/ProjectFormDialog'
import StatusBadge from '../components/StatusBadge'
import { useToast } from '../components/toast/useToast'
import { useDebouncedValue } from '../hooks/useDebouncedValue'
import type { ProjectForm } from '../lib/validateProject'
import { errorMessage } from '../api/error'
import { PROJECT_STATUSES, STATUS_LABELS, type Client, type PagedResult, type Project, type ProjectStatus, type SortDir, type SortKey } from '../types/projects'

type StatusFilter = 'All' | ProjectStatus
type LoadState = { key: string; data?: PagedResult<Project>; error?: string }

const PAGE_SIZE = 8
const columns: { key: SortKey; label: string }[] = [
  { key: 'name', label: 'Project' },
  { key: 'client', label: 'Client' },
  { key: 'budget', label: 'Budget' },
  { key: 'dueDate', label: 'Due date' },
]

const money = new Intl.NumberFormat('en-IN', { style: 'currency', currency: 'INR', maximumFractionDigits: 0 })
const formatDate = (iso: string) =>
  new Date(iso).toLocaleDateString('en-IN', { day: '2-digit', month: 'short', year: 'numeric', timeZone: 'UTC' })

export default function Projects() {
  const { notify } = useToast()
  const [search, setSearch] = useState('')
  const debouncedSearch = useDebouncedValue(search.trim())
  const [status, setStatus] = useState<StatusFilter>('All')
  const [sortKey, setSortKey] = useState<SortKey>('dueDate')
  const [sortDir, setSortDir] = useState<SortDir>('asc')
  const [page, setPage] = useState(1)
  const [refresh, setRefresh] = useState(0)
  const [clients, setClients] = useState<Client[]>([])
  const [creating, setCreating] = useState(false)
  const [submitting, setSubmitting] = useState(false)
  const [load, setLoad] = useState<LoadState | null>(null)

  const params = useMemo<ProjectListParams>(
    () => ({ search: debouncedSearch, status, sortBy: sortKey, sortDir, page, pageSize: PAGE_SIZE }),
    [debouncedSearch, status, sortKey, sortDir, page],
  )
  const requestKey = JSON.stringify([params, refresh])
  const loading = load?.key !== requestKey
  const data = load?.data
  const error = loading ? undefined : load?.error

  useEffect(() => {
    const controller = new AbortController()
    const key = JSON.stringify([params, refresh])
    listProjects(params, controller.signal)
      .then((result) => setLoad({ key, data: result }))
      .catch((err: unknown) => {
        if (axios.isCancel(err)) return
        setLoad((prev) => ({ key, data: prev?.data, error: errorMessage(err) }))
      })
    return () => controller.abort()
  }, [params, refresh])

  useEffect(() => {
    const controller = new AbortController()
    listClients(controller.signal)
      .then(setClients)
      .catch((err: unknown) => {
        if (!axios.isCancel(err)) notify(errorMessage(err), 'error')
      })
    return () => controller.abort()
  }, [notify])

  async function handleCreate(form: ProjectForm) {
    setSubmitting(true)
    try {
      const created = await createProject({
        name: form.name.trim(),
        clientId: form.client,
        status: form.status,
        budget: Number(form.budget),
        dueDate: form.dueDate,
      })
      setCreating(false)
      setPage(1)
      setRefresh((n) => n + 1)
      notify(`Project "${created.name}" created.`)
    } catch (err) {
      notify(errorMessage(err), 'error')
    } finally {
      setSubmitting(false)
    }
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

  const items = data?.items ?? []
  const total = data?.totalCount ?? 0
  const totalPages = Math.max(1, Math.ceil(total / PAGE_SIZE))
  const start = (page - 1) * PAGE_SIZE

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
            maxLength={100}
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
          <option value="All">All statuses</option>
          {PROJECT_STATUSES.map((s) => (
            <option key={s} value={s}>
              {STATUS_LABELS[s]}
            </option>
          ))}
        </select>
      </div>

      <div
        className={`mt-4 overflow-x-auto rounded-xl border border-slate-200 bg-white shadow-sm transition-opacity ${
          loading && data ? 'opacity-60' : ''
        }`}
        aria-busy={loading}
      >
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
            {items.map((p) => (
              <tr key={p.id} className="hover:bg-slate-50">
                <td className="px-4 py-3 font-medium">{p.name}</td>
                <td className="px-4 py-3">{p.clientName}</td>
                <td className="px-4 py-3">{money.format(p.budget)}</td>
                <td className="whitespace-nowrap px-4 py-3">{formatDate(p.dueDate)}</td>
                <td className="px-4 py-3">
                  <StatusBadge status={p.status} />
                </td>
              </tr>
            ))}
            {error && (
              <tr>
                <td colSpan={5} className="px-4 py-10 text-center text-red-600">
                  {error}{' '}
                  <button type="button" onClick={() => setRefresh((n) => n + 1)} className="underline">
                    Retry
                  </button>
                </td>
              </tr>
            )}
            {!error && loading && !data && (
              <tr>
                <td colSpan={5} className="px-4 py-10 text-center text-slate-500">
                  Loading…
                </td>
              </tr>
            )}
            {!error && !loading && items.length === 0 && (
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
          {data && (total === 0 ? '0 results' : `Showing ${start + 1}–${start + items.length} of ${total}`)}
        </p>
        <Pagination page={page} totalPages={totalPages} onChange={setPage} />
      </div>

      {creating && (
        <ProjectFormDialog
          clients={clients}
          submitting={submitting}
          onCancel={() => setCreating(false)}
          onSubmit={handleCreate}
        />
      )}
    </div>
  )
}