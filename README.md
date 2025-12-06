# Subma

Полнофункциональное веб-приложение для управления подписками, пиццериями, приложениями и счетами.

## Структура проекта

- **subma/** - Backend (ASP.NET Core 8.0 Web API)
- **subma-client/** - Frontend (React + TypeScript + Vite)

## Архитектура

Проект следует принципам **Clean Architecture** с разделением на слои:

- **Domain/Models** - Модели домена (сущности)
- **Data** - Слой доступа к данным (DbContext, репозитории)
- **Services** - Бизнес-логика (сервисы)
- **Controllers** - API контроллеры (RESTful endpoints)

## Структура базы данных

### Основные сущности:

- **Users** - Пользователи системы
- **Places** - Пиццерии
- **Applications** - Приложения
- **Subscriptions** - Подписки пользователей на приложения
- **SubscriptionItems** - Состав подписки (связь подписки с пиццериями)
- **History** - История мест
- **Invoices** - Счета
- **InvoiceItems** - Состав счета

## Настройка проекта

### 1. Установка зависимостей

Проект использует следующие NuGet пакеты:
- Entity Framework Core 8.0
- Npgsql.EntityFrameworkCore.PostgreSQL (PostgreSQL провайдер)
- Swashbuckle (Swagger)

### 2. Настройка строки подключения

Отредактируйте файл `appsettings.json` и укажите строку подключения к вашей базе данных PostgreSQL:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=SubmaDb;Username=postgres;Password=postgres"
  }
}
```

**Параметры строки подключения:**
- `Host` - адрес сервера PostgreSQL (по умолчанию localhost)
- `Port` - порт PostgreSQL (по умолчанию 5432)
- `Database` - имя базы данных
- `Username` - имя пользователя
- `Password` - пароль пользователя

**Пример для удаленного сервера:**
```
Host=your-server.com;Port=5432;Database=SubmaDb;Username=your_user;Password=your_password
```

### 3. Создание базы данных

Выполните миграции Entity Framework для создания структуры базы данных:

```bash
dotnet ef migrations add InitialCreate --project subma
dotnet ef database update --project subma
```

**Примечание:** Если у вас не установлен EF Core Tools, установите их командой:
```bash
dotnet tool install --global dotnet-ef
```

## Запуск приложения

### Backend (API)

```bash
cd subma
dotnet run
```

API будет доступно по адресу: `http://localhost:5129` (HTTP) или `https://localhost:7120` (HTTPS)

Swagger UI доступен по адресу: `http://localhost:5129/swagger`

### Frontend (React)

```bash
cd subma-client
npm install
npm run dev
```

Frontend будет доступен по адресу: `http://localhost:3000`

**Важно:** Сначала запустите backend, затем frontend.

## API Endpoints

### Users (Пользователи)
- `GET /api/users` - Получить всех пользователей
- `GET /api/users/{id}` - Получить пользователя по ID
- `POST /api/users` - Создать пользователя
- `PUT /api/users/{id}` - Обновить пользователя
- `DELETE /api/users/{id}` - Удалить пользователя

### Places (Пиццерии)
- `GET /api/places` - Получить все пиццерии
- `GET /api/places/{id}` - Получить пиццерию по ID
- `POST /api/places` - Создать пиццерию
- `PUT /api/places/{id}` - Обновить пиццерию
- `DELETE /api/places/{id}` - Удалить пиццерию

### Applications (Приложения)
- `GET /api/applications` - Получить все приложения
- `GET /api/applications/{id}` - Получить приложение по ID
- `POST /api/applications` - Создать приложение
- `PUT /api/applications/{id}` - Обновить приложение
- `DELETE /api/applications/{id}` - Удалить приложение

### Subscriptions (Подписки)
- `GET /api/subscriptions` - Получить все подписки
- `GET /api/subscriptions/{id}` - Получить подписку по ID
- `GET /api/subscriptions/user/{userId}` - Получить подписки пользователя
- `GET /api/subscriptions/active` - Получить активные подписки
- `POST /api/subscriptions` - Создать подписку
- `PUT /api/subscriptions/{id}` - Обновить подписку
- `DELETE /api/subscriptions/{id}` - Удалить подписку

### Invoices (Счета)
- `GET /api/invoices` - Получить все счета
- `GET /api/invoices/{id}` - Получить счет по ID
- `GET /api/invoices/{id}/with-items` - Получить счет с элементами
- `GET /api/invoices/user/{userId}` - Получить счета пользователя
- `POST /api/invoices` - Создать счет
- `PUT /api/invoices/{id}` - Обновить счет
- `DELETE /api/invoices/{id}` - Удалить счет

## Паттерны и практики

### Repository Pattern
- Используется для абстракции доступа к данным
- Позволяет легко тестировать и заменять реализацию

### Service Layer
- Содержит бизнес-логику приложения
- Валидация данных и бизнес-правила

### Dependency Injection
- Все зависимости регистрируются в `Program.cs`
- Используется Scoped lifetime для репозиториев и сервисов

### Async/Await
- Все операции с БД выполняются асинхронно
- Повышает производительность и масштабируемость

## Статусы подписки

- `0` - Активная
- `1` - Отмененная
- `2` - Заблокированная за неуплату

## Frontend

React приложение с современным UI включает:

- **Главная страница** с навигацией и карточками разделов
- **Управление пользователями** - CRUD операции
- **Управление пиццериями** - CRUD операции
- **Управление приложениями** - CRUD операции с ценами
- **Управление подписками** - создание и редактирование подписок с выбором пользователей и приложений
- **Управление счетами** - создание и просмотр счетов

### Технологии Frontend

- React 18 с TypeScript
- Vite для быстрой разработки
- React Router для навигации
- Axios для HTTP запросов
- Современный UI с градиентами и анимациями

### Особенности UI

- Адаптивный дизайн
- Модальные окна для создания/редактирования
- Таблицы с данными
- Обработка ошибок и состояний загрузки
- Красивая цветовая схема с градиентами

## Разработка

Проект готов к расширению. Вы можете:
- Добавить DTOs (Data Transfer Objects) для разделения моделей домена и API
- Добавить валидацию с помощью FluentValidation
- Добавить аутентификацию и авторизацию
- Добавить логирование в файлы
- Добавить unit-тесты
- Расширить функциональность фронтенда (фильтры, поиск, пагинация)

