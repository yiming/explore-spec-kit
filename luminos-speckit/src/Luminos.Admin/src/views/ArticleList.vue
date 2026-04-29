<template>
  <div style="padding: 24px">
    <div style="display:flex; justify-content:space-between; align-items:center; margin-bottom:16px">
      <h2>文章管理</h2>
      <el-button type="primary" @click="$router.push('/articles/new')">新增文章</el-button>
    </div>

    <el-table :data="articles" stripe border>
      <el-table-column prop="title" label="標題" />
      <el-table-column prop="slug" label="Slug" width="200" />
      <el-table-column label="狀態" width="100">
        <template #default="{ row }">
          <el-tag :type="row.isPublished ? 'success' : 'info'">
            {{ row.isPublished ? '已發布' : '草稿' }}
          </el-tag>
        </template>
      </el-table-column>
      <el-table-column prop="publishedAt" label="發布時間" width="160">
        <template #default="{ row }">{{ row.publishedAt ? row.publishedAt.slice(0, 16).replace('T', ' ') : '-' }}</template>
      </el-table-column>
      <el-table-column label="操作" width="220">
        <template #default="{ row }">
          <el-button size="small" @click="$router.push(`/articles/${row.id}/edit`)">編輯</el-button>
          <el-button size="small" :type="row.isPublished ? 'warning' : 'success'" @click="handleToggle(row)">
            {{ row.isPublished ? '取消發布' : '發布' }}
          </el-button>
          <el-button size="small" type="danger" @click="handleDelete(row)">刪除</el-button>
        </template>
      </el-table-column>
    </el-table>

    <el-pagination style="margin-top:16px" :total="total" :page-size="pageSize" v-model:current-page="page" @current-change="load" />
  </div>
</template>

<script setup>
import { ref, onMounted } from 'vue'
import { ElMessage, ElMessageBox } from 'element-plus'
import { getArticles, togglePublish, deleteArticle } from '../api/articles'

const articles = ref([])
const total = ref(0)
const page = ref(1)
const pageSize = 20

const load = async () => {
  const res = await getArticles(page.value, pageSize)
  articles.value = res.data.items
  total.value = res.data.totalCount
}
onMounted(load)

const handleToggle = async (row) => {
  await togglePublish(row.id, !row.isPublished)
  ElMessage.success(row.isPublished ? '已取消發布' : '已發布')
  await load()
}

const handleDelete = async (row) => {
  await ElMessageBox.confirm(`確定刪除「${row.title}」？`)
  await deleteArticle(row.id)
  ElMessage.success('刪除成功')
  await load()
}
</script>
