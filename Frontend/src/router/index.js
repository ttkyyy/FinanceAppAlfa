import { createRouter, createWebHistory } from 'vue-router'

const routes = [
  { path: '/', name: 'Home', component: () => import('../views/HomeView.vue') },
  { path: '/categories', name: 'Categories', component: () => import('../views/CategoriesView.vue') },
  { path: '/expense-items', name: 'ExpenseItems', component: () => import('../views/ExpenseItemsView.vue') },
  { path: '/transactions', name: 'Transactions', component: () => import('../views/TransactionsView.vue') },
  { path: '/daily-summary', name: 'DailySummary', component: () => import('../views/DailySummaryView.vue') },
]

export default createRouter({
  history: createWebHistory(),
  routes
})