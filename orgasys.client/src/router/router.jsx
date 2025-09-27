import React from 'react';
import { createBrowserRouter } from 'react-router-dom';
import ProtectedRoute from './ProtectedRoute';

import SidebarLayout from '../components/layout/sidebar-layout';

import LoginUsuario from '../pages/cadastro/login-usuario';
import CadastroEmpresa from '../pages/cadastro/cadastro-empresa';
import PaginaPrincipal from '../pages/pagina-principal';
import DadosEmpresa from '../pages/empresa/dados-empresa';
import ProjetoLista from '../pages/movimentos/projeto/projeto-lista';
import Projeto from '../pages/movimentos/projeto/projeto';

import projetoService from '../service/movimentos/projetoService';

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
                        path: '/home',
                        Component: PaginaPrincipal,
                    },
                    {
                        path: '/empresa',
                        Component: DadosEmpresa,
                    },
                    {
                        path: '/projetos',
                        Component: ProjetoLista,
                    },
                    {
                        path: '/projeto/:id',
                        loader: async ({ params }) => {
                            try {
                                return await projetoService.getById(params.id);
                            } catch (err) {
                                throw new Response("Unauthorized", { status: 401 });
                            }
                        },
                        Component: Projeto,
                    }
                ]
            },
        ]
    }
]);

export default router;

