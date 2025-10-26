import { useEffect, useState } from "react";
import { useLoaderData } from "react-router-dom";
import { useToast } from '@/context/ToastContext';
import { PageHeader } from '@/components/ui/page-header';
import { useForm } from "react-hook-form";
import { Form, FormControl, FormField, FormItem, FormLabel } from '@/components/ui/form';
import { Input } from '@/components/ui/input';
import { Button } from '@/components/ui/button';
import { MultiSelect } from '@/components/ui/multi-select';
import { Card, CardContent } from '@/components/ui/card';
import projetoService from '@/service/movimentos/projetoService';
import helperService from '@/utils/helperService';
import participanteProjetoService from '@/service/movimentos/participanteProjetoService';
import { SearchIcon, ArrowUpDown, Eye, ListFilter } from 'lucide-react';
import ProjetoColuna from "./components/projeto-coluna";
import usuarioService from "@/service/cadastro/usuarioService";
import AdicionarParticipanteProjetoSheet from "./components/adicionar-particitante-projeto-sheet";

function Projeto() {
    const projetoResolve = useLoaderData().data;
    const { showToast } = useToast();
    const [isLoading, setIsLoading] = useState(false);
    const [filtroAvancado, setFiltroAvancado] = useState(false);

    const [tags, setTags] = useState([]);
    const [participantesProjeto, setParticipantesProjeto] = useState([]);
    const [participantesProjetoDataPicker, setParticipantesProjetoDataPicker] = useState([]);

    const formProjeto = useForm({
        defaultValues: projetoResolve
    });

    const formBuscaAtividades = useForm({
        defaultValues: {
            NomeAtividade: "",
            usuariosProjeto: [],
            tagId: []
        }
    });

    const buscaAtividades = async (filtro) => {

    };

    const reloadProject = async () => {
        setIsLoading(true);
        try {
            const id = formProjeto.getValues().id ?? formProjeto.formState.defaultValues.id;
            if (!id) return;

            const projetoAtualizado = await projetoService.getById(id);
            if (projetoAtualizado) {
                formProjeto.reset(projetoAtualizado);
            }

            try {
                const participantes = await participanteProjetoService.getListByProjeto(id);
                setParticipantesProjeto(participantes);
            } catch {
                showToast('error', 'Erro ao recarregar participantes do projeto.');
            }
        } catch (err) {
            showToast('error', 'Erro ao recarregar o projeto.');
        } finally {
            setIsLoading(false);
        }
    };

    useEffect(() => {
    }, [])

    return (
        <div className="h-screen flex flex-col">
            <PageHeader
                title={`${formProjeto.formState.defaultValues.titulo}`}
                breadcrumbs={[
                    { label: "Início", to: "/home" },
                    { label: "Movimentos" },
                    { label: "Projetos", active: true }
                ]}
            />
            <div className="flex grid grid-cols-12 gap-4 p-4">
                <Card className="col-span-12" disabled={isLoading}>
                    <Form {...formBuscaAtividades}>
                        <form onSubmit={formBuscaAtividades.handleSubmit(buscaAtividades)}>
                            <CardContent>
                                <div className="grid grid-cols-12 gap-4">
                                    <FormField
                                        control={formBuscaAtividades.control}
                                        name="atividade"
                                        render={({ field }) => (
                                            <FormItem className="col-span-8">
                                                <FormControl>
                                                    <Input type="text" placeholder="Nome da aitivdade" {...field} />
                                                </FormControl>
                                            </FormItem>
                                        )}
                                    />
                                    <div className="grid grid-flow-col col-span-2 justify-items-center">
                                        <Button  variant="secondary" onClick={() => {
                                            if (filtroAvancado)
                                                setFiltroAvancado(false)
                                            else
                                                setFiltroAvancado(true)
                                        }}>
                                            <ListFilter />
                                        </Button>
                                        <AdicionarParticipanteProjetoSheet
                                            projetoId={formProjeto.formState.defaultValues.id}
                                            gerentesProjeto={formProjeto.formState.defaultValues.gerenteProjeto}
                                            empresaId={formProjeto.formState.defaultValues.empresaId}
                                            onSave={reloadProject}
                                        />
                                    </div>
                                    <div className="flex flex-row-reverse col-span-2 place-items-end">
                                        <Button className="cursor-pointer" type="submit" disabled={isLoading}>
                                            <SearchIcon className="mr-2 h-4 w-4" />
                                            {isLoading ? 'Buscando...' : 'Buscar'}
                                        </Button>
                                    </div>
                                    {filtroAvancado && (
                                        <>
                                            <div className="col-span-3">
                                                <FormField
                                                    control={formBuscaAtividades.control}
                                                    name="usuariosProjeto"
                                                    render={({ field }) => (
                                                        <FormItem>
                                                            <FormControl>
                                                                <MultiSelect
                                                                    placeholder="Usuarios"
                                                                    options={usuariosProjeto}
                                                                    onValueChange={field.onChange}
                                                                    value={field.value}
                                                                />
                                                            </FormControl>
                                                        </FormItem>
                                                    )}
                                                />
                                            </div>
                                            <div className="col-span-3">
                                                <FormField
                                                    control={formBuscaAtividades.control}
                                                    name="tags"
                                                    render={({ field }) => (
                                                        <FormItem>
                                                            <FormControl>
                                                                <MultiSelect
                                                                    placeholder="Tags"
                                                                    options={tags}
                                                                    onValueChange={field.onChange} S
                                                                    value={field.value}
                                                                />
                                                            </FormControl>
                                                        </FormItem>
                                                    )}
                                                />
                                            </div>
                                        </>
                                    )}
                                </div>
                            </CardContent>
                        </form>
                    </Form>
                </Card>
                <div className="col-span-12">
                    <div className="flex flex-row gap-2 overflow-x-auto h-screen flex-col">
                        {formProjeto.formState.defaultValues.colunas.map((coluna) => (
                            <ProjetoColuna
                                key={coluna.id}
                                coluna={coluna}
                                atividades={coluna.atividades}
                            />
                        ))}
                    </div>
                </div>
            </div>
        </div>
    );
};

export default Projeto;