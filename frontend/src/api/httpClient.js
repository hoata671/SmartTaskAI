import axios from 'axios'

const httpClient = axios.create({
  baseURL: import.meta.env.VITE_API_URL ?? 'http://localhost:5027/api',
  headers: {
    'Content-Type': 'application/json',
  },
})

httpClient.interceptors.request.use((config) => {
  const token = localStorage.getItem('smarttask_token')

  if (token) {
    config.headers.Authorization = `Bearer ${token}`
  }

  return config
})

export default httpClient
