import { createRouter, createWebHistory } from 'vue-router'

const routes = [
  { path: '/', redirect: '/categories' },
  { path: '/categories', component: () => import('../views/CategoryManage.vue') },
  { path: '/articles', component: () => import('../views/ArticleList.vue') },
  { path: '/articles/new', component: () => import('../views/ArticleEditor.vue') },
  { path: '/articles/:id/edit', component: () => import('../views/ArticleEditor.vue') },
  { path: '/products', component: () => import('../views/ProductList.vue') },
  { path: '/products/new', component: () => import('../views/ProductEditor.vue') },
  { path: '/products/:id/edit', component: () => import('../views/ProductEditor.vue') },
  { path: '/orders', component: () => import('../views/OrderList.vue') },
]

export default createRouter({ history: createWebHistory('/admin/'), routes })
