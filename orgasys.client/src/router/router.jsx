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
import Gerencia from '../pages/gerencia/gerencia-lista';
import GerenciaUsuario from '../pages/gerencia/gerenciaUsuario';
import GerenciaProjeto from '../pages/gerencia/gerenciaProjeto';

import usuarioService from '../service/cadastro/usuarioService';
import projetoService from '../service/movimentos/projetoService';
import dashboardService from '../service/dashboard/dashboardService';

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
                        loader: async () => {
                            try {
                                const response = await dashboardService.getMeuDashboard();
                                return response.data;
                            } catch (err) {
                                throw new Response("Erro ao carregar dashboard", { status: 500 });
                            }
                        },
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
                        handle: { permissao: "MOV.PROJETO_R" }
                    },
                    {
                        path: '/conta',
                        Component: Conta
                    },
                    {
                        path: '/gerencia',
                        Component: Gerencia,
                        handle: { permissao: "GERENTE" }
                    },
                    {
                        path: '/gerencia/usuario/:id',
                        loader: async ({ params }) => {
                            try {
                                return await usuarioService.getUsuarioForGerenciaById(params.id);
                            } catch (err) {
                                throw new Response("Unauthorized", { status: 401 });
                            }
                        },
                        Component: GerenciaUsuario,
                        handle: { permissao: "GERENTE" }
                    },
                    {
                        path: '/gerencia/projeto/:id',
                        loader: async ({ params }) => {
                            try {
                                return await projetoService.getProjetoForGerenciaById(params.id);
                            } catch (err) {
                                throw new Response("Unauthorized", { status: 401 });
                            }
                        },
                        Component: GerenciaProjeto,
                        handle: { permissao: "GERENTE" }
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

