import api from '@/utils/api';

const API_URL = '/api/projeto';

const projetoService = {
    async create(data) {
        const response = await api.post(`${API_URL}`, data);
        return response;
    },

    async update(id, data) {
        const response = await api.put(`${API_URL}/${id}`, data);
        return response;
    },

    async delete(id) {
        const response = await api.delete(`${API_URL}/${id}`);
        return response;
    },

    async getAll(params) {
        const response = await api.get(`${API_URL}/all`, { params });
        return response;
    },

    async getById(id) {
        const response = await api.get(`${API_URL}/${id}`);
        return response;
    },

    async getProjetoGerencia(params) {
        const response = await api.get(`${API_URL}/gerencia`, { params });
        return response;
    },

    async getProjetoForGerenciaById(id, params) {
        const response = await api.get(`${API_URL}/gerencia/projeto/${id}`, { params });
        return response;
    },

    async getAtividades(id, params) {
        const response = await api.get(`${API_URL}/${id}/atividades`, { params });
        return response;
    },

    async getProjetosDoUsuario(usuarioId, params) {
        const response = await api.get(`${API_URL}/usuario/${usuarioId}`, { params });
        return response;
    },

    async salvarParticipantes(projetoId, participantes) {
        const response = await api.post(`${API_URL}/${projetoId}/participantes`, { participantes });
        return response;
    },
};

export default projetoService;