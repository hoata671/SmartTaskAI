const styles = {
  completed: 'bg-emerald-50 text-emerald-700 ring-emerald-100',
  'in-progress': 'bg-primary-50 text-primary-700 ring-primary-100',
  pending: 'bg-slate-100 text-slate-700 ring-slate-200',
}

export function TaskStatusBadge({ status }) {
  return (
    <span
      className={[
        'inline-flex items-center rounded-md px-2 py-1 text-xs font-medium capitalize ring-1',
        styles[status] ?? 'bg-slate-100 text-slate-600 ring-slate-200',
      ].join(' ')}
    >
      {status?.replace('-', ' ')}
    </span>
  )
}
