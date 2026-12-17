import { useEffect, useRef, useState } from 'react'
import { FiBell, FiCheck, FiRefreshCw } from 'react-icons/fi'
import { useNotifications } from '../../context/NotificationContext'
import { formatDateTime } from '../../utils/date'

const typeStyles = {
  ai: 'bg-primary-50 text-primary-700',
  reminder: 'bg-blue-50 text-blue-700',
  deadline: 'bg-red-50 text-red-700',
}

export function NotificationPopup({ align = 'right' }) {
  const {
    isLoading,
    markAsRead,
    notifications,
    refreshNotifications,
    unreadCount,
  } = useNotifications()
  const [isOpen, setIsOpen] = useState(false)
  const popupRef = useRef(null)

  useEffect(() => {
    function handleClickOutside(event) {
      if (popupRef.current && !popupRef.current.contains(event.target)) {
        setIsOpen(false)
      }
    }

    document.addEventListener('mousedown', handleClickOutside)

    return () => document.removeEventListener('mousedown', handleClickOutside)
  }, [])

  const visibleNotifications = notifications.slice(0, 8)

  return (
    <div ref={popupRef} className="relative">
      <button
        type="button"
        onClick={() => setIsOpen((current) => !current)}
        className="relative inline-flex h-10 w-10 items-center justify-center rounded-md border border-slate-200 bg-white text-slate-700 transition hover:bg-slate-50"
        aria-label="Open notifications"
      >
        <FiBell className="h-5 w-5" />
        {unreadCount > 0 ? (
          <span className="absolute -right-1 -top-1 flex h-5 min-w-5 items-center justify-center rounded-full bg-red-600 px-1 text-[11px] font-semibold text-white">
            {unreadCount > 9 ? '9+' : unreadCount}
          </span>
        ) : null}
      </button>

      {isOpen ? (
        <div
          className={[
            'absolute z-50 mt-2 w-[min(22rem,calc(100vw-2rem))] overflow-hidden rounded-lg border border-slate-200 bg-white shadow-soft',
            align === 'left' ? 'left-0' : 'right-0',
          ].join(' ')}
        >
          <div className="flex items-center justify-between gap-3 border-b border-slate-100 px-4 py-3">
            <div>
              <h2 className="text-sm font-semibold text-slate-950">Notifications</h2>
              <p className="text-xs text-slate-500">{unreadCount} unread</p>
            </div>
            <button
              type="button"
              onClick={refreshNotifications}
              className="inline-flex h-8 w-8 items-center justify-center rounded-md text-slate-500 hover:bg-slate-100"
              aria-label="Refresh notifications"
            >
              <FiRefreshCw className={['h-4 w-4', isLoading ? 'animate-spin' : ''].join(' ')} />
            </button>
          </div>

          <div className="max-h-96 overflow-auto">
            {visibleNotifications.length === 0 ? (
              <p className="p-4 text-sm text-slate-500">No notifications yet.</p>
            ) : (
              visibleNotifications.map((notification) => (
                <article
                  key={notification.id}
                  className={[
                    'border-b border-slate-100 p-4 last:border-b-0',
                    notification.isRead ? 'bg-white' : 'bg-primary-50/40',
                  ].join(' ')}
                >
                  <div className="flex items-start gap-3">
                    <span
                      className={[
                        'mt-1 h-2 w-2 shrink-0 rounded-full',
                        notification.isRead ? 'bg-slate-300' : 'bg-primary-600',
                      ].join(' ')}
                    />
                    <div className="min-w-0 flex-1">
                      <div className="mb-2 flex flex-wrap items-center gap-2">
                        <span
                          className={[
                            'rounded-md px-2 py-0.5 text-[11px] font-semibold uppercase',
                            typeStyles[notification.type] ?? 'bg-slate-100 text-slate-600',
                          ].join(' ')}
                        >
                          {notification.type}
                        </span>
                        <span className="text-xs text-slate-400">
                          {formatDateTime(notification.createdAt)}
                        </span>
                      </div>
                      <p className="text-sm leading-6 text-slate-700">{notification.message}</p>
                    </div>
                  </div>

                  {!notification.isRead ? (
                    <button
                      type="button"
                      onClick={() => markAsRead(notification.id)}
                      className="mt-3 inline-flex items-center gap-2 rounded-md border border-slate-200 px-2.5 py-1.5 text-xs font-medium text-slate-700 hover:bg-slate-50"
                    >
                      <FiCheck className="h-3.5 w-3.5" />
                      Mark as read
                    </button>
                  ) : null}
                </article>
              ))
            )}
          </div>
        </div>
      ) : null}
    </div>
  )
}
