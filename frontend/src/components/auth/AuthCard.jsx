import { Link } from 'react-router-dom'

export function AuthCard({ title, description, switchLabel, switchTo, switchText, children }) {
  return (
    <div>
      <div className="mb-6">
        <p className="text-sm font-semibold text-primary-600">SmartTask AI</p>
        <h1 className="mt-2 text-2xl font-semibold text-slate-950">{title}</h1>
        <p className="mt-1 text-sm text-slate-500">{description}</p>
      </div>

      {children}

      <p className="mt-5 text-center text-sm text-slate-500">
        {switchText}{' '}
        <Link className="font-medium text-primary-600 hover:text-primary-700" to={switchTo}>
          {switchLabel}
        </Link>
      </p>
    </div>
  )
}
