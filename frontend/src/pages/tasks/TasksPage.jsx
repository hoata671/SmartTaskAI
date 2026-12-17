import { useEffect, useMemo, useState } from 'react'
import { FiRefreshCw, FiSearch } from 'react-icons/fi'
import { PageHeader } from '../../components/common/PageHeader'
import { TaskForm } from '../../components/tasks/TaskForm'
import { TaskList } from '../../components/tasks/TaskList'
import { usePageTitle } from '../../hooks/usePageTitle'
import { taskService } from '../../services/taskService'

const statusFilters = [
  { label: 'All', value: 'all' },
  { label: 'Pending', value: 'pending' },
  { label: 'In progress', value: 'in-progress' },
  { label: 'Completed', value: 'completed' },
]

export function TasksPage() {
  usePageTitle('My Tasks')
  const [tasks, setTasks] = useState([])
  const [editingTask, setEditingTask] = useState(null)
  const [isLoading, setIsLoading] = useState(true)
  const [isSaving, setIsSaving] = useState(false)
  const [busyTaskId, setBusyTaskId] = useState('')
  const [error, setError] = useState('')
  const [search, setSearch] = useState('')
  const [statusFilter, setStatusFilter] = useState('all')

  const loadTasks = async () => {
    setIsLoading(true)
    setError('')

    try {
      const response = await taskService.getTasks()
      setTasks(response.data.data ?? [])
    } catch {
      setError('Unable to load tasks. Check that the backend API is running.')
    } finally {
      setIsLoading(false)
    }
  }

  useEffect(() => {
    loadTasks()
  }, [])

  const filteredTasks = useMemo(() => {
    const query = search.trim().toLowerCase()

    return tasks
      .filter((task) => (statusFilter === 'all' ? true : task.status === statusFilter))
      .filter((task) => {
        if (!query) {
          return true
        }

        return (
          task.title.toLowerCase().includes(query) ||
          task.description?.toLowerCase().includes(query)
        )
      })
      .sort((a, b) => new Date(a.deadline) - new Date(b.deadline))
  }, [search, statusFilter, tasks])

  const upsertTask = (task) => {
    setTasks((currentTasks) => {
      const exists = currentTasks.some((item) => item.id === task.id)

      if (!exists) {
        return [task, ...currentTasks]
      }

      return currentTasks.map((item) => (item.id === task.id ? task : item))
    })
  }

  const handleSubmit = async (payload) => {
    setIsSaving(true)
    setError('')

    try {
      const response = editingTask
        ? await taskService.updateTask(editingTask.id, payload)
        : await taskService.createTask(payload)

      upsertTask(response.data.data)
      setEditingTask(null)
    } catch (requestError) {
      setError(requestError.response?.data?.message ?? 'Unable to save task.')
    } finally {
      setIsSaving(false)
    }
  }

  const handleDelete = async (task) => {
    const confirmed = window.confirm(`Delete "${task.title}"?`)

    if (!confirmed) {
      return
    }

    setBusyTaskId(task.id)
    setError('')

    try {
      await taskService.deleteTask(task.id)
      setTasks((currentTasks) => currentTasks.filter((item) => item.id !== task.id))

      if (editingTask?.id === task.id) {
        setEditingTask(null)
      }
    } catch (requestError) {
      setError(requestError.response?.data?.message ?? 'Unable to delete task.')
    } finally {
      setBusyTaskId('')
    }
  }

  const handleStatusChange = async (task, status) => {
    if (task.status === status) {
      return
    }

    setBusyTaskId(task.id)
    setError('')

    try {
      const response = await taskService.updateStatus(task.id, { status })
      upsertTask(response.data.data)
    } catch (requestError) {
      setError(requestError.response?.data?.message ?? 'Unable to update task status.')
    } finally {
      setBusyTaskId('')
    }
  }

  return (
    <div className="mx-auto max-w-7xl">
      <PageHeader
        title="My Tasks"
        description="Create, edit, delete, and update task status from one workspace."
      />

      {error ? (
        <div className="mb-5 rounded-lg border border-red-200 bg-red-50 px-4 py-3 text-sm text-red-700">
          {error}
        </div>
      ) : null}

      <section className="grid gap-6 xl:grid-cols-[420px_1fr]">
        <TaskForm
          task={editingTask}
          isSubmitting={isSaving}
          onSubmit={handleSubmit}
          onCancel={() => setEditingTask(null)}
        />

        <div className="space-y-4">
          <div className="rounded-lg border border-slate-200 bg-white p-4 shadow-soft">
            <div className="flex flex-col gap-3 lg:flex-row lg:items-center lg:justify-between">
              <div className="relative flex-1">
                <FiSearch className="pointer-events-none absolute left-3 top-1/2 h-4 w-4 -translate-y-1/2 text-slate-400" />
                <input
                  className="w-full rounded-md border border-slate-300 py-2 pl-9 pr-3 text-sm outline-none focus:border-primary-500 focus:ring-2 focus:ring-primary-100"
                  placeholder="Search tasks"
                  value={search}
                  onChange={(event) => setSearch(event.target.value)}
                />
              </div>

              <div className="flex flex-wrap gap-2">
                {statusFilters.map((filter) => (
                  <button
                    key={filter.value}
                    type="button"
                    onClick={() => setStatusFilter(filter.value)}
                    className={[
                      'rounded-md px-3 py-2 text-sm font-medium transition',
                      statusFilter === filter.value
                        ? 'bg-primary-600 text-white'
                        : 'bg-slate-100 text-slate-700 hover:bg-slate-200',
                    ].join(' ')}
                  >
                    {filter.label}
                  </button>
                ))}
                <button
                  type="button"
                  onClick={loadTasks}
                  className="inline-flex items-center gap-2 rounded-md border border-slate-200 px-3 py-2 text-sm font-medium text-slate-700 hover:bg-slate-50"
                >
                  <FiRefreshCw className="h-4 w-4" />
                  Refresh
                </button>
              </div>
            </div>
          </div>

          {isLoading ? (
            <div className="rounded-lg border border-slate-200 bg-white p-6 text-sm text-slate-500 shadow-soft">
              Loading tasks...
            </div>
          ) : (
            <TaskList
              tasks={filteredTasks}
              isBusy={Boolean(busyTaskId)}
              onEdit={setEditingTask}
              onDelete={handleDelete}
              onStatusChange={handleStatusChange}
            />
          )}
        </div>
      </section>
    </div>
  )
}
