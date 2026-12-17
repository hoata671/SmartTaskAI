import httpClient from '../api/httpClient'

export const notificationService = {
  getNotifications: () => httpClient.get('/notifications'),
  markAsRead: (id) => httpClient.patch(`/notifications/read/${id}`),
}
