import { useEffect, useState } from "react";
import { useLoaderData } from "react-router-dom";
import { useToast } from '@/context/ToastContext';
import { PageHeader } from '@/components/ui/page-header';
import { useForm } from "react-hook-form";
import { Form, FormControl, FormField, FormItem, FormLabel } from '@/components/ui/form';
import { Input } from '@/components/ui/input';
import { Button } from '@/components/ui/button';
import { MultiSelect } from '@/components/ui/multi-select';
import projetoService from '@/service/movimentos/projetoService';
import { Card, CardContent } from '@/components/ui/card';
import helperService from '@/utils/helperService';
import { SearchIcon, ArrowUpDown, Eye, ListFilter } from 'lucide-react';
import ProjetoColuna from "./components/projeto-coluna";

function Projeto() {
    const projetoResolve = useLoaderData().data;
    const { showToast } = useToast();
    const [isLoading, setIsLoading] = useState(false);
    const [filtroAvancado, setFiltroAvancado] = useState(false);

    const [tags, setTags] = useState([]);
    const [usuariosProjeto, setUsuariosProjeto] = useState([]);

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
                                    <div className="grid grid-flow-col justify-items-center">
                                        <Button  variant="secondary" onClick={() => {
                                            if (filtroAvancado)
                                                setFiltroAvancado(false)
                                            else
                                                setFiltroAvancado(true)
                                        }}>
                                            <ListFilter />
                                        </Button>
                                    </div>
                                    <div className="flex flex-row-reverse col-span-3 place-items-end">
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
                                atividades={null}
                            />
                        ))}
                    </div>
                </div>
            </div>
        </div>
    );
};

export default Projeto;