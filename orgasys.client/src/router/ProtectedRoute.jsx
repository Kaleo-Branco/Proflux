import { Navigate, Outlet } from 'react-router-dom';
import Cookies from 'js-cookie';
import api from '@/utils/api';
import { useEffect, useState } from 'react';

export default function ProtectedRoute() {
    const [isValid, setIsValid] = useState(null);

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

    if (isValid === null) return null;

    return isValid ? <Outlet /> : <Navigate to="/" replace />;
}