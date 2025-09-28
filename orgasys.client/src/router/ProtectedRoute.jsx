import { Navigate, Outlet, useMatches } from 'react-router-dom';
import Cookies from 'js-cookie';
import api from '@/utils/api';
import { useEffect, useState } from 'react';
import authorizeService from '@/utils/authorizeService';

export default function ProtectedRoute() {
    const [isValid, setIsValid] = useState(null);
    const [hasPerm, setHasPerm] = useState(true);
    const matches = useMatches();

    useEffect(() => {
        const checkAuth = async () => {
            const token = Cookies.get('token');
            if (!token) {
                setIsValid(false);
                return;
            }
            try {
                await api.get('/auth/valida-token');
                setIsValid(true);
            } catch {
                setIsValid(false);
            }
        };
        checkAuth();
    }, []);

    useEffect(() => {
        const match = [...matches].reverse().find(m => m.handle && m.handle.permissao);
        if (match && match.handle.permissao) {
            setHasPerm(authorizeService.hasPermission(match.handle.permissao));
        } else {
            setHasPerm(true);
        }
    }, [matches]);

    if (isValid === null) return null;

    if (!isValid) return <Navigate to="/" replace />;
    if (!hasPerm) return <Navigate to="/unauthorized" replace />;

    return <Outlet />;
}