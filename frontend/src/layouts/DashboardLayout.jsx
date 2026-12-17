import { useState } from 'react'
import { NavLink, Outlet } from 'react-router-dom'
import {
  FiBarChart2,
  FiCalendar,
  FiCheckSquare,
  FiCpu,
  FiGrid,
  FiLogOut,
  FiMenu,
  FiX,
} from 'react-icons/fi'
import { NotificationPopup } from '../components/common/NotificationPopup'
import { useAuth } from '../context/AuthContext'

const navItems = [
  { label: 'Overview', to: '/', icon: FiGrid },
  { label: 'Calendar', to: '/calendar', icon: FiCalendar },
  { label: 'My Tasks', to: '/tasks', icon: FiCheckSquare },
  { label: 'AI Assistant', to: '/ai', icon: FiCpu },
  { label: 'Analytics', to: '/analytics', icon: FiBarChart2 },
]

export function DashboardLayout() {
  const { logout } = useAuth()
  const [isOpen, setIsOpen] = useState(false)

  return (
    <div className="min-h-screen bg-slate-50 text-slate-900">
      <button
        type="button"
        className="fixed left-4 top-4 z-40 inline-flex h-10 w-10 items-center justify-center rounded-md border border-slate-200 bg-white text-slate-700 shadow-soft lg:hidden"
        onClick={() => setIsOpen(true)}
        aria-label="Open navigation"
      >
        <FiMenu className="h-5 w-5" />
      </button>

      {isOpen ? (
        <button
          aria-label="Close navigation"
          className="fixed inset-0 z-40 bg-slate-950/30 lg:hidden"
          onClick={() => setIsOpen(false)}
          type="button"
        />
      ) : null}

      <aside
        className={[
          'fixed inset-y-0 left-0 z-50 w-64 border-r border-slate-200 bg-white px-4 py-5 transition-transform lg:z-auto lg:block lg:translate-x-0',
          isOpen ? 'translate-x-0' : '-translate-x-full',
        ].join(' ')}
      >
        <button
          type="button"
          className="absolute right-3 top-3 inline-flex h-8 w-8 items-center justify-center rounded-md text-slate-500 hover:bg-slate-100 lg:hidden"
          onClick={() => setIsOpen(false)}
          aria-label="Close navigation"
        >
          <FiX className="h-5 w-5" />
        </button>

        <div className="mb-8 px-2">
          <p className="text-lg font-bold text-slate-950">SmartTask AI</p>
          <p className="text-xs text-slate-500">Personal productivity dashboard</p>
        </div>

        <div className="mb-5 px-2">
          <NotificationPopup align="left" />
        </div>

        <nav className="space-y-1">
          {navItems.map((item) => {
            const Icon = item.icon

            return (
              <NavLink
                key={item.to}
                to={item.to}
                onClick={() => setIsOpen(false)}
                className={({ isActive }) =>
                  [
                    'flex items-center gap-3 rounded-md px-3 py-2 text-sm font-medium transition',
                    isActive
                      ? 'bg-primary-50 text-primary-700'
                      : 'text-slate-600 hover:bg-slate-100 hover:text-slate-950',
                  ].join(' ')
                }
              >
                <Icon className="h-4 w-4" />
                {item.label}
              </NavLink>
            )
          })}
        </nav>

        <button
          type="button"
          onClick={logout}
          className="absolute bottom-5 left-4 right-4 flex items-center gap-3 rounded-md px-3 py-2 text-sm font-medium text-slate-600 transition hover:bg-slate-100 hover:text-slate-950"
        >
          <FiLogOut className="h-4 w-4" />
          Logout
        </button>
      </aside>

      <div className="fixed right-4 top-4 z-30 lg:hidden">
        <NotificationPopup />
      </div>

      <main className="min-h-screen px-4 py-6 pt-20 lg:ml-64 lg:px-8 lg:pt-6">
        <Outlet />
      </main>
    </div>
  )
}
