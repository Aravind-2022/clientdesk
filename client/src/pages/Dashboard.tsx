import StatCard from '../components/StatCard'

export default function Dashboard() {
  return (
    <div>
      <h1 className="text-2xl font-semibold">Dashboard</h1>
      <p className="mt-1 text-sm text-slate-500">Overview of your projects and billing.</p>
      <div className="mt-6 grid gap-4 sm:grid-cols-2 xl:grid-cols-4">
        <StatCard label="Active projects" value="12" hint="3 due this month" />
        <StatCard label="Pending quotes" value="5" hint="Awaiting client approval" />
        <StatCard label="Open invoices" value="₹4,82,000" hint="2 overdue" />
        <StatCard label="Clients" value="9" />
      </div>
    </div>
  )
}