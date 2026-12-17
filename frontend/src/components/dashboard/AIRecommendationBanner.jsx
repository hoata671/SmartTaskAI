import { FiCpu, FiRefreshCw } from 'react-icons/fi'

export function AIRecommendationBanner({ insights = [], isLoading, onRefresh }) {
  const primaryInsight =
    insights[0] ??
    'Review urgent and upcoming tasks first, then reserve focus time for work due today.'

  return (
    <section className="overflow-hidden rounded-lg border border-primary-100 bg-gradient-to-r from-green-500 to-lime-500 p-5 text-white shadow-soft">
      <div className="flex flex-col gap-4 sm:flex-row sm:items-center sm:justify-between">
        <div className="flex gap-4">
          <div className="flex h-11 w-11 shrink-0 items-center justify-center rounded-md bg-white/15">
            <FiCpu className="h-5 w-5" />
          </div>
          <div>
            <p className="text-sm font-medium text-white/80">AI recommendation</p>
            <p className="mt-1 max-w-3xl text-base font-medium leading-6">{primaryInsight}</p>
          </div>
        </div>

        <button
          type="button"
          onClick={onRefresh}
          className="inline-flex items-center justify-center gap-2 rounded-md bg-white/15 px-3 py-2 text-sm font-medium text-white transition hover:bg-white/25 disabled:cursor-not-allowed disabled:opacity-70"
          disabled={isLoading}
        >
          <FiRefreshCw className={['h-4 w-4', isLoading ? 'animate-spin' : ''].join(' ')} />
          Refresh
        </button>
      </div>
    </section>
  )
}
