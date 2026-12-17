import { useCallback, useEffect, useMemo, useState } from 'react'
import FullCalendar from '@fullcalendar/react'
import dayGridPlugin from '@fullcalendar/daygrid'
import interactionPlugin from '@fullcalendar/interaction'
import timeGridPlugin from '@fullcalendar/timegrid'
import { FiCalendar, FiClock, FiCpu } from 'react-icons/fi'
import { PageHeader } from '../../components/common/PageHeader'
import { TaskPriorityBadge } from '../../components/tasks/TaskPriorityBadge'
import { TaskStatusBadge } from '../../components/tasks/TaskStatusBadge'
import { usePageTitle } from '../../hooks/usePageTitle'
import { aiService } from '../../services/aiService'
import { taskService } from '../../services/taskService'
import { formatDateTime } from '../../utils/date'

const priorityColors = {
  urgent: '#ef4444',
  medium: '#f59e0b',
  low: '#3b82f6',
}

const viewMap = {
  dayGridMonth: 'month',
  timeGridWeek: 'week',
  timeGridDay: 'day',
}

export function CalendarPage() {
  usePageTitle('Calendar')
  const [view, setView] = useState('dayGridMonth')
  const [anchorDate, setAnchorDate] = useState(new Date())
  const [tasks, setTasks] = useState([])
  const [selectedTask, setSelectedTask] = useState(null)
  const [insights, setInsights] = useState([])
  const [isLoading, setIsLoading] = useState(true)
  const [error, setError] = useState('')

  const loadCalendar = useCallback(async () => {
    setIsLoading(true)
    setError('')

    try {
      const [calendarResponse, aiResponse] = await Promise.allSettled([
        taskService.getCalendar({
          view: viewMap[view],
          date: anchorDate.toISOString().slice(0, 10),
        }),
        aiService.getSuggestions(),
      ])

      if (calendarResponse.status === 'fulfilled') {
        setTasks(calendarResponse.value.data.data.tasks ?? [])
      } else {
        setError('Unable to load calendar tasks.')
      }

      if (aiResponse.status === 'fulfilled') {
        setInsights(aiResponse.value.data.data.recommendations ?? [])
      }
    } finally {
      setIsLoading(false)
    }
  }, [anchorDate, view])

  useEffect(() => {
    loadCalendar()
  }, [loadCalendar])

  const events = useMemo(
    () =>
      tasks.map((task) => ({
        id: task.id,
        title: task.title,
        start: task.deadline,
        backgroundColor: task.status === 'completed' ? '#10b981' : priorityColors[task.priority],
        extendedProps: { task },
      })),
    [tasks],
  )

  const upcomingTasks = useMemo(
    () =>
      [...tasks]
        .sort((a, b) => new Date(a.deadline) - new Date(b.deadline))
        .slice(0, 6),
    [tasks],
  )

  return (
    <div className="mx-auto max-w-7xl">
      <PageHeader
        title="Calendar"
        description="Review task deadlines in month, week, and day views."
      />

      {error ? (
        <div className="mb-5 rounded-lg border border-red-200 bg-red-50 px-4 py-3 text-sm text-red-700">
          {error}
        </div>
      ) : null}

      <section className="grid gap-6 xl:grid-cols-[1fr_360px]">
        <div className="relative rounded-lg border border-slate-200 bg-white p-4 shadow-soft">
          {isLoading ? (
            <div className="absolute right-4 top-4 z-10 rounded-md bg-white/90 px-3 py-1.5 text-xs font-medium text-slate-500 shadow-soft">
              Loading calendar...
            </div>
          ) : null}
            <FullCalendar
              plugins={[dayGridPlugin, timeGridPlugin, interactionPlugin]}
              initialView={view}
              events={events}
              height="auto"
              headerToolbar={{
                left: 'prev,next today',
                center: 'title',
                right: 'dayGridMonth,timeGridWeek,timeGridDay',
              }}
              datesSet={(info) => {
                setView((currentView) => (currentView === info.view.type ? currentView : info.view.type))
                setAnchorDate((currentDate) =>
                  currentDate.getTime() === info.start.getTime() ? currentDate : info.start,
                )
              }}
              eventClick={(info) => {
                setSelectedTask(info.event.extendedProps.task)
              }}
            />
        </div>

        <aside className="space-y-6">
          <section className="rounded-lg border border-slate-200 bg-white shadow-soft">
            <div className="flex items-center gap-2 border-b border-slate-100 px-4 py-3">
              <FiClock className="h-4 w-4 text-primary-600" />
              <h2 className="text-sm font-semibold text-slate-950">Upcoming in view</h2>
            </div>
            <div className="divide-y divide-slate-100">
              {upcomingTasks.length === 0 ? (
                <p className="p-4 text-sm text-slate-500">No tasks in this range.</p>
              ) : (
                upcomingTasks.map((task) => (
                  <button
                    key={task.id}
                    type="button"
                    onClick={() => setSelectedTask(task)}
                    className="block w-full p-4 text-left transition hover:bg-slate-50"
                  >
                    <div className="flex items-start justify-between gap-3">
                      <div className="min-w-0">
                        <p className="truncate text-sm font-medium text-slate-950">{task.title}</p>
                        <p className="mt-1 text-xs text-slate-500">{formatDateTime(task.deadline)}</p>
                      </div>
                      <TaskPriorityBadge priority={task.priority} />
                    </div>
                  </button>
                ))
              )}
            </div>
          </section>

          <section className="rounded-lg border border-slate-200 bg-white p-4 shadow-soft">
            <div className="mb-3 flex items-center gap-2">
              <FiCpu className="h-4 w-4 text-primary-600" />
              <h2 className="text-sm font-semibold text-slate-950">AI insight</h2>
            </div>
            <p className="text-sm leading-6 text-slate-600">
              {insights[0] ?? 'Focus on visible urgent deadlines and keep completed tasks updated.'}
            </p>
          </section>

          {selectedTask ? (
            <section className="rounded-lg border border-slate-200 bg-white p-4 shadow-soft">
              <div className="mb-3 flex items-center gap-2">
                <FiCalendar className="h-4 w-4 text-primary-600" />
                <h2 className="text-sm font-semibold text-slate-950">Selected task</h2>
              </div>
              <p className="font-medium text-slate-950">{selectedTask.title}</p>
              <p className="mt-2 text-sm leading-6 text-slate-600">{selectedTask.description}</p>
              <p className="mt-3 text-xs text-slate-500">{formatDateTime(selectedTask.deadline)}</p>
              <div className="mt-3 flex flex-wrap gap-2">
                <TaskPriorityBadge priority={selectedTask.priority} />
                <TaskStatusBadge status={selectedTask.status} />
              </div>
            </section>
          ) : null}
        </aside>
      </section>
    </div>
  )
}
