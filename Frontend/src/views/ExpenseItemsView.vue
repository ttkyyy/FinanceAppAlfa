<template>
  <div>
    <div class="flex mb-4">
      <h1>Статьи расходов</h1>
      <button class="btn btn-success" @click="showForm = true">+ Добавить</button>
    </div>

    <div v-if="error" class="alert alert-error">{{ error }}</div>
    <div v-if="success" class="alert alert-success">{{ success }}</div>

    <div v-if="showForm" class="form-card">
      <h3>{{ editing ? 'Редактировать' : 'Новая статья' }}</h3>
      <div class="form-group">
        <label>Название</label>
        <input v-model="form.name" class="form-control" placeholder="Например: Обед в столовой" />
      </div>
      <div class="form-group">
        <label>Категория</label>
        <select v-model.number="form.categoryId" class="form-control">
          <option value="">-- Выберите категорию --</option>
          <option v-for="c in categories" :key="c.id" :value="c.id">{{ c.name }}</option>
        </select>
      </div>
      <div class="form-group">
        <label>
          <input type="checkbox" v-model="form.isActive" /> Активная
        </label>
      </div>
      <div class="flex">
        <button class="btn btn-primary" @click="save">{{ editing ? 'Сохранить' : 'Создать' }}</button>
        <button class="btn btn-warning" @click="cancelForm">Отмена</button>
      </div>
    </div>

    <table v-if="items.length">
      <thead>
        <tr>
          <th>ID</th>
          <th>Название</th>
          <th>Категория</th>
          <th>Статус</th>
          <th>Действия</th>
        </tr>
      </thead>
      <tbody>
        <tr v-for="i in items" :key="i.id">
          <td>{{ i.id }}</td>
          <td>{{ i.name }}</td>
          <td>{{ i.category?.name || '—' }}</td>
          <td><span class="badge" :class="i.isActive ? 'badge-green' : 'badge-red'">{{ i.isActive ? 'Активна' : 'Неактивна' }}</span></td>
          <td>
            <button class="btn btn-primary btn-sm" @click="edit(i)">Изменить</button>
            <button class="btn btn-danger btn-sm" @click="remove(i.id)">Удалить</button>
          </td>
        </tr>
      </tbody>
    </table>
    <p v-else class="text-muted">Нет статей расходов.</p>
  </div>
</template>

<script setup>
import { ref, onMounted } from 'vue'
import { getExpenseItems, createExpenseItem, updateExpenseItem, deleteExpenseItem } from '../api/expenseItems'
import { getCategories } from '../api/categories'

const items = ref([])
const categories = ref([])
const showForm = ref(false)
const editing = ref(null)
const error = ref('')
const success = ref('')
const form = ref({ name: '', categoryId: '', isActive: true })

async function load() {
  try {
    const [ir, cr] = await Promise.all([getExpenseItems(), getCategories()])
    items.value = ir.data
    categories.value = cr.data
  } catch (e) { error.value = e.message }
}

function edit(i) {
  editing.value = i.id
  form.value = { name: i.name, categoryId: i.categoryId, isActive: i.isActive }
  showForm.value = true
}

function cancelForm() {
  showForm.value = false
  editing.value = null
  form.value = { name: '', categoryId: '', isActive: true }
  error.value = ''
}

async function save() {
  error.value = ''; success.value = ''
  if (!form.value.name.trim()) { error.value = 'Название обязательно'; return }
  if (!form.value.categoryId) { error.value = 'Выберите категорию'; return }
  try {
    if (editing.value) {
      await updateExpenseItem(editing.value, form.value)
      success.value = 'Статья обновлена'
    } else {
      await createExpenseItem(form.value)
      success.value = 'Статья создана'
    }
    cancelForm()
    await load()
  } catch (e) { error.value = e.message }
}

async function remove(id) {
  if (!confirm('Удалить статью?')) return
  error.value = ''; success.value = ''
  try {
    await deleteExpenseItem(id)
    success.value = 'Статья удалена'
    await load()
  } catch (e) { error.value = e.message }
}

onMounted(load)
</script>

<style scoped>
.form-card { background: #f9f9f9; padding: 20px; border-radius: 10px; margin-bottom: 20px; border: 1px solid #e0e0e0; }
.form-card h3 { margin-bottom: 16px; }
input[type="checkbox"] { margin-right: 6px; }
</style>