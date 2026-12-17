import { FiCalendar, FiFlag } from 'react-icons/fi'
import { formatDateTime } from '../../utils/date'
import { PriorityBadge } from '../tasks/PriorityBadge'
import { StatusBadge } from '../tasks/StatusBadge'

export function TaskListPanel({ emptyText, tasks = [], title, type = 'priority' }) {
  const Icon = type === 'upcoming' ? FiCalendar : FiFlag

  return (
    <section className="rounded-lg border border-slate-200 bg-white shadow-soft">
      <div className="flex items-center gap-2 border-b border-slate-100 px-4 py-3">
        <Icon className="h-4 w-4 text-primary-600" />
        <h2 className="text-sm font-semibold text-slate-950">{title}</h2>
      </div>

      <div className="divide-y divide-slate-100">
        {tasks.length === 0 ? (
          <p className="p-4 text-sm text-slate-500">{emptyText}</p>
        ) : (
          tasks.map((task) => (
            <article key={task.id} className="p-4">
              <div className="flex items-start justify-between gap-3">
                <div className="min-w-0">
                  <p className="truncate text-sm font-medium text-slate-950">{task.title}</p>
                  <p className="mt-1 text-xs text-slate-500">{formatDateTime(task.deadline)}</p>
                </div>
                <PriorityBadge priority={task.priority} />
              </div>
              <div className="mt-3">
                <StatusBadge status={task.status} />
              </div>
            </article>
          ))
        )}
      </div>
    </section>
  )
}
