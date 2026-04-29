<template>
  <div style="padding:24px">
    <div style="display:flex;justify-content:space-between;align-items:center;margin-bottom:16px">
      <h2>商品管理</h2>
      <el-button type="primary" @click="$router.push('/products/new')">新增商品</el-button>
    </div>
    <el-table :data="products" stripe border>
      <el-table-column label="主圖" width="80">
        <template #default="{ row }">
          <img v-if="row.mainImage" :src="row.mainImage" style="width:50px;height:50px;object-fit:cover;border-radius:4px" />
          <span v-else style="color:#999">無圖</span>
        </template>
      </el-table-column>
      <el-table-column prop="name" label="商品名稱" />
      <el-table-column prop="price" label="價格" width="100">
        <template #default="{ row }">NT$ {{ row.price }}</template>
      </el-table-column>
      <el-table-column prop="stock" label="庫存" width="80" />
      <el-table-column label="狀態" width="100">
        <template #default="{ row }">
          <el-switch :model-value="row.isActive" @change="handleToggle(row)" />
        </template>
      </el-table-column>
      <el-table-column label="操作" width="160">
        <template #default="{ row }">
          <el-button size="small" @click="$router.push(`/products/${row.id}/edit`)">編輯</el-button>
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
import { getProducts, toggleProduct, deleteProduct } from '../api/products'

const products = ref([])
const total = ref(0)
const page = ref(1)
const pageSize = 20

const load = async () => {
  const res = await getProducts(page.value, pageSize)
  products.value = res.data.items
  total.value = res.data.totalCount
}
onMounted(load)

const handleToggle = async (row) => {
  await toggleProduct(row.id)
  ElMessage.success(row.isActive ? '已下架' : '已上架')
  await load()
}

const handleDelete = async (row) => {
  await ElMessageBox.confirm(`確定刪除「${row.name}」？（商品將轉為下架）`)
  await deleteProduct(row.id)
  ElMessage.success('已刪除（下架）')
  await load()
}
</script>
