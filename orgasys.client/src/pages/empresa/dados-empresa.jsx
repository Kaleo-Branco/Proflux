import React, { useEffect, useMemo, useState } from 'react';
import { useForm } from 'react-hook-form';
import { Form } from '@/components/ui/form'; 
import { PageHeader } from "@/components/ui/page-header";
import { Tabs, TabsContent, TabsList, TabsTrigger } from "@/components/ui/tabs";
import empresaService from '../../service/cadastro/empresaService';
import { useToast } from '@/context/ToastContext';
import helperService from '@/utils/helperService';
import EmpresaFormFields from '../cadastro/empresa-form-fields';
import { Card, CardContent, CardFooter } from "@/components/ui/card";
import { Button } from '@/components/ui/button';
import { DataTableGrupo } from '@/pages/empresa/components/tabela-grupo';
import authorizeService from "@/utils/authorizeService";
import TabelaUsuarioEmpresa from './components/tabela-usuario-empresa';
import { Input } from '@/components/ui/input';
import { Switch } from '@/components/ui/switch';

function DadosEmpresa() {
    const [empresa, setEmpresa] = useState(null);
    const [loading, setLoading] = useState(true);
    const [naturezaJuridica, setNaturezaJuridica] = useState([]);
    const [estadosBrasil, setEstadosBrasil] = useState([]);
    const { showToast } = useToast();

    // Filtros
    const [tipoConfigSelecionado, setTipoConfigSelecionado] = useState("Todos");
    const [filtroDescricao, setFiltroDescricao] = useState("");

    const formEmpresa = useForm({
        defaultValues: {
            tipoPessoa: 'Juridica',
            razaoSocial: '',
            nomeFantasia: '',
            documento: '',
            inscricaoEstadual: '',
            naturezaJuridica: '',
            dataFundacao: '',
            emailEmpresa: '',
            senha: '',
            telefone: '',
            celular: '',
            endereco: '',
            cep: '',
            numero: '',
            cidade: '',
            uf: '',
            bairro: '',
            observacao: '',
            aceite: false,
        }
    });

    useEffect(() => {
        helperService.getNaturezaJuridica().then(setNaturezaJuridica);
        helperService.getEstadosBrasil().then(setEstadosBrasil);

        async function fetchEmpresa() {
            try {
                const usuario = JSON.parse(localStorage.getItem('usuario'));
                if (!usuario?.empresaId) return;

                await empresaService.getById(usuario?.empresaId)
                    .then(response => {
                        setEmpresa(response.data);
                        formEmpresa.reset(response.data);
                    })
                    .catch((error) => {
                        showToast('error', error?.response?.data?.message || 'Erro ao obter empresa.');
                    })
                    .finally(() => setLoading(false));
            } catch {
                setEmpresa(null);
                setLoading(false);
            }
        }
        fetchEmpresa();
        // eslint-disable-next-line
    }, []);

    // onSubmit now merges configuracoes from state and is async so it can be reused
    const onSubmit = async (data) => {
        setLoading(true);
        if (data.inscricaoEstadual === undefined || data.inscricaoEstadual === null)
            data.inscricaoEstadual = "";

        // merge edited configuracoes from local state into payload
        const payload = {
            ...data,
            configuracoes: empresa?.configuracoes ?? []
        };

        try {
            await empresaService.update(payload);
            showToast('success', 'Dados da empresa salvos com sucesso!');
            const usuario = JSON.parse(localStorage.getItem('usuario'));
            if (usuario?.empresaId) {
                const response = await empresaService.getById(usuario.empresaId);
                setEmpresa(response.data);
                formEmpresa.reset(response.data);
            }
        } catch (error) {
            showToast('error', error?.response?.data?.message || 'Erro ao salvar empresa.');
        } finally {
            setLoading(false);
        }
    };

    // Permissões de acesso às abas
    const isPermiteDadosBasicos = authorizeService.hasPermission("SIS.EMPRESA_R");
    const isPermiteGrupos = authorizeService.hasPermission("SIS.GRUPO_R");
    const isPermiteConfiguracao = authorizeService.hasPermission("SIS.EMPRESA_CONFIG");
    // Permissão para editar empresa
    const isPermiteEditarEmpresa = authorizeService.hasPermission("SIS.EMPRESA_U");
    // Permissao para usuario
    const isPermiteUsuario = authorizeService.hasPermission("SIS.USUARIO_R")

    // Atualiza um valor da lista de configurações localmente
    const handleConfigChange = (id, newValue) => {
        setEmpresa(prev => {
            if (!prev) return prev;
            return {
                ...prev,
                configuracoes: prev.configuracoes.map(c => c.id === id ? { ...c, valor: newValue } : c)
            };
        });
    };

    const renderConfigControl = (config) => {
        const tipo = (config.tipoCampo || '').toString().toUpperCase();
        const rawValor = config.valor;
        const valorString = rawValor == null
            ? ''
            : (typeof rawValor === 'object' ? JSON.stringify(rawValor) : String(rawValor));

        switch (tipo) {
            case 'BOOL': {
                const checked = rawValor === true || rawValor === 'true' || rawValor === '1';
                return (
                    <div className="flex items-center justify-end">
                        <Switch
                            checked={checked}
                            onCheckedChange={(val) => handleConfigChange(config.id, !!val)}
                        />
                    </div>
                );
            }
            case 'INT':
                return (
                    <div className="flex justify-end">
                        <Input
                            type="number"
                            step="1"
                            value={rawValor ?? ''}
                            onChange={(e) => {
                                const v = e.target.value;
                                handleConfigChange(config.id, v === '' ? null : parseInt(v, 10));
                            }}
                            className="w-40 text-right"
                        />
                    </div>
                );
            case 'DECIMAL':
                return (
                    <div className="flex justify-end">
                        <Input
                            type="number"
                            step="0.01"
                            value={rawValor ?? ''}
                            onChange={(e) => {
                                const v = e.target.value;
                                handleConfigChange(config.id, v === '' ? null : parseFloat(v));
                            }}
                            className="w-48 text-right"
                        />
                    </div>
                );
            case 'STRING':
            case 'NONE':
            case 'JSON':
            default:
                return (
                    <div className="flex justify-end w-full">
                        <Input
                            type="text"
                            value={valorString}
                            onChange={(e) => handleConfigChange(config.id, e.target.value)}
                            className="h-10 px-4 py-2 w-full max-w-2xl text-right"
                        />
                    </div>
                );
        }
    };

    // Tipos de configuração
    const tiposConfig = useMemo(() => {
        const set = new Set();
        if (empresa?.configuracoes?.length) {
            for (const c of empresa.configuracoes) {
                if (c?.tipoConfig) set.add(String(c.tipoConfig));
            }
        }
        return ["Todos", ...Array.from(set)];
    }, [empresa?.configuracoes]);

    // Filtragem combinada (TipoConfig + descrição)
    const configuracoesFiltradas = useMemo(() => {
        if (!empresa?.configuracoes) return [];
        const base = tipoConfigSelecionado === "Todos"
            ? empresa.configuracoes
            : empresa.configuracoes.filter(c =>
                String(c?.tipoConfig || "").toLowerCase() === tipoConfigSelecionado.toLowerCase()
            );

        if (!filtroDescricao.trim()) return base;

        const termo = filtroDescricao.trim().toLowerCase();
        return base.filter(c => (c.descricao || "").toLowerCase().includes(termo));
    }, [empresa?.configuracoes, tipoConfigSelecionado, filtroDescricao]);

    const renderConfiguracoesList = (lista) => {
        const arr = lista;
        if (!arr || arr.length === 0) {
            return <div className="text-sm text-muted-foreground">Nenhuma configuração disponível.</div>;
        }

        return (
            <div className="max-h-96 overflow-y-auto divide-y divide-gray-200">
                {arr.map(c => (
                    <div key={c.id} className="flex items-center py-3 px-2">
                        <div className="w-1/3 pr-4">
                            <div className="text-sm font-medium text-gray-800">{c.descricao}</div>
                        </div>
                        <div className="w-2/3 flex items-center justify-end">
                            {renderConfigControl(c)}
                        </div>
                    </div>
                ))}
            </div>
        );
    };

    return (
        <>
            <PageHeader
                title="Dados da Empresa"
                breadcrumbs={[
                    { label: "Início", to: "/home" },
                    { label: "Cadastro" },
                    { label: "Empresa", active: true }
                ]}
            />
            <div className="pl-6 pr-6">
                <Card className="w-full bg-[#f5f5f5] mt-5">
                    <CardContent>
                        <Tabs defaultValue={
                            isPermiteDadosBasicos ? "dados-basicos" :
                            isPermiteConfiguracao ? "configuracao" :
                            isPermiteGrupos ? "grupo" :
                            isPermiteUsuario ? "usuario" : undefined
                        }>
                            <TabsList>
                                {isPermiteDadosBasicos && <TabsTrigger value="dados-basicos">Dados Básicos</TabsTrigger>}
                                {isPermiteConfiguracao && <TabsTrigger value="configuracao">Configurações</TabsTrigger>}
                                {isPermiteGrupos && <TabsTrigger value="grupo">Grupos</TabsTrigger>}
                                {isPermiteUsuario && <TabsTrigger value="usuario">Usuários</TabsTrigger>}
                            </TabsList>
                            {isPermiteDadosBasicos && (
                                <TabsContent value="dados-basicos">
                                    <Card className="w-full pl-6 pr-6">
                                        <Form {...formEmpresa}>
                                            <form onSubmit={formEmpresa.handleSubmit(onSubmit)}>
                                                <EmpresaFormFields
                                                    formEmpresa={formEmpresa}
                                                    naturezaJuridica={naturezaJuridica}
                                                    estadosBrasil={estadosBrasil}
                                                    showSensitiveFields={false}
                                                />
                                                <CardFooter className="flex justify-end">
                                                    {isPermiteEditarEmpresa && (
                                                        <Button type="submit" className="mt-6" disabled={loading}>
                                                            Salvar
                                                        </Button>
                                                    )}
                                                </CardFooter>
                                            </form>
                                        </Form>
                                    </Card>
                                </TabsContent>
                            )}
                            {isPermiteConfiguracao && (
                                <TabsContent value="configuracao">
                                    <Card className="w-full pl-6 pr-6">
                                        <div className="py-4">
                                            <div className="flex gap-6">
                                                {/* Sidebar de filtro por TipoConfig */}
                                                <aside className="w-1/4 min-w-[200px]">
                                                    <div className="flex flex-col items-start p-4 gap-2">
                                                        <span className="text-lg font-medium">Tipos de configuração</span>
                                                        {tiposConfig.map(tipo => (
                                                            <div
                                                                key={tipo}
                                                                className={`font-sans text-sm indent-4 text-[#454e5c] cursor-pointer ${
                                                                    tipoConfigSelecionado === tipo ? "font-bold underline" : ""
                                                                }`}
                                                                onClick={() => setTipoConfigSelecionado(tipo)}
                                                            >
                                                                {tipo}
                                                            </div>
                                                        ))}
                                                    </div>
                                                </aside>
                                                {/* Área principal: filtro descrição + lista */}
                                                <section className="flex-1">
                                                    <div className="flex items-center justify-between mb-3">
                                                        <Input
                                                            placeholder="Filtrar por descrição..."
                                                            value={filtroDescricao}
                                                            onChange={e => setFiltroDescricao(e.target.value)}
                                                            className="max-w-sm"
                                                        />
                                                        {filtroDescricao && (
                                                            <Button
                                                                type="button"
                                                                variant="outline"
                                                                onClick={() => setFiltroDescricao("")}
                                                            >
                                                                Limpar
                                                            </Button>
                                                        )}
                                                    </div>
                                                    {renderConfiguracoesList(configuracoesFiltradas)}
                                                </section>
                                            </div>
                                        </div>
                                        <CardFooter className="flex justify-end">
                                            {isPermiteEditarEmpresa && (
                                                <Button
                                                    type="button"
                                                    onClick={formEmpresa.handleSubmit(onSubmit)}
                                                    disabled={loading}
                                                    className="mt-6"
                                                >
                                                    Salvar
                                                </Button>
                                            )}
                                        </CardFooter>
                                    </Card>
                                </TabsContent>
                            )}
                            {isPermiteGrupos && (
                                <TabsContent value="grupo">
                                    <Card className="w-full pl-6 pr-6">
                                        <DataTableGrupo />
                                    </Card>
                                </TabsContent>
                            )}
                            {isPermiteUsuario && (
                                <TabsContent value="usuario">
                                    <Card className="w-full pl-6 pr-6">
                                        <TabelaUsuarioEmpresa />
                                    </Card>
                                </TabsContent>
                            )}
                        </Tabs>
                    </CardContent>
                </Card>
            </div>
        </>
    );
}

export default DadosEmpresa;