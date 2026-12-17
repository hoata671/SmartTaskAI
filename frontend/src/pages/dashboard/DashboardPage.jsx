import { useCallback, useEffect, useMemo, useState } from 'react'
import { FiAlertTriangle, FiCheckCircle, FiClock, FiList } from 'react-icons/fi'
import { AIRecommendationBanner } from '../../components/dashboard/AIRecommendationBanner'
import { NotificationsPanel } from '../../components/dashboard/NotificationsPanel'
import { SummaryCard } from '../../components/dashboard/SummaryCard'
import { TaskListPanel } from '../../components/dashboard/TaskListPanel'
import { PageHeader } from '../../components/common/PageHeader'
import { aiService } from '../../services/aiService'
import { taskService } from '../../services/taskService'
import { usePageTitle } from '../../hooks/usePageTitle'
import { useNotifications } from '../../context/NotificationContext'

const priorityRank = {
  urgent: 0,
  medium: 1,
  low: 2,
}

export function DashboardPage() {
  usePageTitle('Overview')
  const [tasks, setTasks] = useState([])
  const [progress, setProgress] = useState(null)
  const [aiInsights, setAiInsights] = useState([])
  const [isLoading, setIsLoading] = useState(true)
  const [isAiLoading, setIsAiLoading] = useState(false)
  const [error, setError] = useState('')
  const { markAsRead, notifications, refreshNotifications } = useNotifications()

  const loadAiSuggestions = useCallback(async () => {
    setIsAiLoading(true)

    try {
      const response = await aiService.getSuggestions()
      setAiInsights(response.data.data.recommendations ?? [])
    } catch {
      setAiInsights([])
    } finally {
      setIsAiLoading(false)
    }
  }, [])

  useEffect(() => {
    let ignore = false

    async function loadDashboard() {
      setIsLoading(true)
      setError('')

      try {
        const [taskResponse, progressResponse] = await Promise.all([
          taskService.getTasks(),
          taskService.getProgress(),
        ])

        if (!ignore) {
          setTasks(taskResponse.data.data ?? [])
          setProgress(progressResponse.data.data)
        }
      } catch {
        if (!ignore) {
          setError('Unable to load dashboard data. Check that the backend API is running.')
        }
      } finally {
        if (!ignore) {
          setIsLoading(false)
        }
      }
    }

    loadDashboard()
    loadAiSuggestions()
    refreshNotifications()

    return () => {
      ignore = true
    }
  }, [loadAiSuggestions, refreshNotifications])

  const openTasks = useMemo(
    () => tasks.filter((task) => task.status !== 'completed'),
    [tasks],
  )

  const priorityTasks = useMemo(
    () =>
      [...openTasks]
        .sort((a, b) => {
          const rankDelta = (priorityRank[a.priority] ?? 3) - (priorityRank[b.priority] ?? 3)

          if (rankDelta !== 0) {
            return rankDelta
          }

          return new Date(a.deadline) - new Date(b.deadline)
        })
        .slice(0, 5),
    [openTasks],
  )

  const upcomingTasks = useMemo(() => {
    const now = Date.now()

    return [...openTasks]
      .filter((task) => new Date(task.deadline).getTime() >= now)
      .sort((a, b) => new Date(a.deadline) - new Date(b.deadline))
      .slice(0, 5)
  }, [openTasks])

  const fallbackInsights = useMemo(() => {
    if (!progress) {
      return []
    }

    if (progress.overdueTasks > 0) {
      return [`${progress.overdueTasks} overdue task(s) need attention before new work.`]
    }

    if (progress.urgentTasks > 0) {
      return [`${progress.urgentTasks} urgent task(s) are open. Start with the closest deadline.`]
    }

    return ['Your task plan is stable. Keep upcoming deadlines visible and update progress daily.']
  }, [progress])

  const summaryCards = [
    {
      label: 'Total tasks',
      value: progress?.totalTasks ?? tasks.length,
      icon: FiList,
      tone: 'blue',
    },
    {
      label: 'Completed',
      value: progress?.completedTasks ?? 0,
      icon: FiCheckCircle,
      tone: 'green',
    },
    {
      label: 'Due today',
      value: progress?.dueTodayTasks ?? 0,
      icon: FiClock,
      tone: 'yellow',
    },
    {
      label: 'Overdue',
      value: progress?.overdueTasks ?? 0,
      icon: FiAlertTriangle,
      tone: 'red',
    },
  ]

  return (
    <div className="mx-auto max-w-7xl">
      <PageHeader
        title="Overview"
        description="Track priorities, deadlines, reminders, and AI guidance from one dashboard."
      />

      {error ? (
        <div className="mb-6 rounded-lg border border-red-200 bg-red-50 px-4 py-3 text-sm text-red-700">
          {error}
        </div>
      ) : null}

      <div className="space-y-6">
        <AIRecommendationBanner
          insights={aiInsights.length > 0 ? aiInsights : fallbackInsights}
          isLoading={isAiLoading}
          onRefresh={loadAiSuggestions}
        />

        <section className="grid gap-4 sm:grid-cols-2 xl:grid-cols-4">
          {summaryCards.map((card) => (
            <SummaryCard key={card.label} {...card} />
          ))}
        </section>

        {isLoading ? (
          <div className="rounded-lg border border-slate-200 bg-white p-6 text-sm text-slate-500 shadow-soft">
            Loading dashboard data...
          </div>
        ) : (
          <section className="grid gap-6 xl:grid-cols-[1fr_1fr_380px]">
            <TaskListPanel
              title="Priority tasks"
              type="priority"
              tasks={priorityTasks}
              emptyText="No open priority tasks."
            />
            <TaskListPanel
              title="Upcoming tasks"
              type="upcoming"
              tasks={upcomingTasks}
              emptyText="No upcoming deadlines."
            />
            <NotificationsPanel
              notifications={notifications.slice(0, 5)}
              onMarkAsRead={markAsRead}
            />
          </section>
        )}
      </div>
    </div>
  )
}
