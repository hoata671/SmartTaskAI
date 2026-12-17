import httpClient from '../api/httpClient'

export const taskService = {
  getTasks: () => httpClient.get('/tasks'),
  getTask: (id) => httpClient.get(`/tasks/${id}`),
  createTask: (payload) => httpClient.post('/tasks', payload),
  updateTask: (id, payload) => httpClient.put(`/tasks/${id}`, payload),
  deleteTask: (id) => httpClient.delete(`/tasks/${id}`),
  updateStatus: (id, payload) => httpClient.patch(`/tasks/status/${id}`, payload),
  getCalendar: (params) => httpClient.get('/tasks/calendar', { params }),
  getProgress: () => httpClient.get('/tasks/progress'),
}
