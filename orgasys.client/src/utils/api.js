import axios from 'axios';
import Cookies from 'js-cookie';

const api = axios.create();

api.interceptors.request.use(
  (config) => {
    const token = Cookies.get('token');
    if (token) {
      config.headers.Authorization = `Bearer ${token}`;
    }
    return config;
  },
  (error) => Promise.reject(error)
);

// Interceptor de resposta para salvar automaticamente novos tokens recebidos
api.interceptors.response.use(
  (response) => {
    const { token, refreshToken } = response.data || {};
    if (token) {
      Cookies.set('token', token, { expires: 1 / 24, secure: true, sameSite: 'strict' });
    }
    if (refreshToken) {
      Cookies.set('refreshToken', refreshToken, { expires: 7, secure: true, sameSite: 'strict' });
    }
    return response;
  },
  async (error) => {
    const originalRequest = error.config;
    // Evita loop infinito
    if (error.response && error.response.status === 401 && !originalRequest._retry) {
      originalRequest._retry = true;
      const refreshToken = Cookies.get('refreshToken');
      if (refreshToken) {
        try {
          const refreshResponse = await axios.post('/auth/refresh', { refreshToken });
          const { token, refreshToken: newRefreshToken } = refreshResponse.data;
          if (token) {
            Cookies.set('token', token, { expires: 1 / 24, secure: true, sameSite: 'strict' });
          }
          if (newRefreshToken) {
            Cookies.set('refreshToken', newRefreshToken, { expires: 7, secure: true, sameSite: 'strict' });
          }
          // Atualiza o header e repete a requisição original
          originalRequest.headers.Authorization = `Bearer ${token}`;
          return api(originalRequest);
        } catch (refreshError) {
          // Se o refresh também falhar, remove tokens e redireciona para login
          Cookies.remove('token');
          Cookies.remove('refreshToken');
          window.location.href = '/login';
          return Promise.reject(refreshError);
        }
      } else {
        // Sem refresh token, redireciona para login
        Cookies.remove('token');
        window.location.href = '/login';
      }
    }
    return Promise.reject(error);
  }
);

export default api;
