import httpClient from '../api/httpClient'

export const authService = {
  register: (payload) => httpClient.post('/auth/register', payload),
  login: (payload) => httpClient.post('/auth/login', payload),
  logout: () => httpClient.post('/auth/logout'),
  me: () => httpClient.get('/auth/me'),
}
