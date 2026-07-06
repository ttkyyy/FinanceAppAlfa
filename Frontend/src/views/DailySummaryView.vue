<template>
  <div>
    <h1>Дневной отчет</h1>

    <div class="flex mb-4">
      <label style="font-weight:500">Выберите дату:</label>
      <input v-model="date" type="date" class="form-control" style="width:auto" @change="load" />
    </div>

    <div v-if="error" class="alert alert-error">{{ error }}</div>

    <div v-if="summary" class="summary-card" :class="'summary-' + summary.stickerColor">
      <div class="sticker" :class="'sticker-' + summary.stickerColor">
        {{ stickerLabel }}
      </div>
      <div class="summary-info">
        <p class="summary-date">{{ formatDate(summary.date) }}</p>
        <p class="summary-amount">{{ Number(summary.totalAmount).toLocaleString() }} руб</p>
        <p class="summary-desc">{{ stickerDescription }}</p>
      </div>
    </div>
    <p v-else-if="!error" class="text-muted">Выберите дату для просмотра отчета.</p>
  </div>
</template>

<script setup>
import { ref, computed } from 'vue'
import { getDailySummary } from '../api/transactions'

const date = ref(new Date().toISOString().slice(0, 10))
const summary = ref(null)
const error = ref('')

function formatDate(d) {
  if (!d) return ''
  const dt = new Date(d)
  return dt.toLocaleDateString('ru-RU', { weekday: 'long', year: 'numeric', month: 'long', day: 'numeric' })
}

const stickerLabel = computed(() => {
  if (!summary.value) return ''
  const map = { green: 'Экономно', yellow: 'Нормально', red: 'Затратно' }
  return map[summary.value.stickerColor] || ''
})

const stickerDescription = computed(() => {
  if (!summary.value) return ''
  const map = {
    green: 'День прошел экономно — траты менее 500 руб',
    yellow: 'Траты в пределах обычного — от 500 до 2 000 руб',
    red: 'День был затратным — более 2 000 руб'
  }
  return map[summary.value.stickerColor] || ''
})

async function load() {
  error.value = ''
  summary.value = null
  if (!date.value) return
  try {
    const r = await getDailySummary(date.value)
    summary.value = r.data
  } catch (e) { error.value = e.message }
}

load()
</script>

<style scoped>
.summary-card { display: flex; align-items: center; gap: 24px; padding: 32px; border-radius: 16px; background: #fafafa; border: 2px solid #eee; }
.summary-green { border-color: #a5d6a7; background: #f1f8e9; }
.summary-yellow { border-color: #ffe082; background: #fff8e1; }
.summary-red { border-color: #ef9a9a; background: #ffebee; }
.sticker { width: 100px; height: 100px; border-radius: 50%; display: flex; align-items: center; justify-content: center; font-weight: 700; font-size: .85rem; text-transform: uppercase; color: #fff; flex-shrink: 0; }
.sticker-green { background: #4caf50; }
.sticker-yellow { background: #ffc107; color: #333; }
.sticker-red { background: #f44336; }
.summary-info { flex: 1; }
.summary-date { font-size: 1.1rem; font-weight: 600; margin-bottom: 4px; text-transform: capitalize; }
.summary-amount { font-size: 2rem; font-weight: 700; margin-bottom: 4px; }
.summary-desc { color: #666; font-size: .9rem; }
</style>