import httpClient from '../api/httpClient'

export const aiService = {
  generateReminder: (payload) => httpClient.post('/ai/reminder', payload),
  getSuggestions: () => httpClient.get('/ai/suggestions'),
}
