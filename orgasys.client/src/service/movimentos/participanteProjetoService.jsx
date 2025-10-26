import api from '@/utils/api';

const API_URL = '/api/participanteprojeto';

const participanteProjetoService = {
    getListByProjeto: async (projetoId) => {
        const response = await api.get(`${API_URL}/projeto/${projetoId}/list`);
        return response.data;
    },
};

export default participanteProjetoService;