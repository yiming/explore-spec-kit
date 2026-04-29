<template>
  <div style="padding:24px">
    <div style="display:flex;justify-content:space-between;align-items:center;margin-bottom:16px">
      <h2>訂單管理</h2>
      <el-select v-model="statusFilter" clearable placeholder="篩選狀態" style="width:150px" @change="load">
        <el-option v-for="s in statuses" :key="s" :label="s" :value="s" />
      </el-select>
    </div>

    <el-table :data="orders" stripe border>
      <el-table-column prop="id" label="訂單編號" width="100">
        <template #default="{ row }">#{{ row.id }}</template>
      </el-table-column>
      <el-table-column label="狀態" width="120">
        <template #default="{ row }">
          <el-tag :type="tagType(row.status)">{{ row.status }}</el-tag>
        </template>
      </el-table-column>
      <el-table-column prop="totalAmount" label="金額" width="120">
        <template #default="{ row }">NT$ {{ row.totalAmount?.toLocaleString() }}</template>
      </el-table-column>
      <el-table-column prop="createdAt" label="建立時間" width="160">
        <template #default="{ row }">{{ row.createdAt?.slice(0, 16).replace('T', ' ') }}</template>
      </el-table-column>
      <el-table-column label="更新狀態" width="200">
        <template #default="{ row }">
          <el-select :model-value="row.status" size="small" @change="(v) => handleUpdateStatus(row, v)">
            <el-option v-for="s in nextStatuses(row.status)" :key="s" :label="s" :value="s" />
          </el-select>
        </template>
      </el-table-column>
    </el-table>

    <el-pagination style="margin-top:16px" :total="total" :page-size="pageSize" v-model:current-page="page" @current-change="load" />
  </div>
</template>

<script setup>
import { ref, onMounted } from 'vue'
import { ElMessage } from 'element-plus'
import { getOrders, updateOrderStatus } from '../api/orders'

const orders = ref([])
const total = ref(0)
const page = ref(1)
const pageSize = 20
const statusFilter = ref('')
const statuses = ['Pending', 'Paid', 'Shipped', 'Done', 'Cancelled']

const transitions = {
  Pending: ['Paid', 'Cancelled'],
  Paid: ['Shipped', 'Cancelled'],
  Shipped: ['Done'],
  Done: [], Cancelled: []
}
const nextStatuses = (s) => transitions[s] || []

const tagType = (s) => ({ Pending: 'warning', Paid: 'primary', Shipped: 'info', Done: 'success', Cancelled: 'danger' }[s] || '')

const load = async () => {
  const res = await getOrders(page.value, pageSize, statusFilter.value)
  orders.value = res.data.items
  total.value = res.data.totalCount
}
onMounted(load)

const handleUpdateStatus = async (row, newStatus) => {
  try {
    await updateOrderStatus(row.id, newStatus)
    ElMessage.success(`訂單 #${row.id} 狀態更新為 ${newStatus}`)
    await load()
  } catch (e) { ElMessage.error(e.response?.data?.error || '更新失敗') }
}
</script>
