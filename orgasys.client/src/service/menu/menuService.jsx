import api from '@/utils/api';

const API_BASE_URL = '/api/permissao';

const menuService = {
    getMenuConfig: async () => {
        const response = await api.get(`${API_BASE_URL}/menu`);
        return response.data;
    }
};

export default menuService;