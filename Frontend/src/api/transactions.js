import api from './index'

export const getTransactions = () => api.get('/transactions')
export const getTransaction = (id) => api.get(`/transactions/${id}`)
export const getTransactionsByDate = (date) => api.get('/transactions/date', { params: { date } })
export const getTransactionsByMonth = (year, month) => api.get('/transactions/month', { params: { year, month } })
export const getDailySummary = (date) => api.get('/transactions/daily-summary', { params: { date } })
export const createTransaction = (data) => api.post('/transactions', data)
export const updateTransaction = (id, data) => api.put(`/transactions/${id}`, data)
export const deleteTransaction = (id) => api.delete(`/transactions/${id}`)