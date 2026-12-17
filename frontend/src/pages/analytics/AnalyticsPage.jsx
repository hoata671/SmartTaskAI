import { useEffect, useMemo, useState } from 'react'
import {
  Bar,
  BarChart,
  Cell,
  Pie,
  PieChart,
  ResponsiveContainer,
  Tooltip,
  XAxis,
  YAxis,
} from 'recharts'
import { FiCpu, FiTarget, FiTrendingUp } from 'react-icons/fi'
import { PageHeader } from '../../components/common/PageHeader'
import { SummaryCard } from '../../components/dashboard/SummaryCard'
import { usePageTitle } from '../../hooks/usePageTitle'
import { aiService } from '../../services/aiService'
import { taskService } from '../../services/taskService'

const priorityColors = {
  low: '#3b82f6',
  medium: '#f59e0b',
  urgent: '#ef4444',
}

export function AnalyticsPage() {
  usePageTitle('Analytics')
  const [progress, setProgress] = useState(null)
  const [aiInsights, setAiInsights] = useState([])
  const [isLoading, setIsLoading] = useState(true)
  const [error, setError] = useState('')

  useEffect(() => {
    let ignore = false

    async function loadAnalytics() {
      setIsLoading(true)
      setError('')

      try {
        const [progressResponse, aiResponse] = await Promise.allSettled([
          taskService.getProgress(),
          aiService.getSuggestions(),
        ])

        if (ignore) {
          return
        }

        if (progressResponse.status === 'fulfilled') {
          setProgress(progressResponse.value.data.data)
        } else {
          setError('Unable to load analytics data.')
        }

        if (aiResponse.status === 'fulfilled') {
          setAiInsights(aiResponse.value.data.data.recommendations ?? [])
        }
      } finally {
        if (!ignore) {
          setIsLoading(false)
        }
      }
    }

    loadAnalytics()

    return () => {
      ignore = true
    }
  }, [])

  const weeklyData = useMemo(
    () =>
      (progress?.weeklyProductivity ?? []).map((item) => ({
        name: new Date(item.date).toLocaleDateString('en-US', { weekday: 'short' }),
        total: item.total,
        completed: item.completed,
        completionRate: item.completionRate,
      })),
    [progress],
  )

  const priorityData = useMemo(
    () =>
      (progress?.priorityDistribution ?? []).map((item) => ({
        ...item,
        name: item.priority,
        value: item.count,
      })),
    [progress],
  )

  const monthlyGoal = useMemo(() => {
    if (!progress?.totalTasks) {
      return 0
    }

    return Math.min(Math.round(progress.completionRate), 100)
  }, [progress])

  return (
    <div className="mx-auto max-w-7xl">
      <PageHeader
        title="Analytics"
        description="Measure completion rate, productivity trends, AI evaluation, and monthly goal progress."
      />

      {error ? (
        <div className="mb-5 rounded-lg border border-red-200 bg-red-50 px-4 py-3 text-sm text-red-700">
          {error}
        </div>
      ) : null}

      {isLoading ? (
        <div className="rounded-lg border border-slate-200 bg-white p-6 text-sm text-slate-500 shadow-soft">
          Loading analytics...
        </div>
      ) : (
        <div className="space-y-6">
          <section className="grid gap-4 sm:grid-cols-2 xl:grid-cols-4">
            <SummaryCard
              icon={FiTrendingUp}
              label="Completion rate"
              value={`${progress?.completionRate ?? 0}%`}
              tone="green"
            />
            <SummaryCard
              icon={FiCpu}
              label="Productivity score"
              value={`${progress?.productivityScore ?? 0}`}
              tone="blue"
            />
            <SummaryCard
              icon={FiTarget}
              label="Monthly goal"
              value={`${monthlyGoal}%`}
              tone="yellow"
            />
            <SummaryCard
              icon={FiTrendingUp}
              label="Open urgent"
              value={progress?.urgentTasks ?? 0}
              tone="red"
            />
          </section>

          <section className="grid gap-6 xl:grid-cols-[1.4fr_1fr]">
            <ChartPanel title="Weekly productivity">
              <ResponsiveContainer width="100%" height={280}>
                <BarChart data={weeklyData}>
                  <XAxis dataKey="name" tickLine={false} axisLine={false} />
                  <YAxis allowDecimals={false} tickLine={false} axisLine={false} />
                  <Tooltip />
                  <Bar dataKey="total" fill="#cbd5e1" radius={[4, 4, 0, 0]} />
                  <Bar dataKey="completed" fill="#4f46e5" radius={[4, 4, 0, 0]} />
                </BarChart>
              </ResponsiveContainer>
            </ChartPanel>

            <ChartPanel title="Priority distribution">
              <ResponsiveContainer width="100%" height={280}>
                <PieChart>
                  <Pie data={priorityData} dataKey="value" nameKey="name" innerRadius={62} outerRadius={96}>
                    {priorityData.map((entry) => (
                      <Cell key={entry.priority} fill={priorityColors[entry.priority] ?? '#94a3b8'} />
                    ))}
                  </Pie>
                  <Tooltip />
                </PieChart>
              </ResponsiveContainer>
              <div className="mt-2 grid grid-cols-3 gap-2">
                {priorityData.map((item) => (
                  <div key={item.priority} className="rounded-md bg-slate-50 p-2 text-center">
                    <p className="text-xs capitalize text-slate-500">{item.priority}</p>
                    <p className="text-sm font-semibold text-slate-950">{item.count}</p>
                  </div>
                ))}
              </div>
            </ChartPanel>
          </section>

          <section className="grid gap-6 xl:grid-cols-[1fr_1fr]">
            <section className="rounded-lg border border-slate-200 bg-white p-5 shadow-soft">
              <div className="mb-4 flex items-center gap-2">
                <FiCpu className="h-4 w-4 text-primary-600" />
                <h2 className="text-sm font-semibold text-slate-950">AI evaluation</h2>
              </div>
              <div className="space-y-3">
                {(aiInsights.length > 0 ? aiInsights : progress?.aiInsights ?? []).slice(0, 4).map((insight) => (
                  <p key={insight} className="rounded-md bg-primary-50 p-3 text-sm leading-6 text-primary-900">
                    {insight}
                  </p>
                ))}
              </div>
            </section>

            <section className="rounded-lg border border-slate-200 bg-white p-5 shadow-soft">
              <div className="mb-4 flex items-center gap-2">
                <FiTarget className="h-4 w-4 text-primary-600" />
                <h2 className="text-sm font-semibold text-slate-950">Monthly goals</h2>
              </div>
              <div className="space-y-4">
                <GoalBar label="Complete tracked tasks" value={monthlyGoal} />
                <GoalBar
                  label="Keep overdue tasks low"
                  value={progress?.totalTasks ? Math.max(0, 100 - progress.overdueTasks * 20) : 0}
                />
                <GoalBar
                  label="Reduce urgent backlog"
                  value={progress?.totalTasks ? Math.max(0, 100 - progress.urgentTasks * 15) : 0}
                />
              </div>
            </section>
          </section>
        </div>
      )}
    </div>
  )
}

function ChartPanel({ children, title }) {
  return (
    <section className="rounded-lg border border-slate-200 bg-white p-5 shadow-soft">
      <h2 className="mb-4 text-sm font-semibold text-slate-950">{title}</h2>
      {children}
    </section>
  )
}

function GoalBar({ label, value }) {
  const safeValue = Math.max(0, Math.min(100, value))

  return (
    <div>
      <div className="mb-2 flex items-center justify-between gap-3">
        <p className="text-sm font-medium text-slate-700">{label}</p>
        <p className="text-sm font-semibold text-slate-950">{safeValue}%</p>
      </div>
      <div className="h-2 overflow-hidden rounded-full bg-slate-100">
        <div className="h-full rounded-full bg-primary-600" style={{ width: `${safeValue}%` }} />
      </div>
    </div>
  )
}
