import { useCallback, useEffect, useMemo, useState } from 'react'
import { FiRefreshCw } from 'react-icons/fi'
import { AIChatPanel } from '../../components/ai/AIChatPanel'
import { AIInsightPanel } from '../../components/ai/AIInsightPanel'
import { AIRecommendationCard } from '../../components/ai/AIRecommendationCard'
import { AIWarningBanner } from '../../components/ai/AIWarningBanner'
import { PageHeader } from '../../components/common/PageHeader'
import { useNotifications } from '../../context/NotificationContext'
import { usePageTitle } from '../../hooks/usePageTitle'
import { aiService } from '../../services/aiService'
import { taskService } from '../../services/taskService'

export function AIAssistantPage() {
  usePageTitle('AI Assistant')
  const [tasks, setTasks] = useState([])
  const [progress, setProgress] = useState(null)
  const [recommendations, setRecommendations] = useState([])
  const [reminders, setReminders] = useState([])
  const [isLoading, setIsLoading] = useState(true)
  const [isGenerating, setIsGenerating] = useState(false)
  const [error, setError] = useState('')
  const { refreshNotifications } = useNotifications()

  const loadAiWorkspace = useCallback(async () => {
    setIsLoading(true)
    setError('')

    try {
      const [taskResponse, progressResponse, aiResponse] = await Promise.allSettled([
        taskService.getTasks(),
        taskService.getProgress(),
        aiService.getSuggestions(),
      ])

      if (taskResponse.status === 'fulfilled') {
        setTasks(taskResponse.value.data.data ?? [])
      }

      if (progressResponse.status === 'fulfilled') {
        setProgress(progressResponse.value.data.data)
      }

      if (aiResponse.status === 'fulfilled') {
        const data = aiResponse.value.data.data
        setRecommendations(data.recommendations ?? [])
        setReminders(data.reminders ?? [])
      } else if (taskResponse.status !== 'fulfilled' || progressResponse.status !== 'fulfilled') {
        setError('Unable to load AI workspace data.')
      }
    } finally {
      setIsLoading(false)
    }
  }, [])

  useEffect(() => {
    loadAiWorkspace()
  }, [loadAiWorkspace])

  const localRecommendations = useMemo(() => {
    if (!progress) {
      return []
    }

    const insights = []

    if (progress.overdueTasks > 0) {
      insights.push('Start with overdue tasks before taking on new work.')
    }

    if (progress.urgentTasks > 0) {
      insights.push('Group urgent tasks by deadline and finish the closest one first.')
    }

    if (progress.completionRate < 50 && progress.totalTasks > 0) {
      insights.push('Reduce active work in progress and split large tasks into smaller actions.')
    }

    if (insights.length === 0) {
      insights.push('Your task plan is stable. Keep deadlines updated and review progress daily.')
    }

    return insights
  }, [progress])

  const openTaskCount = useMemo(
    () => tasks.filter((task) => task.status !== 'completed').length,
    [tasks],
  )

  const generateReminder = async (payload) => {
    setIsGenerating(true)
    setError('')

    try {
      const response = await aiService.generateReminder(payload)
      const data = response.data.data

      setRecommendations(data.recommendations ?? recommendations)
      setReminders(data.reminders ?? [])
      await loadAiWorkspace()
      await refreshNotifications()
    } catch {
      setError('Unable to generate AI reminders. Check backend OpenAI configuration.')
    } finally {
      setIsGenerating(false)
    }
  }

  return (
    <div className="mx-auto max-w-7xl">
      <div className="flex flex-col gap-4 sm:flex-row sm:items-start sm:justify-between">
        <PageHeader
          title="AI Assistant"
          description="Analyze tasks, detect risks, and generate productivity reminders."
        />
        <button
          type="button"
          onClick={loadAiWorkspace}
          className="inline-flex items-center justify-center gap-2 rounded-md border border-slate-200 bg-white px-3 py-2 text-sm font-medium text-slate-700 shadow-soft hover:bg-slate-50"
        >
          <FiRefreshCw className={['h-4 w-4', isLoading ? 'animate-spin' : ''].join(' ')} />
          Refresh
        </button>
      </div>

      {error ? (
        <div className="mb-5 rounded-lg border border-red-200 bg-red-50 px-4 py-3 text-sm text-red-700">
          {error}
        </div>
      ) : null}

      <div className="space-y-6">
        <AIWarningBanner
          overdueCount={progress?.overdueTasks ?? 0}
          urgentCount={progress?.urgentTasks ?? 0}
        />

        <section className="grid gap-6 xl:grid-cols-[1fr_380px]">
          <div className="space-y-6">
            <section className="rounded-lg border border-slate-200 bg-white p-5 shadow-soft">
              <div className="mb-4 flex items-center justify-between gap-3">
                <div>
                  <h2 className="text-sm font-semibold text-slate-950">Task recommendations</h2>
                  <p className="mt-1 text-sm text-slate-500">
                    {openTaskCount} open task(s) analyzed from your workspace.
                  </p>
                </div>
              </div>

              {isLoading ? (
                <p className="text-sm text-slate-500">Loading AI recommendations...</p>
              ) : (
                <div className="grid gap-3 lg:grid-cols-2">
                  {(recommendations.length > 0 ? recommendations : localRecommendations).map(
                    (recommendation) => (
                      <AIRecommendationCard key={recommendation} recommendation={recommendation} />
                    ),
                  )}
                </div>
              )}
            </section>

            <AIChatPanel
              messages={reminders}
              isLoading={isGenerating}
              onGenerateReminder={generateReminder}
            />
          </div>

          <aside className="space-y-6">
            <AIInsightPanel progress={progress} />

            <section className="rounded-lg border border-slate-200 bg-white p-4 shadow-soft">
              <h2 className="text-sm font-semibold text-slate-950">Productivity advice</h2>
              <div className="mt-3 space-y-3">
                {(progress?.aiInsights ?? localRecommendations).slice(0, 4).map((insight) => (
                  <p key={insight} className="rounded-md bg-slate-50 p-3 text-sm leading-6 text-slate-700">
                    {insight}
                  </p>
                ))}
              </div>
            </section>
          </aside>
        </section>
      </div>
    </div>
  )
}
