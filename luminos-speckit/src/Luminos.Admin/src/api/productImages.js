import axios from 'axios'

const base = (productId) => `/api/admin/products/${productId}/images`

export const getImages = (productId) => axios.get(base(productId))
export const uploadImage = (productId, formData) => axios.post(base(productId), formData, { headers: { 'Content-Type': 'multipart/form-data' } })
export const deleteImage = (productId, imageId) => axios.delete(`${base(productId)}/${imageId}`)
export const reorderImages = (productId, items) => axios.put(`${base(productId)}/reorder`, items)
