import { useState } from 'react'
import { useForm } from 'react-hook-form'
import { useNavigate } from 'react-router-dom'
import { AuthCard } from '../../components/auth/AuthCard'
import { FormField } from '../../components/auth/FormField'
import { useAuth } from '../../context/AuthContext'
import { usePageTitle } from '../../hooks/usePageTitle'

export function RegisterPage() {
  usePageTitle('Register')
  const { register: registerAccount } = useAuth()
  const navigate = useNavigate()
  const [serverError, setServerError] = useState('')
  const {
    formState: { errors, isSubmitting },
    handleSubmit,
    register,
    watch,
  } = useForm({
    defaultValues: {
      fullName: '',
      email: '',
      password: '',
      confirmPassword: '',
    },
  })

  const password = watch('password')

  const onSubmit = async (formValues) => {
    const { fullName, email, password } = formValues
    setServerError('')

    try {
      await registerAccount({ fullName, email, password })
      navigate('/', { replace: true })
    } catch (error) {
      setServerError(error.response?.data?.message ?? 'Registration failed. Try another email.')
    }
  }

  return (
    <AuthCard
      title="Create account"
      description="Start managing tasks, deadlines, and AI reminders."
      switchText="Already have an account?"
      switchLabel="Login"
      switchTo="/login"
    >
      <form className="space-y-4" onSubmit={handleSubmit(onSubmit)}>
        <FormField
          error={errors.fullName}
          label="Full name"
          placeholder="Your name"
          type="text"
          {...register('fullName', {
            required: 'Full name is required.',
            minLength: {
              value: 2,
              message: 'Full name must be at least 2 characters.',
            },
          })}
        />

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
          placeholder="At least 6 characters"
          type="password"
          {...register('password', {
            required: 'Password is required.',
            minLength: {
              value: 6,
              message: 'Password must be at least 6 characters.',
            },
          })}
        />

        <FormField
          error={errors.confirmPassword}
          label="Confirm password"
          placeholder="Repeat your password"
          type="password"
          {...register('confirmPassword', {
            required: 'Confirm your password.',
            validate: (value) => value === password || 'Passwords do not match.',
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
          {isSubmitting ? 'Creating account...' : 'Create account'}
        </button>
      </form>
    </AuthCard>
  )
}
