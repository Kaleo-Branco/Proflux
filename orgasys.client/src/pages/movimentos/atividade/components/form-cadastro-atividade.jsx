import { useState, useEffect } from 'react';
import { useForm } from 'react-hook-form';
import { useToast } from '@/context/ToastContext';
import { Form, FormControl, FormField, FormItem, FormLabel } from '@/components/ui/form';
import { Input } from '@/components/ui/input';
import { Button } from '@/components/ui/button';
import { Textarea } from '@/components/ui/textarea';
import { Dialog, DialogContent, DialogDescription, DialogFooter, DialogHeader, DialogTitle, DialogClose } from '@/components/ui/dialog';
import { Select, SelectContent, SelectItem, SelectTrigger, SelectValue } from '@/components/ui/select';
import helperService from '@/utils/helperService';
import usuarioService from '@/service/cadastro/usuarioService';
import atividadeService from '@/service/movimentos/atividadeService';
import { Loader2Icon, X, Trash2 } from 'lucide-react';
import PropTypes from 'prop-types';

function FormCadastroAtividade({ atividadeId, onClose, colunaId, projetoId, open = false, canEditActivity = true, participantesProjeto: participantesProp, situacaoAtividade: situacaoProp, prioridades: prioridadesProp }) {
    const { showToast } = useToast();
    const [situacaoAtividade, setSituacaoAtividade] = useState(situacaoProp ?? []);
    const [prioridades, setPrioridades] = useState(prioridadesProp ?? []);
    const [isLoading, setIsLoading] = useState(false);
    const [isDeleting, setIsDeleting] = useState(false);
    const [confirmDeleteOpen, setConfirmDeleteOpen] = useState(false);

    const [participantesProjeto, setParticipantesProjeto] = useState(participantesProp ?? []);

    const formAtividade = useForm({
        defaultValues: {
            titulo: '',
            descricao: '',
            criteriosAvaliacao: '',
            atividadePaiId: null,
            situacao: 'AFazer',
            prioridade: 'Media',
            pontuacao: undefined,
            usuarioResponsavelId: undefined,
            dataPrazo: undefined,
            ordem: undefined,
            colunaId: colunaId,
            projetoId: projetoId
        }
    });

    // keep local state in sync if parent updates props (e.g., reloadProject)
    useEffect(() => { if (Array.isArray(situacaoProp)) setSituacaoAtividade(situacaoProp); }, [situacaoProp]);
    useEffect(() => { if (Array.isArray(prioridadesProp)) setPrioridades(prioridadesProp); }, [prioridadesProp]);
    useEffect(() => { if (Array.isArray(participantesProp)) setParticipantesProjeto(participantesProp); }, [participantesProp]);

    const toInputDate = (value) => {
        if (!value) return undefined;
        const d = new Date(value);
        if (isNaN(d.getTime())) return undefined;
        const yyyy = d.getFullYear();
        const mm = String(d.getMonth() + 1).padStart(2, '0');
        const dd = String(d.getDate()).padStart(2, '0');
        return `${yyyy}-${mm}-${dd}`;
    };

    const carregarAtividadeParaEdicao = async (id) => {
        setIsLoading(true);
        try {
            const resp = await atividadeService.getById(id);
            const data = resp.data || {};
            // map response to form fields; usuarioResponsavelId deve ser string para casar com Select
            formAtividade.reset({
                titulo: data.titulo ?? '',
                descricao: data.descricao ?? '',
                criteriosAvaliacao: data.criteriosAvaliacao ?? '',
                atividadePaiId: data.atividadePaiId ?? null,
                situacao: data.situacao ?? 'AFazer',
                prioridade: data.prioridade ?? 'Media',
                pontuacao: data.pontuacao ?? undefined,
                usuarioResponsavelId: data.usuarioResponsavelId != null ? String(data.usuarioResponsavelId) : undefined,
                // convert backend date/time (ISO) to yyyy-MM-dd for <input type="date">
                dataPrazo: toInputDate(data.dataPrazo) ?? undefined,
                ordem: data.ordem ?? undefined,
                colunaId: data.colunaId ?? colunaId,
                projetoId: data.projetoId ?? projetoId
            });
        } catch (error) {
            showToast('error', 'Erro ao carregar atividade para edição.');
        } finally {
            setIsLoading(false);
        }
    };

    const salvarAtividade = async (data) => {
        if (!canEditActivity) {
            showToast('error', 'Sem permissão para editar atividades deste projeto.');
            return;
        }

        setIsLoading(true);

        // ensure usuarioResponsavelId is a number or null
        data.usuarioResponsavelId = data.usuarioResponsavelId ? Number(data.usuarioResponsavelId) : null;

        // convert dataPrazo from "yyyy-mm-dd" (input) to ISO string expected by backend
        if (data.dataPrazo) {
            try {
                // if already contains T assume ISO; otherwise convert to ISO at midnight UTC
                if (String(data.dataPrazo).includes('T')) {
                    // keep as-is
                } else {
                    const iso = new Date(data.dataPrazo);
                    if (!isNaN(iso.getTime())) {
                        data.dataPrazo = iso.toISOString();
                    }
                }
            } catch {
                // leave value as-is if conversion fails
            }
        } else {
            data.dataPrazo = null;
        }

        try {
            if (atividadeId) {
                await atividadeService.update(atividadeId, data);
                showToast('success', 'Atividade atualizada com sucesso.');
            } else {
                const response = await atividadeService.create(data);
                showToast('success', 'Atividade adicionada com sucesso.');
            }

            if (typeof onClose === 'function') onClose(true);
            formAtividade.reset({
                titulo: '',
                descricao: '',
                criteriosAvaliacao: '',
                atividadePaiId: null,
                situacao: 'AFazer',
                prioridade: 'Media',
                pontuacao: undefined,
                usuarioResponsavelId: undefined,
                dataPrazo: undefined,
                ordem: undefined,
                colunaId: colunaId,
                projetoId: projetoId
            });
        } catch (error) {
            showToast('error', error?.message || 'Erro ao salvar atividade.');
        } finally {
            setIsLoading(false);
        }
    };

    const handleDeleteConfirmed = async () => {
        if (!atividadeId || !canEditActivity) return;
        setIsDeleting(true);
        try {
            await atividadeService.delete(atividadeId);
            showToast('success', 'Atividade removida com sucesso.');
            // close confirm dialog first, then close edit dialog (parent)
            setConfirmDeleteOpen(false);
            if (typeof onClose === 'function') onClose(true);
        } catch (err) {
            console.error(err);
            showToast('error', 'Erro ao remover a atividade.');
        } finally {
            setIsDeleting(false);
        }
    };

    //// Fetch only when props were not provided (fallback), avoiding repeated calls when parent supplies data
    //useEffect(() => {
    //    const shouldLoadEnums = (!Array.isArray(situacaoProp) || situacaoProp.length === 0) || (!Array.isArray(prioridadesProp) || prioridadesProp.length === 0);
    //    const shouldLoadParticipantes = (!Array.isArray(participantesProp) || participantesProp.length === 0);

    //    if (!shouldLoadEnums && !shouldLoadParticipantes) return;

    //    if (shouldLoadEnums) {
    //        helperService.getSituacaoAtividade()
    //            .then(response => {
    //                setSituacaoAtividade(response.data || [])
    //            })
    //            .catch(error => {
    //                showToast({
    //                    title: 'Erro ao carregar situações',
    //                    description: error.message,
    //                    variant: 'destructive'
    //                });
    //            });

    //        helperService.getPriotidadeTarefa()
    //            .then(response => {
    //                setPrioridades(response.data || [])
    //            })
    //            .catch(error => {
    //                showToast({
    //                    title: 'Erro ao carregar prioridades',
    //                    description: error.message,
    //                    variant: 'destructive'
    //                });
    //            });
    //    }

    //    if (shouldLoadParticipantes) {
    //        usuarioService.getParticipantesDoProjeto(projetoId)
    //            .then(response => {
    //                setParticipantesProjeto(response.data || []);                
    //            })
    //            .catch(() => {
    //                setParticipantesProjeto([]);
    //            });
    //    }
    //}, [projetoId, situacaoProp, prioridadesProp, participantesProp, showToast]);

    // Carrega as atividade para editar elas
    useEffect(() => {
        if (atividadeId && open) {
            carregarAtividadeParaEdicao(atividadeId);
        } else if (!atividadeId && open) {
            formAtividade.reset({
                titulo: '',
                descricao: '',
                criteriosAvaliacao: '',
                atividadePaiId: null,
                situacao: 'AFazer',
                prioridade: 'Media',
                pontuacao: undefined,
                usuarioResponsavelId: undefined,
                dataPrazo: undefined,
                ordem: undefined,
                colunaId: colunaId,
                projetoId: projetoId
            });
        }
    }, [atividadeId, open, colunaId, projetoId]);

    return (
        <>
            <Dialog open={open} onOpenChange={onClose}>
                <DialogContent className="sm:max-w-[1200px]">
                    <Form {...formAtividade}>
                        <form onSubmit={formAtividade.handleSubmit(salvarAtividade)}>
                            <DialogHeader>
                                <DialogTitle>{atividadeId ? 'Editar Atividade' : 'Adicionar Atividade'}</DialogTitle>
                                <DialogDescription />
                            </DialogHeader>
                            <div className="grid grid-cols-1 sm:grid-cols-12 gap-4 items-start">
                                <div className="sm:col-span-8 col-span-12 flex flex-col gap-4">
                                    <FormField
                                        control={formAtividade.control}
                                        name="titulo"
                                        rules={{ required: 'Título é obrigatório' }}
                                        render={({ field }) => (
                                            <FormItem>
                                                <FormLabel>Título</FormLabel>
                                                <FormControl>
                                                    <Input placeholder="Título da atividade" {...field} value={field.value ?? ''} disabled={!canEditActivity} />
                                                </FormControl>
                                            </FormItem>
                                        )}
                                    />
                                    <FormField
                                        control={formAtividade.control}
                                        name="descricao"
                                        render={({ field }) => (
                                            <FormItem>
                                                <FormLabel>Descrição</FormLabel>
                                                <FormControl>
                                                    <Textarea
                                                        placeholder="Descrição da atividade"
                                                        className="min-h-[200px] resize-none"
                                                        {...field}
                                                        value={field.value ?? ''}
                                                        disabled={!canEditActivity}
                                                    />
                                                </FormControl>
                                            </FormItem>
                                        )}
                                    />

                                    <FormField
                                        control={formAtividade.control}
                                        name="criteriosAvaliacao"
                                        render={({ field }) => (
                                            <FormItem>
                                                <FormLabel>Critérios de Avaliação</FormLabel>
                                                <FormControl>
                                                    <Textarea
                                                        placeholder="Critérios de Avaliação da atividade"
                                                        className="min-h-[200px] resize-none"
                                                        {...field}
                                                        value={field.value ?? ''}
                                                        disabled={!canEditActivity}
                                                    />
                                                </FormControl>
                                            </FormItem>
                                        )}
                                    />
                                </div>
                                <div className="sm:col-span-4 col-span-12 w-full flex flex-col gap-4">
                                    <FormField
                                        control={formAtividade.control}
                                        name="dataPrazo"
                                        render={({ field }) => (
                                            <FormItem className="col-span-2">
                                                <FormLabel>Data Prazo</FormLabel>
                                                <FormControl>
                                                    <Input type="date" {...field} value={field.value ?? ''} disabled={!canEditActivity} />
                                                </FormControl>
                                            </FormItem>
                                        )}
                                    />
                                    <FormField
                                        control={formAtividade.control}
                                        name="situacao"
                                        render={({ field }) => (
                                            <FormItem>
                                                <FormLabel>Situação</FormLabel>
                                                <FormControl>
                                                    <Select onValueChange={field.onChange} value={field.value ?? ''} disabled={!canEditActivity}>
                                                        <SelectTrigger className="w-full">
                                                            <SelectValue />
                                                        </SelectTrigger>
                                                        <SelectContent>
                                                            {situacaoAtividade.map((situacao) => (
                                                                <SelectItem key={`${situacao.value}-${situacao.name}`} value={situacao.name}>
                                                                    {situacao.description}
                                                                </SelectItem>
                                                            ))}
                                                        </SelectContent>
                                                    </Select>
                                                </FormControl>
                                            </FormItem>
                                        )}
                                    />
                                    <FormField
                                        control={formAtividade.control}
                                        name="prioridade"
                                        render={({ field }) => (
                                            <FormItem>
                                                <FormLabel>Prioridade</FormLabel>
                                                <FormControl>
                                                    <Select onValueChange={field.onChange} value={field.value ?? ''} disabled={!canEditActivity}>
                                                        <SelectTrigger className="w-full">
                                                            <SelectValue />
                                                        </SelectTrigger>
                                                        <SelectContent>
                                                            {prioridades.map((prioridade) => (
                                                                <SelectItem key={`${prioridade.value}-${prioridade.name}`} value={prioridade.name}>
                                                                    {prioridade.description}
                                                                </SelectItem>
                                                            ))}
                                                        </SelectContent>
                                                    </Select>
                                                </FormControl>
                                            </FormItem>
                                        )}
                                    />
                                    <FormField
                                        control={formAtividade.control}
                                        name="pontuacao"
                                        render={({ field }) => (
                                            <FormItem>
                                                <FormLabel>Pontuação</FormLabel>
                                                <FormControl>
                                                    <Input type="number" placeholder="Pontuação" {...field} value={field.value ?? ''} disabled={!canEditActivity} />
                                                </FormControl>
                                            </FormItem>
                                        )}
                                    />
                                    <FormField
                                        control={formAtividade.control}
                                        name="usuarioResponsavelId"
                                        render={({ field }) => (
                                            <FormItem>
                                                <FormLabel>Usuário Responsável</FormLabel>
                                                <FormControl>
                                                    <div className="flex items-center gap-2">
                                                        <Select onValueChange={field.onChange} value={field.value ?? undefined} disabled={!canEditActivity}>
                                                            <SelectTrigger className="w-full">
                                                                <SelectValue />
                                                            </SelectTrigger>
                                                            <SelectContent>
                                                                {participantesProjeto.map((participante) => (
                                                                    <SelectItem key={`${participante.id}-${participante.text}`} value={String(participante.id)}>
                                                                        {participante.text}
                                                                    </SelectItem>
                                                                ))}
                                                            </SelectContent>
                                                        </Select>

                                                        {/* Clear button: remove selected responsible user */}
                                                        <button
                                                            type="button"
                                                            onClick={(e) => {
                                                                e.stopPropagation();
                                                                e.preventDefault();
                                                                formAtividade.setValue('usuarioResponsavelId', undefined, { shouldDirty: true });
                                                            }}
                                                            title="Remover responsável"
                                                            aria-label="Remover responsável"
                                                            className="inline-flex items-center justify-center h-8 w-8 rounded-md text-rose-600 hover:bg-rose-50"
                                                        >
                                                            <X className="h-4 w-4" />
                                                        </button>
                                                    </div>
                                                </FormControl>
                                            </FormItem>
                                        )}
                                    />
                                </div>
                            </div>
                            <DialogFooter className="col-span-12 mt-4 flex items-center gap-2">
                                {/* Delete button (only when editing an existing activity) */}
                                {atividadeId && (
                                    <Button
                                        type="button"
                                        variant="destructive"
                                        onClick={(e) => { e.stopPropagation(); e.preventDefault(); setConfirmDeleteOpen(true); }}
                                        disabled={isDeleting || !canEditActivity}
                                    >
                                        {isDeleting ? <Loader2Icon className="animate-spin mr-2" /> : <Trash2 className="mr-2 h-4 w-4" />}
                                        Excluir
                                    </Button>
                                )}

                                <DialogClose asChild>
                                    <Button variant="outline" onClick={() => onClose(false)}>Cancelar</Button>
                                </DialogClose>

                                <Button type="submit" disabled={isLoading || !canEditActivity}>
                                    {isLoading ? <Loader2Icon className="animate-spin" /> : null}
                                    Salvar
                                </Button>
                            </DialogFooter>
                        </form>
                    </Form>
                </DialogContent>
            </Dialog>
            {/* Confirm delete dialog */}
            <Dialog open={confirmDeleteOpen} onOpenChange={setConfirmDeleteOpen}>
                <DialogContent>
                    <DialogHeader>
                        <DialogTitle>Confirma exclusão</DialogTitle>
                        <DialogDescription>Tem certeza que deseja excluir essa atividade? Esta ação não pode ser desfeita.</DialogDescription>
                    </DialogHeader>
                    <DialogFooter>
                        <DialogClose asChild>
                            <Button variant="ghost" onClick={() => setConfirmDeleteOpen(false)}>Cancelar</Button>
                        </DialogClose>
                        <Button variant="destructive" onClick={handleDeleteConfirmed} disabled={isDeleting || !canEditActivity}>
                            {isDeleting ? <Loader2Icon className="animate-spin mr-2" /> : <Trash2 className="mr-2 h-4 w-4" />}
                            Excluir
                        </Button>
                    </DialogFooter>
                </DialogContent>
            </Dialog>
        </>
    );
};

FormCadastroAtividade.propTypes = {
    atividadeId: PropTypes.oneOfType([PropTypes.number, PropTypes.string]),
    onClose: PropTypes.func,
    colunaId: PropTypes.oneOfType([PropTypes.number, PropTypes.string]),
    projetoId: PropTypes.oneOfType([PropTypes.number, PropTypes.string]),
    open: PropTypes.bool,
    canEditActivity: PropTypes.bool,
    participantesProjeto: PropTypes.array,
    situacaoAtividade: PropTypes.array,
    prioridades: PropTypes.array,
};

export default FormCadastroAtividade;