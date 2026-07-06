<template>
  <div>
    <div class="flex mb-4">
      <h1>Категории расходов</h1>
      <button class="btn btn-success" @click="showForm = true">+ Добавить</button>
    </div>

    <div v-if="error" class="alert alert-error">{{ error }}</div>
    <div v-if="success" class="alert alert-success">{{ success }}</div>

    <div v-if="showForm" class="form-card">
      <h3>{{ editing ? 'Редактировать' : 'Новая категория' }}</h3>
      <div class="form-group">
        <label>Название</label>
        <input v-model="form.name" class="form-control" placeholder="Например: Продукты" />
      </div>
      <div class="form-group">
        <label>Месячный бюджет (руб)</label>
        <input v-model.number="form.monthlyBudget" type="number" class="form-control" min="0" />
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

    <table v-if="categories.length">
      <thead>
        <tr>
          <th>ID</th>
          <th>Название</th>
          <th>Бюджет</th>
          <th>Статус</th>
          <th>Действия</th>
        </tr>
      </thead>
      <tbody>
        <tr v-for="c in categories" :key="c.id">
          <td>{{ c.id }}</td>
          <td>{{ c.name }}</td>
          <td>{{ Number(c.monthlyBudget).toLocaleString() }} руб</td>
          <td><span class="badge" :class="c.isActive ? 'badge-green' : 'badge-red'">{{ c.isActive ? 'Активна' : 'Неактивна' }}</span></td>
          <td>
            <button class="btn btn-primary btn-sm" @click="edit(c)">Изменить</button>
            <button class="btn btn-danger btn-sm" @click="remove(c.id)">Удалить</button>
          </td>
        </tr>
      </tbody>
    </table>
    <p v-else class="text-muted">Нет категорий. Создайте первую!</p>
  </div>
</template>

<script setup>
import { ref, onMounted } from 'vue'
import { getCategories, createCategory, updateCategory, deleteCategory } from '../api/categories'

const categories = ref([])
const showForm = ref(false)
const editing = ref(null)
const error = ref('')
const success = ref('')
const form = ref({ name: '', monthlyBudget: 0, isActive: true })

async function load() {
  try {
    const r = await getCategories()
    categories.value = r.data
  } catch (e) { error.value = e.message }
}

function edit(c) {
  editing.value = c.id
  form.value = { name: c.name, monthlyBudget: c.monthlyBudget, isActive: c.isActive }
  showForm.value = true
}

function cancelForm() {
  showForm.value = false
  editing.value = null
  form.value = { name: '', monthlyBudget: 0, isActive: true }
  error.value = ''
}

async function save() {
  error.value = ''; success.value = ''
  if (!form.value.name.trim()) { error.value = 'Название обязательно'; return }
  try {
    if (editing.value) {
      await updateCategory(editing.value, form.value)
      success.value = 'Категория обновлена'
    } else {
      await createCategory(form.value)
      success.value = 'Категория создана'
    }
    cancelForm()
    await load()
  } catch (e) { error.value = e.message }
}

async function remove(id) {
  if (!confirm('Удалить категорию?')) return
  error.value = ''; success.value = ''
  try {
    await deleteCategory(id)
    success.value = 'Категория удалена'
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