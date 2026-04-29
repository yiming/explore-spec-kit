<template>
  <div style="padding: 24px">
    <h2>{{ isEdit ? '編輯文章' : '新增文章' }}</h2>

    <el-form :model="form" label-width="80px" style="max-width:1200px">
      <el-form-item label="標題">
        <el-input v-model="form.title" @input="autoSlug" />
      </el-form-item>
      <el-form-item label="Slug">
        <el-input v-model="form.slug" />
      </el-form-item>
      <el-form-item label="摘要">
        <el-input v-model="form.summary" type="textarea" :rows="2" />
      </el-form-item>
      <el-form-item label="分類">
        <el-select v-model="form.categoryId">
          <el-option v-for="c in categories" :key="c.id" :label="c.name" :value="c.id" />
        </el-select>
      </el-form-item>
      <el-form-item label="封面圖">
        <el-input v-model="form.coverImage" placeholder="圖片 URL" />
      </el-form-item>

      <el-form-item label="內文">
        <div style="display:flex; gap:16px; width:100%">
          <el-input v-model="form.body" type="textarea" :rows="20" style="flex:1" placeholder="Markdown 語法" />
          <div style="flex:1; border:1px solid #e4e7ed; padding:12px; overflow:auto; max-height:460px"
               v-html="previewHtml" />
        </div>
      </el-form-item>

      <el-form-item>
        <el-button type="primary" @click="handleSave">儲存</el-button>
        <el-button @click="$router.push('/articles')">取消</el-button>
      </el-form-item>
    </el-form>
  </div>
</template>

<script setup>
import { ref, computed, onMounted } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { marked } from 'marked'
import { ElMessage } from 'element-plus'
import { getArticle, createArticle, updateArticle } from '../api/articles'
import { getTree } from '../api/categories'

const route = useRoute()
const router = useRouter()
const isEdit = computed(() => !!route.params.id)

const form = ref({ title: '', slug: '', summary: '', body: '', coverImage: '', categoryId: null })
const categories = ref([])

const previewHtml = computed(() => form.value.body ? marked.parse(form.value.body) : '<p style="color:#999">預覽區</p>')

const autoSlug = () => {
  if (!isEdit.value)
    form.value.slug = form.value.title.toLowerCase().replace(/\s+/g, '-').replace(/[^\w-]/g, '')
}

const flattenTree = (nodes) => {
  const result = []
  const traverse = (n, prefix = '') => n.forEach(c => { result.push({ id: c.id, name: prefix + c.name }); traverse(c.children || [], '　' + prefix) })
  traverse(nodes)
  return result
}

onMounted(async () => {
  const treeRes = await getTree()
  categories.value = flattenTree(treeRes.data)
  if (isEdit.value) {
    const res = await getArticle(route.params.id)
    Object.assign(form.value, res.data)
  }
})

const handleSave = async () => {
  try {
    if (isEdit.value) await updateArticle(route.params.id, form.value)
    else await createArticle(form.value)
    ElMessage.success('儲存成功')
    router.push('/articles')
  } catch (e) { ElMessage.error(e.response?.data?.error || '儲存失敗') }
}
</script>
