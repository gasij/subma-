# Subma Client

React приложение для управления подписками, пиццериями и счетами.

## Технологии

- React 18
- TypeScript
- Vite
- React Router
- Axios

## Установка

```bash
npm install
```

## Запуск

```bash
npm run dev
```

Приложение будет доступно по адресу: `http://localhost:3000`

## Сборка для продакшена

```bash
npm run build
```

## Настройка API

По умолчанию приложение подключается к API по адресу `http://localhost:5000/api`.

Для изменения адреса API создайте файл `.env` в корне проекта:

```
VITE_API_URL=http://your-api-url/api
```

