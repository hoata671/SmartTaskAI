import { FiBell, FiCheck } from 'react-icons/fi'
import { formatDateTime } from '../../utils/date'

const typeStyles = {
  ai: 'bg-primary-50 text-primary-700',
  reminder: 'bg-blue-50 text-blue-700',
  deadline: 'bg-red-50 text-red-700',
}

export function NotificationsPanel({ notifications = [], onMarkAsRead }) {
  return (
    <section className="rounded-lg border border-slate-200 bg-white shadow-soft">
      <div className="flex items-center gap-2 border-b border-slate-100 px-4 py-3">
        <FiBell className="h-4 w-4 text-primary-600" />
        <h2 className="text-sm font-semibold text-slate-950">Notifications</h2>
      </div>

      <div className="divide-y divide-slate-100">
        {notifications.length === 0 ? (
          <p className="p-4 text-sm text-slate-500">No notifications yet.</p>
        ) : (
          notifications.map((notification) => (
            <article
              key={notification.id}
              className={['p-4', notification.isRead ? 'bg-white' : 'bg-primary-50/30'].join(' ')}
            >
              <div className="flex items-start gap-3">
                <span
                  className={[
                    'mt-1 h-2 w-2 shrink-0 rounded-full',
                    notification.isRead ? 'bg-slate-300' : 'bg-primary-600',
                  ].join(' ')}
                />
                <div className="min-w-0">
                  <div className="mb-2 flex flex-wrap items-center gap-2">
                    <span
                      className={[
                        'rounded-md px-2 py-0.5 text-[11px] font-semibold uppercase',
                        typeStyles[notification.type] ?? 'bg-slate-100 text-slate-600',
                      ].join(' ')}
                    >
                      {notification.type}
                    </span>
                    {!notification.isRead ? (
                      <span className="rounded-md bg-white px-2 py-0.5 text-[11px] font-semibold text-primary-700">
                        unread
                      </span>
                    ) : null}
                  </div>
                  <p className="text-sm text-slate-700">{notification.message}</p>
                  <p className="mt-1 text-xs text-slate-400">{formatDateTime(notification.createdAt)}</p>
                  {!notification.isRead ? (
                    <button
                      type="button"
                      onClick={() => onMarkAsRead?.(notification.id)}
                      className="mt-3 inline-flex items-center gap-2 rounded-md border border-slate-200 px-2.5 py-1.5 text-xs font-medium text-slate-700 hover:bg-slate-50"
                    >
                      <FiCheck className="h-3.5 w-3.5" />
                      Mark as read
                    </button>
                  ) : null}
                </div>
              </div>
            </article>
          ))
        )}
      </div>
    </section>
  )
}
