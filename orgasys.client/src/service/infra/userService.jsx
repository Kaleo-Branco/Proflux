const USER_KEY = 'usuario';
const PERMISSOES_KEY = 'permissoes';

const userService = {
    getCurrentUser: () => {
        const userStr = localStorage.getItem(USER_KEY);
        if (!userStr) return null;
        try {
            return JSON.parse(userStr);
        } catch {
            return null;
        }
    },
    getUserForNav: () => {
        const user = userService.getCurrentUser();
        if (!user) return { name: '', email: '', avatar: null, apelido: '' };
        return {
            name: user.nome || '',
            email: user.email || '',
            avatar: null,
            apelido: user.apelido || ''
        };
    },
    getPermissoes: () => {
        const permsStr = localStorage.getItem(PERMISSOES_KEY);
        if (!permsStr) return [];
        try {
            return JSON.parse(permsStr);
        } catch {
            return [];
        }
    },
    clear: () => {
        localStorage.removeItem(USER_KEY);
        localStorage.removeItem(PERMISSOES_KEY);
    }
};

export default userService;