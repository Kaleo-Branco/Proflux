import api from '@/utils/api';

const API_BASE_URL = 'api/grupo';

const grupoService = {
    getAll: async () => {
        return await api.get(`${API_BASE_URL}/all`);
    },

    getById: async (id) => {
        return await api.get(`${API_BASE_URL}/${id}`);
    },

    getList: async () => {
        return await api.get(`${API_BASE_URL}/list`);
    },

    create: async (grupo) => {
        return await api.post(`${API_BASE_URL}/create`, grupo);
    },

    update: async (id, grupo) => {
        return await api.put(`${API_BASE_URL}/${id}`, grupo);
    },

    delete: async (id) => {
        return await api.delete(`${API_BASE_URL}/${id}`);
    }
};

export default grupoService;