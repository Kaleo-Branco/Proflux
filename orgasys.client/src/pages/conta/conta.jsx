import React, { useEffect, useState } from 'react';
import { PageHeader } from "@/components/ui/page-header";
import { Button } from '@/components/ui/button';
import { Card, CardAction, CardContent, CardDescription, CardFooter, CardHeader, CardTitle } from "@/components/ui/card";
import { useToast } from '@/context/ToastContext';
import helperService from '@/utils/helperService';
import { useForm } from 'react-hook-form';
import UsuarioFields from './components/usuario-fields';
import { Form } from '@/components/ui/form';
import usuarioService from '@/service/cadastro/usuarioService';
import authorizeService from "@/utils/authorizeService";
import { Separator } from "@/components/ui/separator"
import { Label } from "@/components/ui/label"


function Conta() {
    const [estadosBrasil, setEstadosBrasil] = useState([]);
    const [usuario, setUsuario] = useState(authorizeService.getUsuario());
    const [loading, setLoading] = useState(true);
    const { showToast } = useToast();
    const formUsuario = useForm({
        defaultValues: {
            nome: null,
            apelido: null,
            documento: null,
            funcao: null,
            dataNascimento: null,
            email: null,
            telefone: null,
            celular: null,
            endereco: null,
            cep: null,
            numero: null,
            cidade: null,
            uf: null,
            bairro: null,
            observacao: null
        }
    });

    useEffect(() => {
        helperService.getEstadosBrasil().then(setEstadosBrasil);
        async function fetchUsuario() {
            try {
                if (!usuario?.id) return;

                await usuarioService.getById(usuario?.id)
                    .then(response => {
                        setUsuario(response.data);
                        formUsuario.reset(response.data);
                    })
                    .catch((error) => {
                        showToast('error', error?.response?.data?.message || 'Erro ao obter usuario.');
                    })
                    .finally(() => {
                        setLoading(false);
                    });
            } catch (e) {
                setUsuario(null);
            };
        }
        fetchUsuario();
        // eslint-disable-next-line
    }, []);

    const onSubmit = (data) => {
        setLoading(true);

        if (data.inscricaoEstadual === undefined || data.inscricaoEstadual === null) {
            data.inscricaoEstadual = "";
        }

        // Remove senha se estiver vazia
        if (!data.senha) delete data.senha;

        usuarioService.update(usuario?.id, data)
            .then((response) => {
                showToast('success', 'Usuário atualizado com sucesso!');
                // Buscar novamente os dados do usuário após salvar
                const userId = response?.data?.id || usuario?.id;
                return usuarioService.getById(userId);
            })
            .then((response) => {
                setUsuario(response.data);
                formUsuario.reset(response.data);
            })
            .catch((error) => {
                showToast('error', error?.response?.data?.message || 'Erro ao salvar usuário.');
            })
            .finally(() => {
                setLoading(false);
            });
    };
        return (
            <>
                <PageHeader
                    title="Minha Conta"
                    breadcrumbs={[
                        { label: "Início", to: "/home" },
                        { label: "Cadastro" },
                        { label: "Conta", active: true }
                    ]}
                />
                <div className="pl-6 pr-6">
                    <Card className="w-full bg-[#f5f5f5]">
                        <CardHeader>
                            <Label className="text-3xl antialiased">Dados Básicos</Label>
                            <Separator/>
                        </CardHeader>
                        <Form {...formUsuario}>
                            <form onSubmit={formUsuario.handleSubmit(onSubmit)}>
                                <CardContent>
                                    <UsuarioFields formUsuario={formUsuario} estadosBrasil={estadosBrasil} disableEmail={true} />
                                </CardContent>
                                <CardFooter className="flex justify-end">
                                    <Button type="submit" className="mt-6">Salvar</Button>
                                </CardFooter>
                            </form>
                        </Form>
                    </Card>
                </div>
            </>
      );
};

export default Conta;