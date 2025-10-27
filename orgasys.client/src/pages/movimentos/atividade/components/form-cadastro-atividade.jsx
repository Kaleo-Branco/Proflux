import { useState, useEffect } from 'react';
import { useForm } from 'react-hook-form';
import { useToast } from '@/context/ToastContext';
import { Form, FormControl, FormField, FormItem, FormLabel } from '@/components/ui/form';
import { Input } from '@/components/ui/input';
import { Button } from '@/components/ui/button';
import { Textarea } from '@/components/ui/textarea';
import { Dialog, DialogClose, DialogContent, DialogDescription, DialogFooter, DialogHeader, DialogTitle } from '@/components/ui/dialog';
import { Select, SelectContent, SelectItem, SelectTrigger, SelectValue } from '@/components/ui/select';
import helperService from '@/utils/helperService';
import usuarioService from '@/service/cadastro/usuarioService';
import atividadeService from '@/service/movimentos/atividadeService';
import { Loader2Icon } from 'lucide-react';

function FormCadastroAtividade({ atividadeId, onClose, colunaId, projetoId, open = false }) {
    const { showToast } = useToast();
    const [situacaoAtividade, setSituacaoAtividade] = useState([]);
    const [prioridades, setPrioridades] = useState([]);
    const [isLoading, setIsLoading] = useState(false);

    const [participantesProjeto, setParticipantesProjeto] = useState([]);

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

    const salvarAtividade = async (data) => {
        setIsLoading(true);

        // translate selected text to id if needed
        data.usuarioResponsavelId = participantesProjeto.find(p => p.text === data.usuarioResponsavelId)?.id || null;

        try {
            const response = await atividadeService.create(data);
            showToast('success', 'Atividade adicionada com sucesso.');
            // notify parent (saved = true) and close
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
            showToast('error', error?.message || 'Erro ao adicionar atividade.');
        } finally {
            setIsLoading(false);
        }
    };

    useEffect(() => {
        helperService.getSituacaoAtividade()
            .then(response => {
                setSituacaoAtividade(response.data || [])
            })
            .catch(error => {
                showToast({
                    title: 'Erro ao carregar situações',
                    description: error.message,
                    variant: 'destructive'
                });
            });

        helperService.getPriotidadeTarefa()
            .then(response => {
                setPrioridades(response.data || [])
            })
            .catch(error => {
                showToast({
                    title: 'Erro ao carregar prioridades',
                    description: error.message,
                    variant: 'destructive'
                });
            });

        usuarioService.getParticipantesDoProjeto(projetoId)
            .then(response => {
                setParticipantesProjeto(response.data || []);                
            })
            .catch(() => {
                setParticipantesProjeto([]);
            });
    }, [projetoId]);

    return (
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
                                                <Input placeholder="Título da atividade" {...field} value={field.value ?? ''} />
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
                                                <Input type="date" {...field} value={field.value ?? ''} />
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
                                                <Select onValueChange={field.onChange} value={field.value ?? ''}>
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
                                                <Select onValueChange={field.onChange} value={field.value ?? ''}>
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
                                                <Input type="number" placeholder="Pontuação" {...field} value={field.value ?? ''} />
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
                                                <Select onValueChange={field.onChange} value={field.value ?? ''}>
                                                    <SelectTrigger className="w-full">
                                                        <SelectValue />
                                                    </SelectTrigger>
                                                    <SelectContent>
                                                        {participantesProjeto.map((participante) => (
                                                            <SelectItem key={`${participante.id}-${participante.text}`} value={participante.text}>
                                                                {participante.text}
                                                            </SelectItem>
                                                        ))}
                                                    </SelectContent>
                                                </Select>
                                            </FormControl>
                                        </FormItem>
                                    )}
                                />
                            </div>
                        </div>
                        <DialogFooter className="col-span-12 mt-4">
                            <DialogClose asChild>
                                <Button variant="outline" onClick={() => onClose(false)}>Cancelar</Button>
                            </DialogClose>
                            <Button type="submit" disabled={isLoading}>
                                {isLoading ? <Loader2Icon className="animate-spin" /> : null}
                                Salvar
                            </Button>
                        </DialogFooter>
                    </form>
                </Form>
            </DialogContent>
        </Dialog>
    );
};

export default FormCadastroAtividade;