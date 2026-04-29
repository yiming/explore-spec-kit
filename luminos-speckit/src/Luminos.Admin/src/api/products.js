import axios from 'axios'

const base = '/api/admin/products'

export const getProducts = (page = 1, pageSize = 20) => axios.get(base, { params: { page, pageSize } })
export const getProduct = (id) => axios.get(`${base}/${id}`)
export const createProduct = (data) => axios.post(base, data)
export const updateProduct = (id, data) => axios.put(`${base}/${id}`, data)
export const toggleProduct = (id) => axios.patch(`${base}/${id}/toggle`)
export const deleteProduct = (id) => axios.delete(`${base}/${id}`)
