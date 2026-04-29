<template>
  <div style="padding:24px;max-width:900px">
    <h2>{{ isEdit ? '編輯商品' : '新增商品' }}</h2>

    <el-form :model="form" label-width="80px">
      <el-form-item label="名稱">
        <el-input v-model="form.name" @input="autoSlug" />
      </el-form-item>
      <el-form-item label="Slug">
        <el-input v-model="form.slug" />
      </el-form-item>
      <el-form-item label="描述">
        <el-input v-model="form.description" type="textarea" :rows="4" />
      </el-form-item>
      <el-form-item label="分類">
        <el-select v-model="form.categoryId">
          <el-option v-for="c in categories" :key="c.id" :label="c.name" :value="c.id" />
        </el-select>
      </el-form-item>
      <el-form-item label="價格">
        <el-input-number v-model="form.price" :min="0" :precision="2" />
      </el-form-item>
      <el-form-item label="庫存">
        <el-input-number v-model="form.stock" :min="0" />
      </el-form-item>
      <el-form-item>
        <el-button type="primary" @click="handleSave">儲存商品</el-button>
        <el-button @click="$router.push('/products')">取消</el-button>
      </el-form-item>
    </el-form>

    <!-- 圖片管理（US2 — 僅在編輯模式顯示）-->
    <div v-if="isEdit" style="margin-top:32px;border-top:1px solid #e4e7ed;padding-top:24px">
      <h3>商品圖片（最多 5 張，JPG/PNG，≤ 2MB）</h3>
      <div style="display:flex;flex-wrap:wrap;gap:12px;margin-bottom:16px">
        <div v-for="img in images" :key="img.id" style="position:relative">
          <img :src="img.imagePath" style="width:100px;height:100px;object-fit:cover;border-radius:4px;border:1px solid #e4e7ed" />
          <el-button circle size="small" type="danger" style="position:absolute;top:-8px;right:-8px" @click="handleDeleteImage(img)">×</el-button>
          <div style="text-align:center;font-size:12px;color:#999">第 {{ img.sortOrder + 1 }} 張</div>
        </div>
      </div>
      <el-upload action="#" :http-request="handleUpload" accept=".jpg,.jpeg,.png" :show-file-list="false">
        <el-button>上傳圖片</el-button>
      </el-upload>
    </div>
  </div>
</template>

<script setup>
import { ref, computed, onMounted } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { ElMessage } from 'element-plus'
import { getProduct, createProduct, updateProduct } from '../api/products'
import { getImages, uploadImage, deleteImage } from '../api/productImages'
import { getTree } from '../api/categories'

const route = useRoute()
const router = useRouter()
const isEdit = computed(() => !!route.params.id)

const form = ref({ name: '', slug: '', description: '', price: 0, stock: 0, categoryId: null })
const categories = ref([])
const images = ref([])

const flattenTree = (nodes, prefix = '') => {
  const result = []
  nodes.forEach(n => { result.push({ id: n.id, name: prefix + n.name }); result.push(...flattenTree(n.children || [], '　' + prefix)) })
  return result
}

const autoSlug = () => {
  if (!isEdit.value) form.value.slug = form.value.name.toLowerCase().replace(/\s+/g, '-').replace(/[^\w-]/g, '')
}

const loadImages = async () => {
  if (isEdit.value) {
    const res = await getImages(route.params.id)
    images.value = res.data
  }
}

onMounted(async () => {
  const treeRes = await getTree()
  categories.value = flattenTree(treeRes.data.filter(c => c.type === 'Product' || true))
  if (isEdit.value) {
    const res = await getProduct(route.params.id)
    Object.assign(form.value, res.data)
    await loadImages()
  }
})

const handleSave = async () => {
  try {
    if (isEdit.value) await updateProduct(route.params.id, form.value)
    else {
      const res = await createProduct(form.value)
      ElMessage.success('商品建立成功，請上傳圖片')
      router.push(`/products/${res.data.id}/edit`)
      return
    }
    ElMessage.success('儲存成功')
    router.push('/products')
  } catch (e) { ElMessage.error(e.response?.data?.error || '儲存失敗') }
}

const handleUpload = async ({ file }) => {
  const fd = new FormData()
  fd.append('file', file)
  try {
    await uploadImage(route.params.id, fd)
    ElMessage.success('上傳成功')
    await loadImages()
  } catch (e) { ElMessage.error(e.response?.data?.error || '上傳失敗') }
}

const handleDeleteImage = async (img) => {
  try {
    await deleteImage(route.params.id, img.id)
    ElMessage.success('刪除成功')
    await loadImages()
  } catch (e) { ElMessage.error(e.response?.data?.error || '刪除失敗') }
}
</script>
