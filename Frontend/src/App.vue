<template>
  <div class="app">
    <nav class="nav">
      <router-link to="/" class="nav-link">Главная</router-link>
      <router-link to="/categories" class="nav-link">Категории</router-link>
      <router-link to="/expense-items" class="nav-link">Статьи</router-link>
      <router-link to="/transactions" class="nav-link">Транзакции</router-link>
      <router-link to="/daily-summary" class="nav-link">Дневной отчет</router-link>
    </nav>
    <main class="main">
      <router-view />
    </main>
  </div>
</template>

<style>
* { margin: 0; padding: 0; box-sizing: border-box; }
body { font-family: -apple-system, BlinkMacSystemFont, 'Segoe UI', sans-serif; background: #f5f5f5; color: #333; }
.app { max-width: 1100px; margin: 0 auto; padding: 20px; }
.nav { display: flex; gap: 8px; margin-bottom: 24px; flex-wrap: wrap; }
.nav-link { padding: 10px 18px; background: #fff; border-radius: 8px; text-decoration: none; color: #333; font-weight: 500; box-shadow: 0 1px 3px rgba(0,0,0,.1); transition: .2s; }
.nav-link:hover { background: #e3f2fd; }
.nav-link.router-link-active { background: #1976d2; color: #fff; }
.main { background: #fff; border-radius: 12px; padding: 24px; box-shadow: 0 2px 8px rgba(0,0,0,.08); }
h1 { font-size: 1.5rem; margin-bottom: 20px; }
table { width: 100%; border-collapse: collapse; }
th, td { padding: 10px 12px; text-align: left; border-bottom: 1px solid #eee; }
th { background: #fafafa; font-weight: 600; }
.btn { padding: 8px 16px; border: none; border-radius: 6px; cursor: pointer; font-size: .875rem; transition: .2s; }
.btn-primary { background: #1976d2; color: #fff; }
.btn-primary:hover { background: #1565c0; }
.btn-danger { background: #d32f2f; color: #fff; }
.btn-danger:hover { background: #b71c1c; }
.btn-success { background: #388e3c; color: #fff; }
.btn-success:hover { background: #2e7d32; }
.btn-warning { background: #f57c00; color: #fff; }
.btn-warning:hover { background: #e65100; }
.btn-sm { padding: 5px 10px; font-size: .8rem; }
.form-group { margin-bottom: 16px; }
.form-group label { display: block; margin-bottom: 4px; font-weight: 500; font-size: .875rem; }
.form-control { width: 100%; padding: 8px 12px; border: 1px solid #ddd; border-radius: 6px; font-size: .875rem; }
.form-control:focus { outline: none; border-color: #1976d2; }
select.form-control { appearance: auto; }
.flex { display: flex; gap: 12px; align-items: center; flex-wrap: wrap; }
.mb-4 { margin-bottom: 16px; }
.mt-4 { margin-top: 16px; }
.alert { padding: 12px 16px; border-radius: 8px; margin-bottom: 16px; font-size: .875rem; }
.alert-error { background: #ffebee; color: #c62828; border: 1px solid #ef9a9a; }
.alert-success { background: #e8f5e9; color: #2e7d32; border: 1px solid #a5d6a7; }
.badge { display: inline-block; padding: 3px 10px; border-radius: 12px; font-size: .75rem; font-weight: 600; }
.badge-green { background: #e8f5e9; color: #2e7d32; }
.badge-yellow { background: #fff8e1; color: #f57f17; }
.badge-red { background: #ffebee; color: #c62828; }
.text-muted { color: #888; font-size: .8rem; }
</style>