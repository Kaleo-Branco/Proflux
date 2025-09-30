import api from '@/utils/api';

const API_BASE_URL = '/api/grupo';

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

  update: async (grupo) => {
    return await api.put(`${API_BASE_URL}/update`, grupo);
  },

  delete: async (id) => {
    return await api.delete(`${API_BASE_URL}/${id}`);
  },

  ativarInativar: async (id) => {
    return await api.put(`${API_BASE_URL}/ativar_inativar/${id}`);
  },

  getAllUsuariosPorGrupo: async (grupoId) => {
    return await api.get(`${API_BASE_URL}/${grupoId}/usuarios`);
  },

  vincularUsuarios: async (grupoId, usuarioIds) => {
    return await api.put(`${API_BASE_URL}/vincular`, { grupoId, usuarioIds });
  },

  desvincularUsuario: async (grupoId, usuarioId) => {
    return await api.put(`${API_BASE_URL}/desvincular?grupoid=${grupoId}&usuarioId=${usuarioId}`);
  }
};

export default grupoService;