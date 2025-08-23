import React from 'react';
import { createBrowserRouter } from 'react-router-dom';
import ProtectedRoute from './ProtectedRoute';

import SidebarLayout from '../components/layout/sidebar-layout';

import LoginUsuario from '../pages/cadastro/login-usuario';
import CadastroEmpresa from '../pages/cadastro/cadastro-empresa';
import PaginaPrincipal from '../pages/pagina-principal';

const router = createBrowserRouter([
    {
        path: '/',
        Component: LoginUsuario,
    },
    {
        path: '/cadastro-empresa',
        Component: CadastroEmpresa,
    },
    {
        element: <ProtectedRoute />,
        children: [
            {
                element: <SidebarLayout />,
                children: [
                    {
                        path: '/pagina-principal',
                        Component: PaginaPrincipal,
                    }
                ]
            },
        ]
    }
]);

export default router;

