import { forwardRef } from 'react'

export const FormField = forwardRef(function FormField({ error, label, ...inputProps }, ref) {
  return (
    <label className="block">
      <span className="text-sm font-medium text-slate-700">{label}</span>
      <input
        ref={ref}
        className="mt-1 w-full rounded-md border border-slate-300 px-3 py-2 text-sm outline-none transition focus:border-primary-500 focus:ring-2 focus:ring-primary-100"
        {...inputProps}
      />
      {error ? <span className="mt-1 block text-xs text-red-600">{error.message}</span> : null}
    </label>
  )
})
