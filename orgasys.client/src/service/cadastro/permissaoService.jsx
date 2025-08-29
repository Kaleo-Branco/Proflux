import api from '@/utils/api';

const API_BASE_URL = 'api/permissao';

const permissaoService = {
    getAllPermissoesPorGrupo: async (empresaId, grupoId) => {
        return await api.get(`${API_BASE_URL}/${empresaId}/grupo/${grupoId}`);
    }
};

export default permissaoService;