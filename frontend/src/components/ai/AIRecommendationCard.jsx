import { FiCpu } from 'react-icons/fi'

export function AIRecommendationCard({ recommendation }) {
  return (
    <article className="rounded-lg border border-primary-100 bg-white p-4 shadow-soft">
      <div className="flex gap-3">
        <div className="flex h-9 w-9 shrink-0 items-center justify-center rounded-md bg-primary-50 text-primary-700">
          <FiCpu className="h-4 w-4" />
        </div>
        <p className="text-sm leading-6 text-slate-700">{recommendation}</p>
      </div>
    </article>
  )
}
