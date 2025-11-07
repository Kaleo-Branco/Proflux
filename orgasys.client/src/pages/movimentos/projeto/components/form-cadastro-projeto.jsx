import { Button } from '@/components/ui/button';
import { Card, CardContent, CardHeader, CardTitle } from '@/components/ui/card';
import { Dialog, DialogClose, DialogContent, DialogDescription, DialogFooter, DialogHeader, DialogTitle } from "@/components/ui/dialog";
import { Form, FormControl, FormField, FormItem, FormLabel } from '@/components/ui/form';
import { Input } from '@/components/ui/input';
import { MultiSelect } from '@/components/ui/multi-select';
import { Separator } from '@/components/ui/separator';
import { Textarea } from '@/components/ui/textarea';
import { useToast } from '@/context/ToastContext';
import grupoService from '@/service/cadastro/grupoService';
import usuarioService from '@/service/cadastro/usuarioService';
import projetoService from '@/service/movimentos/projetoService';
import { CirclePlus, Loader2Icon, Trash2, User, Users } from 'lucide-react';
import { useEffect, useState } from 'react';
import { useForm } from 'react-hook-form';

function FormCadastroProjeto({ projetoId, onClose }) {
    const { showToast } = useToast();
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

    useEffect(() => {
        let ignore = false;

        const loadOptions = async () => {
            const [usuarios, grupos] = await Promise.all([
                usuarioService.getList(),
                grupoService.getList()
            ]);

            const options = [...usuarios.data, ...grupos.data].map((data) => {
                const tipoEntidade = data.additionalData?.tipoEntidade;
                const idEntidade = data.additionalData?.id;
                const tipoLower = (tipoEntidade ?? '').toString().toLowerCase();
                const isUsuario = tipoLower === 'usuario' || tipoLower === 'user';
                const Icon = isUsuario ? User : Users;

            return {
                    label: (
                        <span className="inline-flex items-center gap-2">
                            <Icon className="h-4 w-4 text-muted-foreground" />
                            <span>{data.text}</span>
                        </span>
                    ),
                    value: `${tipoEntidade}:${idEntidade}`,
                    additionalData: {
                        entidadeGerente: tipoEntidade,
                        entidadeId: idEntidade,
                        isUsuario
                    }
                };
            });

            if (!ignore) setGerenteList(options);
        };

        const loadProjetoIfEditing = async () => {
            if (!projetoId) return;
            try {
                const resp = await projetoService.getById(projetoId);
                const p = resp?.data ?? {};

                formProjeto.reset({
                    titulo: p.titulo ?? p.nomeProjeto ?? '',
                    descricao: p.descricao ?? '',
                    gerentes: Array.isArray(p.gerenteProjeto)
                        ? p.gerenteProjeto.map(g => `${g.entidadeGerente}:${g.entidadeId}`)
                        : []
                });

                setColunas(
                    (p.colunas ?? []).map((c, idx) => ({
                        nome: c?.nome ?? c?.Nome ?? `Coluna ${idx + 1}`,
                        ordem: Number(c?.ordem ?? c?.Ordem ?? idx + 1)
                    }))
                );
            } catch (err) {
                showToast('error', 'Erro ao carregar dados do projeto.');
            } finally {
                setIsLoading(false);
            }
        };

        (async () => {
            await loadOptions();
            await loadProjetoIfEditing();
        })();

        return () => { ignore = true; };
    }, [projetoId, formProjeto, showToast]);

    const salvarProjeto = async (data) => {
        setIsLoading(true);

        // Constrói gerentes a partir do value `${EntidadeGerente}:${EntidadeId}`
        const gerentes = (data.gerentes ?? []).map(val => {
            const [entidadeGerente, entidadeIdStr] = String(val).split(':');
            return {
                EntidadeGerente: entidadeGerente, // respeita ProjetoUpdateModel
                EntidadeId: Number(entidadeIdStr)
            };
        });

        try {
            if (projetoId) {
                // Update respeitando ProjetoUpdateModel (Titulo, Descricao, Gerentes)
                const updatePayload = {
                    Titulo: (data.titulo ?? '').trim(),
                    Descricao: (data.descricao ?? '').trim(),
                    Gerentes: gerentes
                };
                await projetoService.update(projetoId, updatePayload);
                showToast('success', 'Projeto atualizado com sucesso');
            } else {
                // Create permanece como antes (backend aceita Gerentes/Colunas e mapeia título/descrição)
                const createPayload = {
                    Titulo: (data.titulo ?? '').trim(),
                    Descricao: (data.descricao ?? '').trim(),
                    Gerentes: gerentes,
                    Colunas: colunas
                };
                await projetoService.create(createPayload);
                showToast('success', 'Projeto salvo com sucesso');
            }
            onClose(true);
        } catch (error) {
            showToast('error', projetoId ? 'Erro ao atualizar o projeto.' : 'Erro ao criar o projeto.');
        } finally {
            setIsLoading(false);
        }
    };

    return (
        <Dialog open={true} onOpenChange={() => onClose(false)}>
            <DialogContent className="sm:max-w-[800px]">
                <Form {...formProjeto}>
                    <form onSubmit={formProjeto.handleSubmit(salvarProjeto)}>
                        <DialogHeader>
                            <DialogTitle>{projetoId ? 'Editar Projeto' : 'Adicionar Projeto'}</DialogTitle>
                            <DialogDescription />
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
                                            <FormLabel>Grupos e Usuários Administradores</FormLabel>
                                            <FormControl>
                                                <MultiSelect
                                                    options={gerenteList}
                                                    onValueChange={field.onChange}
                                                    defaultValue={field.value}
                                                    placeholder="Selecione usuários e/ou grupos..."
                                                />
                                            </FormControl>
                                        </FormItem>
                                    )}
                                />
                            </div>
                            {!projetoId && (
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
                            )}
                            <Separator className="col-span-12" />
                        </div>
                        <DialogFooter className="col-span-12 mt-4">
                            <DialogClose asChild>
                                <Button variant="outline" onClick={() => onClose(false)}>Cancelar</Button>
                            </DialogClose>
                            <Button type="submit" disabled={isLoading}>
                                {isLoading ? <Loader2Icon className="animate-spin" /> : null}
                                {projetoId ? 'Salvar alterações' : 'Salvar'}
                            </Button>
                        </DialogFooter>
                    </form>
                </Form>
            </DialogContent>
        </Dialog>
    );
};

export default FormCadastroProjeto;