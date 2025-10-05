import api from '@/utils/api';

const API_BASE_URL = '/api/auth';

const authService = {
    login: async (data) => {
        const response = await api.post(`${API_BASE_URL}/login`, data);
        return response.data;
    },
    novoCadastro: async (data) => {
        const response = await api.post(`${API_BASE_URL}/novo-acesso`, data);
        return response.data;
    },
    logout: async (refreshToken) => {
        return await api.post(`${API_BASE_URL}/logout`, { refreshToken });
    },
    forgotPassword: async (data) => {
        return await api.post(`${API_BASE_URL}/forgot-password`, data);
    },
    resetPassword: async (data) => {
        return await api.post(`${API_BASE_URL}/reset-password`, data);
    },
    changePassword: async (data) => {
        return await api.post(`${API_BASE_URL}/change-password`, data);
    },
};

export default authService;