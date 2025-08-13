import React from 'react';
import { createBrowserRouter } from 'react-router-dom';

//importação das paginas
import LoginUsuario from '../pages/cadastro/login-usuario';
import CadastroEmpresa from '../pages/cadastro/cadastro-empresa';
import PaginaPrincipal from '../pages/pagina-principal';

import ProtectedRoute from './ProtectedRoute';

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
                path: '/pagina-principal',
                Component: PaginaPrincipal,
            },
        ]
    }
]);

export default router;

