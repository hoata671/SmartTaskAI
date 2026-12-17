import { FiAlertTriangle } from 'react-icons/fi'

export function AIWarningBanner({ overdueCount = 0, urgentCount = 0 }) {
  if (overdueCount === 0 && urgentCount === 0) {
    return (
      <section className="rounded-lg border border-emerald-100 bg-emerald-50 px-4 py-3 text-sm text-emerald-800">
        No overdue or urgent task risk detected right now.
      </section>
    )
  }

  return (
    <section className="rounded-lg border border-red-100 bg-red-50 px-4 py-3 text-sm text-red-800">
      <div className="flex gap-3">
        <FiAlertTriangle className="mt-0.5 h-4 w-4 shrink-0" />
        <p>
          {overdueCount > 0 ? `${overdueCount} overdue task(s). ` : null}
          {urgentCount > 0 ? `${urgentCount} urgent task(s) need prioritization.` : null}
        </p>
      </div>
    </section>
  )
}
