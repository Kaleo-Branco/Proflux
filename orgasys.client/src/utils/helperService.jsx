import api from '@/utils/api';

const API_BASE_URL = '/api/helper/enum';

const helperService = {
    getNaturezaJuridica: async () => {
        const response = await api.get(`${API_BASE_URL}/NaturezaJuridica`);
        return response.data;
    },

    getEstadosBrasil: async () => {
        const response = await api.get(`${API_BASE_URL}/EstadosBrasil`);
        return response.data;
    },

    getSituacaoProjeto: async () => {
        return await api.get(`${API_BASE_URL}/SituacaoProjeto`);
    },

    getSituacaoAtividade: async () => {
        return await api.get(`${API_BASE_URL}/SituacaoAtividade`);
    },

    getTpoDataAtividade: async () => {
        return await api.get(`${API_BASE_URL}/TipoDataAtividade`);
    },

    getTipoDataGerencia: async () => {
        return await api.get(`${API_BASE_URL}/TipoDataGerencia`);
    },

    getPriotidadeTarefa: async () => {
        return await api.get(`${API_BASE_URL}/PriotidadeTarefa`);
    },

    getTipoDataProjeto: async () => {
        return await api.get(`${API_BASE_URL}/TipoDataProjeto`);
    },
}

export default helperService;