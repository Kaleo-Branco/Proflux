import api from '@/utils/api';

const API_BASE_URL = '/api/usuario';

const usuarioService = {
    getAll: async (params) => {
        return await api.get(`${API_BASE_URL}/all`, { params });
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
    },

    ativarInativar: async (id) => {
        return await api.post(`${API_BASE_URL}/ativar-inativar/${id}`);
    },

    getUsuariosForGerencia: async (params) => {
        return await api.get(`${API_BASE_URL}/gerencia`, { params });
    },

    getListPorProjeto: async (projetoId) => {
        return await api.get(`${API_BASE_URL}/projeto/${projetoId}/list`);
    },

    getUsuarioForGerenciaById: async (id, params) => {
        return await api.get(`${API_BASE_URL}/gerencia/${id}`, { params });
    },

    getParticipantesDoProjeto: async (projetoId) => {
        return await api.get(`${API_BASE_URL}/projeto/${projetoId}/list`);
    },

    getParticipantesProjetoGerencia: async (projetoId, params) => {
        return await api.get(`${API_BASE_URL}/gerencia/${projetoId}/participantes`, { params });
    },
};

export default usuarioService;