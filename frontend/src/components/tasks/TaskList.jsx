import { TaskCard } from './TaskCard'

export function TaskList({ isBusy, onDelete, onEdit, onStatusChange, tasks }) {
  if (tasks.length === 0) {
    return (
      <div className="rounded-lg border border-dashed border-slate-300 bg-white p-8 text-center">
        <p className="text-sm font-medium text-slate-700">No tasks found</p>
        <p className="mt-1 text-sm text-slate-500">Create your first task to start tracking progress.</p>
      </div>
    )
  }

  return (
    <div className="space-y-3">
      {tasks.map((task) => (
        <TaskCard
          key={task.id}
          task={task}
          isBusy={isBusy}
          onDelete={onDelete}
          onEdit={onEdit}
          onStatusChange={onStatusChange}
        />
      ))}
    </div>
  )
}
