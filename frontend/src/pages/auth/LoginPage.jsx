import { useState } from 'react'
import { useForm } from 'react-hook-form'
import { useLocation, useNavigate } from 'react-router-dom'
import { AuthCard } from '../../components/auth/AuthCard'
import { FormField } from '../../components/auth/FormField'
import { useAuth } from '../../context/AuthContext'
import { usePageTitle } from '../../hooks/usePageTitle'

export function LoginPage() {
  usePageTitle('Login')
  const { login } = useAuth()
  const navigate = useNavigate()
  const location = useLocation()
  const [serverError, setServerError] = useState('')
  const {
    formState: { errors, isSubmitting },
    handleSubmit,
    register,
  } = useForm({
    defaultValues: {
      email: '',
      password: '',
    },
  })

  const onSubmit = async (values) => {
    setServerError('')

    try {
      await login(values)
      navigate(location.state?.from?.pathname ?? '/', { replace: true })
    } catch (error) {
      setServerError(error.response?.data?.message ?? 'Login failed. Check your credentials.')
    }
  }

  return (
    <AuthCard
      title="Login"
      description="Access your SmartTask AI workspace."
      switchText="New to SmartTask AI?"
      switchLabel="Create an account"
      switchTo="/register"
    >
      <form className="space-y-4" onSubmit={handleSubmit(onSubmit)}>
        <FormField
          error={errors.email}
          label="Email"
          placeholder="you@example.com"
          type="email"
          {...register('email', {
            required: 'Email is required.',
            pattern: {
              value: /^\S+@\S+\.\S+$/,
              message: 'Enter a valid email address.',
            },
          })}
        />

        <FormField
          error={errors.password}
          label="Password"
          placeholder="Enter your password"
          type="password"
          {...register('password', {
            required: 'Password is required.',
          })}
        />

        {serverError ? (
          <div className="rounded-md border border-red-200 bg-red-50 px-3 py-2 text-sm text-red-700">
            {serverError}
          </div>
        ) : null}

        <button
          className="w-full rounded-md bg-primary-600 px-4 py-2 text-sm font-medium text-white transition hover:bg-primary-700 disabled:cursor-not-allowed disabled:opacity-60"
          disabled={isSubmitting}
          type="submit"
        >
          {isSubmitting ? 'Signing in...' : 'Login'}
        </button>
      </form>
    </AuthCard>
  )
}
