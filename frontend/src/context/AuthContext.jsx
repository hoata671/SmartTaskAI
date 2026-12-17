import { createContext, useCallback, useContext, useEffect, useMemo, useState } from 'react'
import { authService } from '../services/authService'

const AuthContext = createContext(null)
const tokenKey = 'smarttask_token'

export function AuthProvider({ children }) {
  const [token, setToken] = useState(() => localStorage.getItem(tokenKey))
  const [user, setUser] = useState(null)
  const [isInitializing, setIsInitializing] = useState(Boolean(token))

  const clearAuth = useCallback(() => {
    localStorage.removeItem(tokenKey)
    setToken(null)
    setUser(null)
  }, [])

  useEffect(() => {
    let ignore = false

    async function loadCurrentUser() {
      if (!token) {
        setIsInitializing(false)
        return
      }

      try {
        const response = await authService.me()

        if (!ignore) {
          setUser(response.data.data)
        }
      } catch {
        if (!ignore) {
          clearAuth()
        }
      } finally {
        if (!ignore) {
          setIsInitializing(false)
        }
      }
    }

    loadCurrentUser()

    return () => {
      ignore = true
    }
  }, [clearAuth, token])

  const login = useCallback(async (payload) => {
    const response = await authService.login(payload)
    const authData = response.data.data

    localStorage.setItem(tokenKey, authData.token)
    setToken(authData.token)
    setUser(authData.user)

    return authData
  }, [])

  const register = useCallback(async (payload) => {
    const response = await authService.register(payload)
    const authData = response.data.data

    localStorage.setItem(tokenKey, authData.token)
    setToken(authData.token)
    setUser(authData.user)

    return authData
  }, [])

  const logout = useCallback(async () => {
    try {
      if (token) {
        await authService.logout()
      }
    } finally {
      clearAuth()
    }
  }, [clearAuth, token])

  const value = useMemo(
    () => ({
      isAuthenticated: Boolean(token),
      isInitializing,
      login,
      logout,
      register,
      token,
      user,
      setUser,
    }),
    [isInitializing, login, logout, register, token, user],
  )

  return <AuthContext.Provider value={value}>{children}</AuthContext.Provider>
}

export function useAuth() {
  const context = useContext(AuthContext)

  if (!context) {
    throw new Error('useAuth must be used inside AuthProvider')
  }

  return context
}
