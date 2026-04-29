<template>
  <div style="padding: 24px">
    <div style="display:flex; justify-content:space-between; align-items:center; margin-bottom:16px">
      <h2>分類管理</h2>
      <el-button type="primary" @click="openDrawer(null)">新增分類</el-button>
    </div>

    <el-tree :data="treeData" :props="{ label: 'name', children: 'children' }" node-key="id" default-expand-all>
      <template #default="{ node, data }">
        <span style="flex:1">{{ data.name }} <el-tag size="small" type="info">{{ data.slug }}</el-tag></span>
        <span>
          <el-button size="small" @click.stop="openDrawer(data)">編輯</el-button>
          <el-button size="small" type="danger" @click.stop="handleDelete(data)">刪除</el-button>
        </span>
      </template>
    </el-tree>

    <el-drawer v-model="drawerVisible" :title="form.id ? '編輯分類' : '新增分類'" size="400px">
      <el-form :model="form" label-width="80px">
        <el-form-item label="名稱">
          <el-input v-model="form.name" @input="autoSlug" />
        </el-form-item>
        <el-form-item label="Slug">
          <el-input v-model="form.slug" />
        </el-form-item>
        <el-form-item label="父分類">
          <el-select v-model="form.parentId" clearable placeholder="頂層分類">
            <el-option v-for="c in flatCategories" :key="c.id" :label="c.name" :value="c.id" />
          </el-select>
        </el-form-item>
        <el-form-item label="排序">
          <el-input-number v-model="form.sortOrder" :min="0" />
        </el-form-item>
        <el-form-item>
          <el-button type="primary" @click="handleSave">儲存</el-button>
        </el-form-item>
      </el-form>
    </el-drawer>
  </div>
</template>

<script setup>
import { ref, computed, onMounted } from 'vue'
import { ElMessage, ElMessageBox } from 'element-plus'
import { getTree, createCategory, updateCategory, deleteCategory } from '../api/categories'

const treeData = ref([])
const drawerVisible = ref(false)
const form = ref({ id: null, name: '', slug: '', parentId: null, sortOrder: 0 })

const flatCategories = computed(() => {
  const flat = []
  const traverse = (nodes) => nodes.forEach(n => { flat.push(n); traverse(n.children || []) })
  traverse(treeData.value)
  return flat
})

const load = async () => { const res = await getTree(); treeData.value = res.data }
onMounted(load)

const autoSlug = () => { form.value.slug = form.value.name.toLowerCase().replace(/\s+/g, '-').replace(/[^\w-]/g, '') }

const openDrawer = (data) => {
  form.value = data ? { id: data.id, name: data.name, slug: data.slug, parentId: data.parentId, sortOrder: data.sortOrder }
                    : { id: null, name: '', slug: '', parentId: null, sortOrder: 0 }
  drawerVisible.value = true
}

const handleSave = async () => {
  try {
    if (form.value.id) await updateCategory(form.value.id, form.value)
    else await createCategory(form.value)
    drawerVisible.value = false
    ElMessage.success('儲存成功')
    await load()
  } catch (e) { ElMessage.error(e.response?.data?.error || '儲存失敗') }
}

const handleDelete = async (data) => {
  await ElMessageBox.confirm(`確定刪除「${data.name}」？`)
  try { await deleteCategory(data.id); ElMessage.success('刪除成功'); await load() }
  catch (e) { ElMessage.error(e.response?.data?.error || '刪除失敗') }
}
</script>
