import api from './index'

export const getExpenseItems = () => api.get('/expenseitems')
export const getExpenseItem = (id) => api.get(`/expenseitems/${id}`)
export const createExpenseItem = (data) => api.post('/expenseitems', data)
export const updateExpenseItem = (id, data) => api.put(`/expenseitems/${id}`, data)
export const deleteExpenseItem = (id) => api.delete(`/expenseitems/${id}`)