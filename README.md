# FinanceApp — Учет личных финансов

ASP.NET Web API (net10.0) + Vue.js 3 (Vite) + SQL Server + EF Core.

---

## Требования

- .NET SDK 10.0+
- SQL Server (LocalDB или полноценный экземпляр)
- Node.js 18+

---

## Запуск (локально)

### 1. Клонировать репозиторий

```bash
git clone https://github.com/ttkyyy/FinanceAppAlfa.git
cd FinanceAppAlfa
```

### 2. Настроить подключение к БД

Отредактируйте `appsettings.json` — укажите свой SQL Server в `DefaultConnection`.

### 3. Применить миграции и запустить backend

```bash
dotnet ef database update
dotnet run
```

Swagger UI будет доступен по адресу: `http://localhost:5073/swagger`

### 4. Запустить frontend

```bash
cd Frontend
npm install
npm run dev
```

Фронтенд будет доступен по адресу: `http://localhost:5173`

---

## Структура проекта

```
FinanceApp/
├── Controllers/          # API-контроллеры
├── Models/               # Entity-модели
├── Data/                 # DbContext + миграции
├── Frontend/             # Vue.js приложение
│   └── src/
│       ├── api/          # HTTP-клиенты (axios)
│       ├── views/        # Страницы
│       └── router/       # Vue Router
└── Program.cs            # Точка входа
```

## API Endpoints

| Метод   | URL                                    | Описание                   |
|---------|----------------------------------------|----------------------------|
| GET     | `/api/categories`                      | Все категории              |
| POST    | `/api/categories`                      | Создать категорию          |
| PUT     | `/api/categories/{id}`                 | Обновить категорию         |
| DELETE  | `/api/categories/{id}`                 | Удалить категорию          |
| GET     | `/api/expenseitems?categoryId={id}`    | Статьи расходов            |
| POST    | `/api/expenseitems`                    | Создать статью             |
| PUT     | `/api/expenseitems/{id}`               | Обновить статью            |
| DELETE  | `/api/expenseitems/{id}`               | Удалить статью             |
| GET     | `/api/transactions`                    | Все транзакции             |
| POST    | `/api/transactions`                    | Создать транзакцию         |
| PUT     | `/api/transactions/{id}`               | Обновить транзакцию        |
| DELETE  | `/api/transactions/{id}`               | Удалить транзакцию         |
| GET     | `/api/transactions/daily-summary`      | Дневной отчет со стикером  |

## Особенности

- Дневной лимит расходов: 1 000 000 ₽ в день
- Стикер дневного отчета: **зеленый** (< 500 ₽), **желтый** (500–2000 ₽), **красный** (> 2000 ₽)
- Неактивные статьи расходов не участвуют в отчетах
