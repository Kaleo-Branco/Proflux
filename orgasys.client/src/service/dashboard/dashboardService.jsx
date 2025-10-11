import api from '@/utils/api';

const API_URL = '/api/dashboard';

const dashboardService = {
    async getMeuDashboard(params = {}) {
        return await api.get(`${API_URL}/meu-dashboard`, { params });
    },

    async getDashboardGerencial() {
        return await api.get(`${API_URL}/dashboard-gerencial`);
    }
};


export default dashboardService;