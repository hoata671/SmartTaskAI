import { lazy, Suspense } from 'react'
import { createBrowserRouter } from 'react-router-dom'
import { AuthLayout } from '../layouts/AuthLayout'
import { DashboardLayout } from '../layouts/DashboardLayout'
import { LoginPage } from '../pages/auth/LoginPage'
import { RegisterPage } from '../pages/auth/RegisterPage'
import { DashboardPage } from '../pages/dashboard/DashboardPage'
import { TasksPage } from '../pages/tasks/TasksPage'
import { ProtectedRoute } from './ProtectedRoute'
import { PublicRoute } from './PublicRoute'

const AnalyticsPage = lazy(() =>
  import('../pages/analytics/AnalyticsPage').then((module) => ({ default: module.AnalyticsPage })),
)
const AIAssistantPage = lazy(() =>
  import('../pages/ai/AIAssistantPage').then((module) => ({ default: module.AIAssistantPage })),
)
const CalendarPage = lazy(() =>
  import('../pages/calendar/CalendarPage').then((module) => ({ default: module.CalendarPage })),
)

function LazyPage({ children }) {
  return (
    <Suspense fallback={<div className="text-sm text-slate-500">Loading page...</div>}>
      {children}
    </Suspense>
  )
}

export const router = createBrowserRouter([
  {
    element: <PublicRoute />,
    children: [
      {
        element: <AuthLayout />,
        children: [
          { path: '/login', element: <LoginPage /> },
          { path: '/register', element: <RegisterPage /> },
        ],
      },
    ],
  },
  {
    element: <ProtectedRoute />,
    children: [
      {
        element: <DashboardLayout />,
        children: [
          { path: '/', element: <DashboardPage /> },
          { path: '/tasks', element: <TasksPage /> },
          {
            path: '/calendar',
            element: (
              <LazyPage>
                <CalendarPage />
              </LazyPage>
            ),
          },
          {
            path: '/analytics',
            element: (
              <LazyPage>
                <AnalyticsPage />
              </LazyPage>
            ),
          },
          {
            path: '/ai',
            element: (
              <LazyPage>
                <AIAssistantPage />
              </LazyPage>
            ),
          },
        ],
      },
    ],
  },
])
