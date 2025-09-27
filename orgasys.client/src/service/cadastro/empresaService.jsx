import api from '@/utils/api';

const API_BASE_URL = '/api/empresa';

const empresaService = {
      getAll: async () => {
        return await api.get(`${API_BASE_URL}`);
      },

      getById: async (id) => {
        return await api.get(`${API_BASE_URL}/${id}`);
      },

      create: async (empresa) => {
        return await api.post(`${API_BASE_URL}`, empresa);
      },

      update: async (empresa) => {
        return await api.put(`${API_BASE_URL}/update`, empresa);
      },

      delete: async (id) => {
        return await api.delete(`${API_BASE_URL}/${id}`);
      }
};

export default empresaService;