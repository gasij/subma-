# Инструкция по запуску

## Важно: Порядок запуска

1. **Сначала запустите Backend (API)**
   ```bash
   cd ../subma
   dotnet run
   ```
   
   Backend будет доступен на: `http://localhost:5129`

2. **Затем запустите Frontend**
   ```bash
   cd subma-client
   npm install  # только при первом запуске
   npm run dev
   ```
   
   Frontend будет доступен на: `http://localhost:3000`

## Решение проблем

### Ошибка "ERR_CONNECTION_REFUSED"

Если вы видите ошибку подключения:
1. Убедитесь, что backend запущен и работает на `http://localhost:5129`
2. Проверьте, что в консоли backend нет ошибок
3. Откройте в браузере `http://localhost:5129/swagger` - должна открыться страница Swagger

### Изменение порта backend

Если ваш backend запущен на другом порту:
1. Откройте `vite.config.ts`
2. Измените `target` в настройках proxy на нужный порт:
   ```typescript
   proxy: {
     '/api': {
       target: 'http://localhost:ВАШ_ПОРТ',
       changeOrigin: true,
     }
   }
   ```

### Прямое подключение без proxy

Если вы хотите использовать прямой URL вместо proxy:
1. Создайте файл `.env` в папке `subma-client`
2. Добавьте:
   ```
   VITE_API_URL=http://localhost:5129/api
   ```
3. Перезапустите dev сервер

