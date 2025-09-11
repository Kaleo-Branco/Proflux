import React from 'react';
import api from '@/utils/api';
import { useState, useEffect } from 'react';
import { Dialog, DialogClose, DialogContent, DialogDescription, DialogFooter, DialogHeader, DialogTitle, DialogTrigger } from "@/components/ui/dialog"
import { useForm } from 'react-hook-form';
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
    Card,
    CardHeader,
    CardFooter,
    CardTitle,
    CardAction,
    CardDescription,
    CardContent,
} from '@/components/ui/card';
import { Button } from '@/components/ui/button';
import { Input } from '@/components/ui/input';
import { MultiSelect } from '@/components/ui/multi-select';
import { useToast } from '@/context/ToastContext';
import grupoService from '@/service/cadastro/grupoService';
import { Separator } from '@/components/ui/separator';
import { Textarea } from '@/components/ui/textarea';
import helperService from '@/utils/helperService';
import projetoService from '@/service/movimentos/projetoService';
import usuarioService from '@/service/cadastro/usuarioService';
import { CirclePlus, Trash2 } from 'lucide-react';

function FormCadastroProjeto({ projetoId, onClose }) {
    const { showToast } = useToast();
    const [projeto, setProjeto] = useState(null);
    const [isLoading, setIsLoading] = useState(!!projetoId);
    const [gerenteList, setGerenteList] = useState([]);
    const [colunas, setColunas] = useState([]);
    const [colunaNome, setColunaNome] = useState('');

    const formProjeto = useForm({
        defaultValues: {
            titulo: '',
            descricao: '',
            gerentes: [],
            colunas: []
        }
    });

    const adicionarColuna = (e) => {
        e.preventDefault();
        if (!colunaNome.trim()) return;
        setColunas(prev => [
            ...prev,
            { nome: colunaNome.trim(), ordem: prev.length + 1 }
        ]);
        setColunaNome('');
    };

    const removerColuna = (ordem) => {
        setColunas(prev =>
            prev.filter(col => col.ordem !== ordem)
                .map((col, idx) => ({ ...col, ordem: idx + 1 }))
        );
    };

    const salvarProjeto = async (data) => {
        setIsLoading(true);

        const gerentes = data.gerentes.map(id => {
            const gerente = gerenteList.find(g => g.value === id);
            return {
                entidadeGerente: gerente.additionalData.entidadeGerente,
                entidadeId: gerente.additionalData.entidadeId
            };
        });

        const payload = {
            ...data,
            gerentes,
            colunas: colunas
        };

        await projetoService.create(payload)
            .then(response => {
                showToast('success', 'Login realizado com sucesso.')
            })
            .catch(error => {
                showToast('error', 'Erro ao salvar projeto');
            })
            .finally(() => {
                setIsLoading(false);
            })
    };

    useEffect(() => {
        if (projetoId) {

        } else {
            setProjeto(null);
            setIsLoading(false);
        }
    }, [projetoId]);

    useEffect(() => {
        Promise.all([
            usuarioService.getList(),
            grupoService.getList()
        ]).then(([usuarios, grupos]) => {
            setGerenteList([...usuarios.data, ...grupos.data].map((data) => {
                return {
                    label: data.text,
                    value: data.text,
                    additionalData: {
                        entidadeGerente: data.additionalData.tipoEntidade,
                        entidadeId: data.additionalData.id
                    }
                };
            }));
        });
    }, [])

    return (
        <Dialog open={true} onOpenChange={onClose}>
            <DialogContent className="sm:max-w-[800px]">
                <Form {...formProjeto}>
                    <form onSubmit={formProjeto.handleSubmit(salvarProjeto)}>
                        <DialogHeader>
                            <DialogTitle>{projetoId ? 'Editar Projeto' : 'Adicionar Projeto'}</DialogTitle>
                            <DialogDescription>
                                Preencha os dados do projeto.
                            </DialogDescription>
                        </DialogHeader>
                        <div className="grid grid-cols-12 gap-4">
                            <FormField
                                control={formProjeto.control}
                                name="titulo"
                                rules={{ required: 'Título é obrigatório' }}
                                render={({ field }) => (
                                    <FormItem className="col-span-12">
                                        <FormLabel>Nome do Projeto</FormLabel>
                                        <FormControl>
                                            <Input type="text" placeholder="Nome do projeto" {...field} />
                                        </FormControl>
                                    </FormItem>
                                )}
                            />
                            <FormField
                                control={formProjeto.control}
                                name="descricao"
                                render={({ field }) => (
                                    <FormItem className="col-span-12">
                                        <FormLabel>Descrição</FormLabel>
                                        <FormControl>
                                            <Textarea
                                                placeholder="Descrição do projeto"
                                                className="min-h-[80px] resize-none"
                                                {...field}
                                            />
                                        </FormControl>
                                    </FormItem>
                                )}
                            />
                            <div className="col-span-12">
                                <FormField
                                    control={formProjeto.control}
                                    name="gerentes"
                                    render={({ field }) => (
                                        <FormItem>
                                            <FormLabel>Grupo Administrador</FormLabel>
                                            <FormControl>
                                                <MultiSelect
                                                    options={gerenteList}
                                                    onValueChange={field.onChange}
                                                    value={field}
                                                />
                                            </FormControl>
                                        </FormItem>
                                    )}
                                />
                            </div>
                            <Card className="col-span-12">
                                <CardHeader>
                                    <CardTitle className="flex justify-between">
                                        Adicionar Colunas (opcional)
                                    </CardTitle>
                                </CardHeader>
                                <CardContent>
                                    <div className="flex gap-2 mb-4">
                                        <Input
                                            value={colunaNome}
                                            onChange={e => setColunaNome(e.target.value)}
                                            placeholder="Nome da coluna"
                                        />
                                        <Button variant="secondary" onClick={adicionarColuna}>
                                            <CirclePlus size={18} />
                                            Adicionar
                                        </Button>
                                    </div>
                                    <div>
                                        {colunas.length === 0 && (
                                            <span className="text-muted-foreground">Nenhuma coluna adicionada.</span>
                                        )}
                                        {colunas.map(coluna => (
                                            <div key={coluna.ordem} className="flex items-center gap-2 mb-1">
                                                <span className="font-mono w-8">
                                                    {coluna.ordem} -
                                                </span>
                                                <span>{coluna.nome}</span>
                                                <Button
                                                    variant="destructive"
                                                    size="sm"
                                                    onClick={() => removerColuna(coluna.ordem)}
                                                >
                                                    <Trash2 />
                                                </Button>
                                            </div>
                                        ))}
                                    </div>
                                </CardContent>
                            </Card>
                            <Separator className="col-span-12" />
                        </div>
                        <DialogFooter className="col-span-12 mt-4">
                            <DialogClose asChild>
                                <Button variant="outline">Cancelar</Button>
                            </DialogClose>
                            <Button type="submit">
                                Salvar
                            </Button>
                        </DialogFooter>
                    </form>
                </Form>
            </DialogContent>
        </Dialog>
    );
};

export default FormCadastroProjeto;