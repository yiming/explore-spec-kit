import axios from 'axios'

const base = '/api/admin/categories'

export const getTree = () => axios.get(base)
export const createCategory = (data) => axios.post(base, data)
export const updateCategory = (id, data) => axios.put(`${base}/${id}`, data)
export const deleteCategory = (id) => axios.delete(`${base}/${id}`)
