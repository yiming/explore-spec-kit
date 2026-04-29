import axios from 'axios'

const base = '/api/admin/orders'

export const getOrders = (page = 1, pageSize = 20, status = '') =>
  axios.get(base, { params: { page, pageSize, status: status || undefined } })

export const updateOrderStatus = (id, status) =>
  axios.put(`${base}/${id}/status`, { status })
