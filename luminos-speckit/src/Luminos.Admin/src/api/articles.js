import axios from 'axios'

const base = '/api/admin/articles'

export const getArticles = (page = 1, pageSize = 20) => axios.get(base, { params: { page, pageSize } })
export const getArticle = (id) => axios.get(`${base}/${id}`)
export const createArticle = (data) => axios.post(base, data)
export const updateArticle = (id, data) => axios.put(`${base}/${id}`, data)
export const togglePublish = (id, isPublished) => axios.patch(`${base}/${id}/publish`, { isPublished })
export const deleteArticle = (id) => axios.delete(`${base}/${id}`)
