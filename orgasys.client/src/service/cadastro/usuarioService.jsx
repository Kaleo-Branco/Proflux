import api from '@/utils/api';

const API_BASE_URL = '/api/usuario';

const usuarioService = {
    getAll: async () => {
        return await api.get(`${API_BASE_URL}/all`);
    },

    getById: async (id) => {
        return await api.get(`${API_BASE_URL}/${id}`);
    },

    getList: async () => {
        return await api.get(`${API_BASE_URL}/list`);
    },

    create: async (usuario) => {
        return await api.post(API_BASE_URL, usuario);
    },

    update: async (id, data) => {
        return await api.put(`${API_BASE_URL}/${id}`, data);
    },

    delete: async (id) => {
        return await api.delete(`${API_BASE_URL}/${id}`);
    }
};

export default usuarioService;