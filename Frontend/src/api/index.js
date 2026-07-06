import axios from 'axios'

const api = axios.create({
  baseURL: '/api',
  headers: { 'Content-Type': 'application/json' }
})

api.interceptors.response.use(
  response => response,
  error => {
    const msg = error.response?.data
    const text = typeof msg === 'string' ? msg : msg?.title || error.message
    return Promise.reject(new Error(text))
  }
)

export default api