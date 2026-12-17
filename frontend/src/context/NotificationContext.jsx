import { createContext, useCallback, useContext, useEffect, useMemo, useState } from 'react'
import { notificationService } from '../services/notificationService'
import { useAuth } from './AuthContext'

const NotificationContext = createContext(null)

export function NotificationProvider({ children }) {
  const { isAuthenticated } = useAuth()
  const [notifications, setNotifications] = useState([])
  const [isLoading, setIsLoading] = useState(false)
  const [error, setError] = useState('')

  const refreshNotifications = useCallback(async () => {
    if (!isAuthenticated) {
      setNotifications([])
      return
    }

    setIsLoading(true)
    setError('')

    try {
      const response = await notificationService.getNotifications()
      setNotifications(response.data.data ?? [])
    } catch {
      setError('Unable to load notifications.')
    } finally {
      setIsLoading(false)
    }
  }, [isAuthenticated])

  useEffect(() => {
    refreshNotifications()

    if (!isAuthenticated) {
      return undefined
    }

    const intervalId = window.setInterval(refreshNotifications, 30000)

    return () => window.clearInterval(intervalId)
  }, [isAuthenticated, refreshNotifications])

  const markAsRead = useCallback(async (id) => {
    const response = await notificationService.markAsRead(id)
    const updatedNotification = response.data.data

    setNotifications((current) =>
      current.map((notification) =>
        notification.id === id ? updatedNotification : notification,
      ),
    )

    return updatedNotification
  }, [])

  const unreadCount = useMemo(
    () => notifications.filter((notification) => !notification.isRead).length,
    [notifications],
  )

  const value = useMemo(
    () => ({
      error,
      isLoading,
      markAsRead,
      notifications,
      refreshNotifications,
      unreadCount,
    }),
    [error, isLoading, markAsRead, notifications, refreshNotifications, unreadCount],
  )

  return <NotificationContext.Provider value={value}>{children}</NotificationContext.Provider>
}

export function useNotifications() {
  const context = useContext(NotificationContext)

  if (!context) {
    throw new Error('useNotifications must be used inside NotificationProvider')
  }

  return context
}
