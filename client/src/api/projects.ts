import type { Client, PagedResult, Project, ProjectRequest, ProjectStatus, SortDir, SortKey } from '../types/projects'
import { http } from './http'

export type ProjectListParams = {
  search: string
  status: ProjectStatus | 'All'
  sortBy: SortKey
  sortDir: SortDir
  page: number
  pageSize: number
}

export async function listProjects(p: ProjectListParams, signal?: AbortSignal) {
  const { data } = await http.get<PagedResult<Project>>('/v1/projects', {
    params: {
      search: p.search || undefined,
      status: p.status === 'All' ? undefined : p.status,
      sortBy: p.sortBy,
      sortDir: p.sortDir,
      page: p.page,
      pageSize: p.pageSize,
    },
    signal,
  })
  return data
}

export async function createProject(body: ProjectRequest) {
  const { data } = await http.post<Project>('/v1/projects', body)
  return data
}

export async function listClients(signal?: AbortSignal) {
  const { data } = await http.get<Client[]>('/v1/clients', { signal })
  return data
}