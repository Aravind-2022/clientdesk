import type { Project, ProjectStatus } from "../types/projects"

const clients = ['Acme Corp', 'Globex', 'Initech', 'Umbrella', 'Stark Labs', 'Wayne Tech']
const names = [
  'Website redesign', 'Mobile app', 'CRM integration', 'Data migration',
  'Analytics dashboard', 'Security audit', 'API gateway', 'Billing portal',
]
const statuses: ProjectStatus[] = ['Planning', 'Active', 'On hold', 'Completed']

export const mockProjects: Project[] = Array.from({ length: 26 }, (_, i) => ({
  id: i + 1,
  name: `${names[i % names.length]} v${Math.floor(i / names.length) + 1}`,
  client: clients[i % clients.length],
  status: statuses[(i * 3) % statuses.length],
  budget: 50000 + ((i * 7) % 20) * 15000,
  dueDate: `2027-${String(1 + (i % 12)).padStart(2, '0')}-${String(5 + ((i * 3) % 20)).padStart(2, '0')}`,
}))