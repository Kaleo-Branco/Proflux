import api from '@/utils/api';

const API_BASE_URL = 'api/auth';

const authService = {
    login: async (email, password) => {
        const response = await api.post(`${API_BASE_URL}/login`, {
            Email: email,
            Password: password
        });
        return response.data;
    },
    novoCadastro: async (data) => {
        const response = await api.post(`${API_BASE_URL}/novo-acesso`, data);
        return response.data;
    }
};

export default authService;