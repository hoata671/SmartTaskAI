import { FiActivity, FiCheckCircle, FiClock, FiTarget } from 'react-icons/fi'

export function AIInsightPanel({ progress }) {
  const items = [
    {
      label: 'Completion rate',
      value: `${progress?.completionRate ?? 0}%`,
      icon: FiCheckCircle,
    },
    {
      label: 'Productivity score',
      value: progress?.productivityScore ?? 0,
      icon: FiActivity,
    },
    {
      label: 'Due today',
      value: progress?.dueTodayTasks ?? 0,
      icon: FiClock,
    },
    {
      label: 'Open urgent',
      value: progress?.urgentTasks ?? 0,
      icon: FiTarget,
    },
  ]

  return (
    <section className="rounded-lg border border-slate-200 bg-white p-4 shadow-soft">
      <h2 className="mb-4 text-sm font-semibold text-slate-950">AI insight panel</h2>
      <div className="grid gap-3 sm:grid-cols-2">
        {items.map((item) => {
          const Icon = item.icon

          return (
            <div key={item.label} className="rounded-md bg-slate-50 p-3">
              <div className="mb-2 flex items-center gap-2 text-slate-500">
                <Icon className="h-4 w-4" />
                <p className="text-xs font-medium">{item.label}</p>
              </div>
              <p className="text-xl font-semibold text-slate-950">{item.value}</p>
            </div>
          )
        })}
      </div>
    </section>
  )
}
