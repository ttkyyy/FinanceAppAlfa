<template>
  <div>
    <h1>Учет личных финансов</h1>
    <div class="cards">
      <router-link to="/categories" class="card">
        <h3>Категории</h3>
        <p>Управление категориями расходов</p>
      </router-link>
      <router-link to="/expense-items" class="card">
        <h3>Статьи расходов</h3>
        <p>Управление статьями расходов</p>
      </router-link>
      <router-link to="/transactions" class="card">
        <h3>Транзакции</h3>
        <p>Все операции и фильтры</p>
      </router-link>
      <router-link to="/daily-summary" class="card">
        <h3>Дневной отчет</h3>
        <p>Сводка и стикер дня</p>
      </router-link>
    </div>
  </div>
</template>

<style scoped>
.cards { display: grid; grid-template-columns: repeat(auto-fill, minmax(220px, 1fr)); gap: 16px; }
.card { display: block; padding: 24px; background: #fafafa; border-radius: 10px; text-decoration: none; color: #333; border: 1px solid #eee; transition: .2s; }
.card:hover { border-color: #1976d2; background: #e3f2fd; transform: translateY(-2px); }
.card h3 { margin-bottom: 8px; font-size: 1.1rem; }
.card p { color: #666; font-size: .85rem; }
</style>