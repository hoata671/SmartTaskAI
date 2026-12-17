import { useState } from 'react'
import { FiSend } from 'react-icons/fi'

export function AIChatPanel({ isLoading, messages = [], onGenerateReminder }) {
  const [lookAheadDays, setLookAheadDays] = useState(7)

  return (
    <section className="rounded-lg border border-slate-200 bg-white shadow-soft">
      <div className="border-b border-slate-100 px-4 py-3">
        <h2 className="text-sm font-semibold text-slate-950">AI chat panel</h2>
        <p className="mt-1 text-xs text-slate-500">Generate reminders from your current task data.</p>
      </div>

      <div className="max-h-80 space-y-3 overflow-auto p-4">
        {messages.length === 0 ? (
          <p className="text-sm text-slate-500">No generated reminders yet.</p>
        ) : (
          messages.map((message, index) => (
            <div key={`${message}-${index}`} className="rounded-md bg-primary-50 p-3 text-sm leading-6 text-primary-950">
              {message}
            </div>
          ))
        )}
      </div>

      <div className="flex flex-col gap-3 border-t border-slate-100 p-4 sm:flex-row">
        <label className="flex-1">
          <span className="sr-only">Look ahead days</span>
          <input
            className="w-full rounded-md border border-slate-300 px-3 py-2 text-sm outline-none focus:border-primary-500 focus:ring-2 focus:ring-primary-100"
            min="1"
            max="30"
            type="number"
            value={lookAheadDays}
            onChange={(event) => setLookAheadDays(Number(event.target.value))}
          />
        </label>
        <button
          type="button"
          disabled={isLoading}
          onClick={() => onGenerateReminder({ lookAheadDays })}
          className="inline-flex items-center justify-center gap-2 rounded-md bg-primary-600 px-4 py-2 text-sm font-medium text-white transition hover:bg-primary-700 disabled:cursor-not-allowed disabled:opacity-60"
        >
          <FiSend className="h-4 w-4" />
          {isLoading ? 'Generating...' : 'Generate reminder'}
        </button>
      </div>
    </section>
  )
}
