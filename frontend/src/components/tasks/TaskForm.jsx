import { useEffect } from 'react'
import { useForm } from 'react-hook-form'
import { fromDateTimeLocalValue, toDateTimeLocalValue } from '../../utils/taskDate'

const defaultValues = {
  title: '',
  description: '',
  priority: 'medium',
  status: 'pending',
  deadline: '',
}

export function TaskForm({ isSubmitting, onCancel, onSubmit, task }) {
  const isEditing = Boolean(task)
  const {
    formState: { errors },
    handleSubmit,
    register,
    reset,
  } = useForm({ defaultValues })

  useEffect(() => {
    reset(
      task
        ? {
            title: task.title,
            description: task.description ?? '',
            priority: task.priority,
            status: task.status,
            deadline: toDateTimeLocalValue(task.deadline),
          }
        : defaultValues,
    )
  }, [reset, task])

  const submit = (values) => {
    const payload = {
      title: values.title.trim(),
      description: values.description.trim(),
      priority: values.priority,
      deadline: fromDateTimeLocalValue(values.deadline),
    }

    if (isEditing) {
      payload.status = values.status
    }

    onSubmit(payload)
  }

  return (
    <form className="rounded-lg border border-slate-200 bg-white p-4 shadow-soft" onSubmit={handleSubmit(submit)}>
      <div className="mb-4">
        <h2 className="text-sm font-semibold text-slate-950">{isEditing ? 'Edit task' : 'Create task'}</h2>
        <p className="mt-1 text-sm text-slate-500">Keep title, priority, and deadline clear.</p>
      </div>

      <div className="grid gap-4 md:grid-cols-2">
        <label className="md:col-span-2">
          <span className="text-sm font-medium text-slate-700">Title</span>
          <input
            className="mt-1 w-full rounded-md border border-slate-300 px-3 py-2 text-sm outline-none focus:border-primary-500 focus:ring-2 focus:ring-primary-100"
            placeholder="Task title"
            {...register('title', {
              required: 'Title is required.',
              minLength: { value: 2, message: 'Title must be at least 2 characters.' },
            })}
          />
          {errors.title ? <span className="mt-1 block text-xs text-red-600">{errors.title.message}</span> : null}
        </label>

        <label className="md:col-span-2">
          <span className="text-sm font-medium text-slate-700">Description</span>
          <textarea
            className="mt-1 min-h-24 w-full resize-y rounded-md border border-slate-300 px-3 py-2 text-sm outline-none focus:border-primary-500 focus:ring-2 focus:ring-primary-100"
            placeholder="Details or notes"
            {...register('description')}
          />
        </label>

        <label>
          <span className="text-sm font-medium text-slate-700">Priority</span>
          <select
            className="mt-1 w-full rounded-md border border-slate-300 bg-white px-3 py-2 text-sm outline-none focus:border-primary-500 focus:ring-2 focus:ring-primary-100"
            {...register('priority')}
          >
            <option value="low">Low</option>
            <option value="medium">Medium</option>
            <option value="urgent">Urgent</option>
          </select>
        </label>

        {isEditing ? (
          <label>
            <span className="text-sm font-medium text-slate-700">Status</span>
            <select
              className="mt-1 w-full rounded-md border border-slate-300 bg-white px-3 py-2 text-sm outline-none focus:border-primary-500 focus:ring-2 focus:ring-primary-100"
              {...register('status')}
            >
              <option value="pending">Pending</option>
              <option value="in-progress">In progress</option>
              <option value="completed">Completed</option>
            </select>
          </label>
        ) : null}

        <label className={isEditing ? '' : 'md:col-span-1'}>
          <span className="text-sm font-medium text-slate-700">Deadline</span>
          <input
            className="mt-1 w-full rounded-md border border-slate-300 px-3 py-2 text-sm outline-none focus:border-primary-500 focus:ring-2 focus:ring-primary-100"
            type="datetime-local"
            {...register('deadline', { required: 'Deadline is required.' })}
          />
          {errors.deadline ? (
            <span className="mt-1 block text-xs text-red-600">{errors.deadline.message}</span>
          ) : null}
        </label>
      </div>

      <div className="mt-5 flex flex-col-reverse gap-2 sm:flex-row sm:justify-end">
        {isEditing ? (
          <button
            type="button"
            onClick={onCancel}
            className="rounded-md border border-slate-200 px-4 py-2 text-sm font-medium text-slate-700 transition hover:bg-slate-50"
          >
            Cancel
          </button>
        ) : null}
        <button
          type="submit"
          disabled={isSubmitting}
          className="rounded-md bg-primary-600 px-4 py-2 text-sm font-medium text-white transition hover:bg-primary-700 disabled:cursor-not-allowed disabled:opacity-60"
        >
          {isSubmitting ? 'Saving...' : isEditing ? 'Save changes' : 'Create task'}
        </button>
      </div>
    </form>
  )
}
