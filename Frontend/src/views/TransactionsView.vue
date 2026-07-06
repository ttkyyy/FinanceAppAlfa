<template>
  <div>
    <div class="flex mb-4">
      <h1>Транзакции</h1>
      <button class="btn btn-success" @click="showForm = true">+ Новая транзакция</button>
    </div>

    <div class="filters mb-4">
      <button class="btn btn-sm" :class="filter === 'all' ? 'btn-primary' : ''" @click="filter = 'all'; load()">Все</button>
      <button class="btn btn-sm" :class="filter === 'date' ? 'btn-primary' : ''" @click="filter = 'date'">За день</button>
      <button class="btn btn-sm" :class="filter === 'month' ? 'btn-primary' : ''" @click="filter = 'month'">За месяц</button>
      <input v-if="filter === 'date'" v-model="dateVal" type="date" class="form-control" style="width:auto" @change="load" />
      <template v-if="filter === 'month'">
        <input v-model.number="monthYear" type="number" class="form-control" style="width:80px" placeholder="Год" @change="load" />
        <select v-model.number="monthVal" class="form-control" style="width:auto" @change="load">
          <option v-for="(m, i) in months" :key="i" :value="i + 1">{{ m }}</option>
        </select>
      </template>
    </div>

    <div v-if="error" class="alert alert-error">{{ error }}</div>
    <div v-if="success" class="alert alert-success">{{ success }}</div>

    <div v-if="showForm" class="form-card">
      <h3>Новая транзакция</h3>
      <div class="form-group">
        <label>Дата</label>
        <input v-model="form.transactionDate" type="date" class="form-control" />
      </div>
      <div class="form-group">
        <label>Сумма (руб)</label>
        <input v-model.number="form.amount" type="number" class="form-control" min="0.01" step="0.01" />
      </div>
      <div class="form-group">
        <label>Статья расхода</label>
        <select v-model.number="form.expenseItemId" class="form-control">
          <option value="">-- Выберите статью --</option>
          <option v-for="i in activeItems" :key="i.id" :value="i.id">{{ i.name }} ({{ i.category?.name }})</option>
        </select>
      </div>
      <div class="form-group">
        <label>Комментарий</label>
        <input v-model="form.comment" class="form-control" placeholder="Например: Купил продукты на неделю" maxlength="500" />
      </div>
      <div class="flex">
        <button class="btn btn-primary" @click="save">Создать</button>
        <button class="btn btn-warning" @click="cancelForm">Отмена</button>
      </div>
    </div>

    <table v-if="transactions.length">
      <thead>
        <tr>
          <th>ID</th>
          <th>Дата</th>
          <th>Сумма</th>
          <th>Статья</th>
          <th>Категория</th>
          <th>Комментарий</th>
          <th>Действия</th>
        </tr>
      </thead>
      <tbody>
        <tr v-for="t in transactions" :key="t.id">
          <td>{{ t.id }}</td>
          <td>{{ formatDate(t.transactionDate) }}</td>
          <td>{{ Number(t.amount).toLocaleString() }} руб</td>
          <td>{{ t.expenseItem?.name || '—' }}</td>
          <td>{{ t.expenseItem?.category?.name || '—' }}</td>
          <td>{{ t.comment || '—' }}</td>
          <td>
            <button class="btn btn-danger btn-sm" @click="remove(t.id)">Удалить</button>
          </td>
        </tr>
      </tbody>
    </table>
    <p v-else class="text-muted">Нет транзакций.</p>
  </div>
</template>

<script setup>
import { ref, computed, onMounted } from 'vue'
import { getTransactions, getTransactionsByDate, getTransactionsByMonth, createTransaction, deleteTransaction } from '../api/transactions'
import { getExpenseItems } from '../api/expenseItems'

const transactions = ref([])
const allItems = ref([])
const showForm = ref(false)
const error = ref('')
const success = ref('')
const filter = ref('all')
const dateVal = ref(new Date().toISOString().slice(0, 10))
const monthYear = ref(new Date().getFullYear())
const monthVal = ref(new Date().getMonth() + 1)
const months = ['Янв','Фев','Мар','Апр','Май','Июн','Июл','Авг','Сен','Окт','Ноя','Дек']

const form = ref({ transactionDate: new Date().toISOString().slice(0, 10), amount: '', expenseItemId: '', comment: '' })

const activeItems = computed(() => allItems.value.filter(i => i.isActive))

function formatDate(d) {
  if (!d) return ''
  const dt = new Date(d)
  return dt.toLocaleDateString('ru-RU')
}

async function load() {
  error.value = ''
  try {
    const itemsRes = await getExpenseItems()
    allItems.value = itemsRes.data
  } catch (e) { error.value = e.message }

  try {
    let r
    if (filter.value === 'date') {
      r = await getTransactionsByDate(dateVal.value)
    } else if (filter.value === 'month') {
      r = await getTransactionsByMonth(monthYear.value, monthVal.value)
    } else {
      r = await getTransactions()
    }
    transactions.value = r.data
    if (Array.isArray(transactions.value) && transactions.value.length === 0) {
    } else if (!Array.isArray(transactions.value)) {
      transactions.value = []
    }
  } catch (e) { error.value = e.message }
}

function cancelForm() {
  showForm.value = false
  form.value = { transactionDate: new Date().toISOString().slice(0, 10), amount: '', expenseItemId: '', comment: '' }
  error.value = ''
}

async function save() {
  error.value = ''; success.value = ''
  if (!form.value.amount || form.value.amount <= 0) { error.value = 'Сумма должна быть положительным числом'; return }
  if (!form.value.expenseItemId) { error.value = 'Выберите статью расхода'; return }
  try {
    const payload = {
      transactionDate: form.value.transactionDate,
      amount: Number(form.value.amount),
      expenseItemId: form.value.expenseItemId,
      comment: form.value.comment || ''
    }
    await createTransaction(payload)
    success.value = 'Транзакция создана'
    cancelForm()
    await load()
  } catch (e) { error.value = e.message }
}

async function remove(id) {
  if (!confirm('Удалить транзакцию?')) return
  error.value = ''; success.value = ''
  try {
    await deleteTransaction(id)
    success.value = 'Транзакция удалена'
    await load()
  } catch (e) { error.value = e.message }
}

onMounted(load)
</script>

<style scoped>
.form-card { background: #f9f9f9; padding: 20px; border-radius: 10px; margin-bottom: 20px; border: 1px solid #e0e0e0; }
.form-card h3 { margin-bottom: 16px; }
.filters { display: flex; gap: 8px; align-items: center; flex-wrap: wrap; }
</style>