import { createRouter, createWebHistory } from 'vue-router'

const routes = [
  { path: '/', redirect: '/categories' },
  { path: '/categories', component: () => import('../views/CategoryManage.vue') },
  { path: '/articles', component: () => import('../views/ArticleList.vue') },
  { path: '/articles/new', component: () => import('../views/ArticleEditor.vue') },
  { path: '/articles/:id/edit', component: () => import('../views/ArticleEditor.vue') },
]

export default createRouter({ history: createWebHistory('/admin/'), routes })
