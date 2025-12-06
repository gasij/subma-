import axios from 'axios';

// Используем относительный путь для работы с Vite proxy, или полный URL из переменной окружения
const API_BASE_URL = import.meta.env.VITE_API_URL || '/api';

const apiClient = axios.create({
  baseURL: API_BASE_URL,
  headers: {
    'Content-Type': 'application/json',
  },
});

// Добавляем обработчик ошибок для лучшей отладки
apiClient.interceptors.response.use(
  (response) => response,
  (error) => {
    if (error.code === 'ERR_NETWORK' || error.message === 'Network Error') {
      console.error('Ошибка подключения к API. Убедитесь, что backend запущен на http://localhost:5129');
    }
    return Promise.reject(error);
  }
);

export default apiClient;

