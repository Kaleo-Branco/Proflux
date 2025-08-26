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

api.interceptors.response.use(
  (response) => {
        const { token, refreshToken, permissoes, usuario } = response.data || {};
        if (token) {
            Cookies.set('token', token, { expires: 1 / 24, secure: true, sameSite: 'strict' });
        }
        if (refreshToken) {
            Cookies.set('refreshToken', refreshToken, { expires: 7, secure: true, sameSite: 'strict' });
        }
        if (permissoes) {
            localStorage.setItem('permissoes', JSON.stringify(permissoes));
        }
        if (usuario) {
            localStorage.setItem('usuario', JSON.stringify(usuario));
        }
    return response;
  },
  async (error) => {
    const originalRequest = error.config;
    if (error.response && error.response.status === 401 && !originalRequest._retry) {
      originalRequest._retry = true;
      const refreshToken = Cookies.get('refreshToken');
      if (refreshToken) {
        try {
          const refreshResponse = await axios.post('/auth/refresh', { refreshToken });
            const { token, refreshToken: newRefreshToken, permissoes, usuario } = refreshResponse.data.value;
            if (token) {
                Cookies.set('token', token, { expires: 1 / 24, secure: true, sameSite: 'strict' });
            }
            if (newRefreshToken) {
                Cookies.set('refreshToken', newRefreshToken, { expires: 7, secure: true, sameSite: 'strict' });
            }
            if (permissoes) {
                localStorage.setItem('permissoes', JSON.stringify(permissoes));
            }
            if (usuario) {
                localStorage.setItem('usuario', JSON.stringify(usuario));
            }
          originalRequest.headers.Authorization = `Bearer ${token}`;
          return api(originalRequest);
        } catch (refreshError) {
          Cookies.remove('token');
          Cookies.remove('refreshToken');
          localStorage.removeItem('permissoes');
          localStorage.removeItem('usuario');
          window.location.href = '/login';
          return Promise.reject(refreshError);
        }
      } else {
        Cookies.remove('token');
        localStorage.removeItem('permissoes');
        localStorage.removeItem('usuario');
        window.location.href = '/login';
      }
    }
    return Promise.reject(error);
  }
);

export default api;
