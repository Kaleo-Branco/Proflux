import React from 'react';
import { createBrowserRouter, RouterProvider, Route, Link } from 'react-router-dom';

//importação das paginas
import LoginUsuario from '../pages/cadastro/login-usuario';
import CadastroEmpresa from '../pages/cadastro/cadastro-empresa';
import PaginaPrincipal from '../pages/pagina-principal';

const router = createBrowserRouter([
    {
        path: '/',
        element: <LoginUsuario />,
    },
    {
        path: '/cadastro-empresa',
        element: <CadastroEmpresa />,
    },
    {
        path: '/pagina-principal',
        element: <PaginaPrincipal />,
    }
])

export default router;

