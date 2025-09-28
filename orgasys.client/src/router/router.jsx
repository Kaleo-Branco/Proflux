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
import Unauthorized from '../pages/Unauthorized';
import Conta from '../pages/conta/conta';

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
                        handle: { permissao: "SIS.EMPRESA" }
                    },
                    {
                        path: '/projetos',
                        Component: ProjetoLista,
                        handle: { permissao: "MOV.PROJETO" }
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
                    },
                    {
                        path: '/conta',
                        Component: Conta
                    }
                ]
            },
        ]
    },
    {
        path: '/unauthorized',
        Component: Unauthorized,
    }
]);

export default router;

