import api from '@/utils/api';

const API_URL = '/api/atividade';

const atividadeService = {
    create: async (data) => {
        const response = await api.post(API_URL, data);
        return response;
    },

    getByProjetoId: async (projetoId) => {
        const response = await api.get(`${API_URL}/projeto/${projetoId}/list`);
        return response;
    },

    move: async ({ atividadeId, fromColumnId, toColumnId, newIndex, projetoId }) => {
        const response = await api.post(`${API_URL}/move`, {
            atividadeId,
            fromColumnId,
            toColumnId,
            newIndex,
            projetoId
        });
        return response;
    },
};

export default atividadeService;