const styles = {
  urgent: 'bg-red-50 text-red-700 ring-red-100',
  medium: 'bg-amber-50 text-amber-700 ring-amber-100',
  low: 'bg-blue-50 text-blue-700 ring-blue-100',
}

export function TaskPriorityBadge({ priority }) {
  return (
    <span
      className={[
        'inline-flex shrink-0 items-center rounded-md px-2 py-1 text-xs font-medium capitalize ring-1',
        styles[priority] ?? 'bg-slate-100 text-slate-600 ring-slate-200',
      ].join(' ')}
    >
      {priority}
    </span>
  )
}
