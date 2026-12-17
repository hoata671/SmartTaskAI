import { FiEdit2, FiTrash2 } from 'react-icons/fi'
import { formatDateTime } from '../../utils/date'
import { TaskPriorityBadge } from './TaskPriorityBadge'
import { TaskStatusBadge } from './TaskStatusBadge'

const nextStatuses = ['pending', 'in-progress', 'completed']

export function TaskCard({ isBusy, onDelete, onEdit, onStatusChange, task }) {
  return (
    <article className="rounded-lg border border-slate-200 bg-white p-4 shadow-soft">
      <div className="flex flex-col gap-3 sm:flex-row sm:items-start sm:justify-between">
        <div className="min-w-0">
          <div className="flex flex-wrap items-center gap-2">
            <h3 className="text-base font-semibold text-slate-950">{task.title}</h3>
            <TaskPriorityBadge priority={task.priority} />
            <TaskStatusBadge status={task.status} />
          </div>
          {task.description ? (
            <p className="mt-2 text-sm leading-6 text-slate-600">{task.description}</p>
          ) : null}
          <p className="mt-3 text-xs font-medium text-slate-500">Deadline: {formatDateTime(task.deadline)}</p>
        </div>

        <div className="flex shrink-0 items-center gap-2">
          <select
            className="h-9 rounded-md border border-slate-300 bg-white px-2 text-xs font-medium text-slate-700 outline-none focus:border-primary-500"
            value={task.status}
            onChange={(event) => onStatusChange(task, event.target.value)}
            disabled={isBusy}
            aria-label="Update task status"
          >
            {nextStatuses.map((status) => (
              <option key={status} value={status}>
                {status.replace('-', ' ')}
              </option>
            ))}
          </select>
          <button
            type="button"
            onClick={() => onEdit(task)}
            className="inline-flex h-9 w-9 items-center justify-center rounded-md border border-slate-200 text-slate-600 transition hover:bg-slate-50 hover:text-slate-950"
            aria-label="Edit task"
          >
            <FiEdit2 className="h-4 w-4" />
          </button>
          <button
            type="button"
            onClick={() => onDelete(task)}
            className="inline-flex h-9 w-9 items-center justify-center rounded-md border border-red-100 text-red-600 transition hover:bg-red-50"
            aria-label="Delete task"
          >
            <FiTrash2 className="h-4 w-4" />
          </button>
        </div>
      </div>
    </article>
  )
}
