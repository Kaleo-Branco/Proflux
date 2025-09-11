import api from '@/utils/api';
import { useState, useEffect } from 'react';
import { PageHeader } from '@/components/ui/page-header';
import { Input } from '@/components/ui/input';
import { useToast } from '@/context/ToastContext';
import { Button } from '@/components/ui/button';
import { SearchIcon, Plus } from 'lucide-react';
import { useForm } from 'react-hook-form';
import { useNavigate } from 'react-router-dom';
import {
    useFormField,
    Form,
    FormItem,
    FormLabel,
    FormControl,
    FormDescription,
    FormMessage,
    FormField,
} from '@/components/ui/form';
import {
    Select,
    SelectContent,
    SelectGroup,
    SelectItem,
    SelectLabel,
    SelectScrollDownButton,
    SelectScrollUpButton,
    SelectSeparator,
    SelectTrigger,
    SelectValue,
} from '@/components/ui/select';
import {
    Card,
    CardHeader,
    CardFooter,
    CardTitle,
    CardAction,
    CardDescription,
    CardContent,
} from '@/components/ui/card';
import helperService from '@/utils/helperService';
import projetoService from '@/service/movimentos/projetoService';
import FormCadastroProjeto from './components/form-cadastro-projeto';

function ProjetoLista() {
    const navigate = useNavigate();
    const showToast = useToast();
    const [isLoading, setIsLoading] = useState(false);
    const [situacaoProjeto, setSituacaoProjeto] = useState([]);
    const [abrirModalProjeto, setAbrirModalProjeto] = useState(false);
    const [projetoIdParaEditar, setProjetoIdParaEditar] = useState(null);

    const formBuscaProjetos = useForm({
        defaultValues: {
            nomeProjeto: '',
            situacao: '',
            dataInicio: '',
            dataFim: ''
        }
    });

    const buscaProjetos = async () => {

    };

    const handleNovoProjeto = () => {
        setProjetoIdParaEditar(null);
        setAbrirModalProjeto(true);
    };

    const handleEditarProjeto = (id) => {
        setProjetoIdParaEditar(id);
        setAbrirModalProjeto(true);
    };

    useEffect(() => {
        helperService.getSituacaoProjeto().then(function (response) {
            setSituacaoProjeto(response.data);
        });
    }, []);

    return (
        <div>
            <PageHeader
                title="Projetos"
                breadcrumbs={[
                    { label: "Início", to: "/home" },
                    { label: "Movimentos" },
                    { label: "Projetos", active: true }
                ]}
                action={
                    <Button onClick={handleNovoProjeto}>
                        <Plus className="mr-2 h-4 w-4"/>
                        Adicionar Projeto
                    </Button>
                }
            />
            {abrirModalProjeto && (
                <FormCadastroProjeto
                    projetoId={projetoIdParaEditar}
                    onClose={() => setAbrirModalProjeto(false)}
                />
            )}
            <div className="flex grid grid-cols-12 gap-4 p-4">
                <Card className="col-span-12">
                    <Form {...formBuscaProjetos}>
                        <form onSubmit={formBuscaProjetos.handleSubmit(buscaProjetos)}>
                            <CardContent>
                                <div className="grid grid-cols-12 gap-4">
                                    <FormField
                                        control={formBuscaProjetos.control}
                                        name="nomeProjeto"
                                        render={({ field }) => (
                                            <FormItem className="col-span-4">
                                                <FormLabel>Nome do Projeto</FormLabel>
                                                <FormControl>
                                                    <Input type="text" placeholder="Nome do projeto" {...field} />
                                                </FormControl>
                                            </FormItem>
                                        )}
                                    />
                                    <FormField
                                        control={formBuscaProjetos.control}
                                        name="situacao"
                                        render={({ field }) => (
                                            <FormItem className="col-span-2 w-full">
                                                <FormLabel>Situacao</FormLabel>
                                                <Select value={field.value} onValueChange={field.onChange}>
                                                    <FormControl>
                                                        <SelectTrigger className="w-full">
                                                            <SelectValue placeholder="Selecione..." />
                                                        </SelectTrigger>
                                                    </FormControl>
                                                    <SelectContent>
                                                        {situacaoProjeto.map((situacao) => (
                                                            <SelectItem key={`${situacao.value}-${situacao.name}`} value={situacao.name}>
                                                                {situacao.description}
                                                            </SelectItem>
                                                        ))}
                                                    </SelectContent>
                                                </Select>
                                            </FormItem>
                                        )}
                                    />
                                    <FormField
                                        control={formBuscaProjetos.control}
                                        name="dataInicio"
                                        render={({ field }) => (
                                            <FormItem className="col-span-2">
                                                <FormLabel>Data Inicio</FormLabel>
                                                <FormControl>
                                                    <Input type="date" {...field} />
                                                </FormControl>
                                            </FormItem>
                                        )}
                                    />
                                    <FormField
                                        control={formBuscaProjetos.control}
                                        name="dataFim"
                                        render={({ field }) => (
                                            <FormItem className="col-span-2">
                                                <FormLabel>Data Final</FormLabel>
                                                <FormControl>
                                                    <Input type="date" {...field} />
                                                </FormControl>
                                            </FormItem>
                                        )}
                                    />
                                    <div className="flex flex-row-reverse col-span-2 place-items-end">
                                        <Button type="submit" disabled={isLoading}>
                                            <SearchIcon className="mr-2 h-4 w-4" />
                                            {isLoading ? 'Buscando...' : 'Buscar'}
                                        </Button>
                                    </div>
                                </div>
                            </CardContent>
                        </form>
                    </Form>
                </Card>
            </div>
        </div>
    );
}

export default ProjetoLista;