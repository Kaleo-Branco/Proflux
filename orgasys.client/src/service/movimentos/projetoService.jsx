import api from '@/utils/api';

const API_URL = 'api/projeto';

const projetoService = {
    create: async (data) => {
        return response = await api.post(`${API_URL}`, data);
    },
};

export default projetoService;