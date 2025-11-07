import api from '@/utils/api';

const API_BASE = '/api/coluna';

const colunaService = {
    create: async (projetoId, data) => {
        const response = await api.post(`${API_BASE}/projeto/${projetoId}/coluna`, data);
        return response;
    },

    update: async (colunaId, data) => {
        const response = await api.put(`${API_BASE}/coluna/${colunaId}`, data);
        return response;
    },

    getByProjeto: async (projetoId) => {
        const response = await api.get(`${API_BASE}/projeto/${projetoId}/colunas`);
        return response;
    },

    delete: async (colunaId) => {
        const response = await api.delete(`${API_BASE}/${colunaId}`);
        return response;
    }
};

export default colunaService;