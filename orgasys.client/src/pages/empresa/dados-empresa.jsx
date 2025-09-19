import React, { useEffect, useState } from 'react';
import { useForm } from 'react-hook-form';
import { Form } from '@/components/ui/form'; 
import { PageHeader } from "@/components/ui/page-header";
import { Tabs, TabsContent, TabsList, TabsTrigger } from "@/components/ui/tabs";
import empresaService from '../../service/cadastro/empresaService';
import { useToast } from '@/context/ToastContext';
import helperService from '@/utils/helperService';
import EmpresaFormFields from '../cadastro/empresa-form-fields';
import { Card, CardAction, CardContent, CardDescription, CardFooter, CardHeader, CardTitle} from "@/components/ui/card";
import { Button } from '@/components/ui/button';
import { DataTableGrupo } from '@/pages/empresa/components/tabela-grupo';
import authorizeService from "@/utils/authorizeService";

function DadosEmpresa() {
    const [empresa, setEmpresa] = useState(null);
    const [loading, setLoading] = useState(true);
    const [naturezaJuridica, setNaturezaJuridica] = useState([]);
    const [estadosBrasil, setEstadosBrasil] = useState([]);
    const { showToast } = useToast();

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
                    .catch(error => {
                        if (error.response && error.response.data && error.response.data.message) {
                            showToast('error', error.response.data.message);
                        } else {
                            showToast('error', 'Erro ao conectar com o servidor.');
                        }
                        showToast('error', 'Erro ao consultar dados da empresa.');
                    })
                    .finally(() => {
                        setLoading(false);
                    });
            } catch (e) {
                setEmpresa(null);
            };
        }
        fetchEmpresa();
        // eslint-disable-next-line
    }, []);

    const onSubmit = (data) => {
        setLoading(true);

        if (data.inscricaoEstadual === undefined || data.inscricaoEstadual === null) {
            data.inscricaoEstadual = "";
        }

        empresaService.update(data)
            .then(() => {
                showToast('success', 'Dados da empresa salvos com sucesso!');
            })
            .catch(error => {
                if (error.response && error.response.data && error.response.data.message) {
                    showToast('error', error.response.data.message);
                } else {
                    showToast('error', 'Erro ao salvar dados da empresa.');
                }
            })
            .finally(() => {
                setLoading(false);
            });
    };

    // Permissões de acesso às abas
    const isPermiteDadosBasicos = authorizeService.hasPermission("SIS.EMPRESA_R");
    const isPermiteGrupos = authorizeService.hasPermission("SIS.GRUPO_R");
    const isPermiteConfiguracao = authorizeService.hasPermission("SIS.EMPRESA_CONFIG");
    // Permissão para editar empresa
    const isPermiteEditarEmpresa = authorizeService.hasPermission("SIS.EMPRESA_U");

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
                <Card className="w-full bg-[#f5f5f5]">
                    <CardContent>
                        <Tabs defaultValue={
                            isPermiteDadosBasicos ? "dados-basicos" :
                            isPermiteConfiguracao ? "configuracao" :
                            isPermiteGrupos ? "grupo" : undefined
                        }>
                            <TabsList>
                                {isPermiteDadosBasicos && (
                                    <TabsTrigger value="dados-basicos">Dados Básicos</TabsTrigger>
                                )}
                                {isPermiteConfiguracao && (
                                    <TabsTrigger value="configuracao">Configurações</TabsTrigger>
                                )}
                                {isPermiteGrupos && (
                                    <TabsTrigger value="grupo">Grupos</TabsTrigger>
                                )}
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
                                                        <Button type="submit" className="mt-6">Salvar</Button>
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
                                        {/* Conteúdo da aba de Configurações */}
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
                        </Tabs>
                    </CardContent>
                </Card>
            </div>
        </>
    );
}

export default DadosEmpresa;