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
import { Loader2Icon } from 'lucide-react';

function FormCadastroAtividade({ atividadeId, onClose, colunaId, projetoId, open = false }) {
    const { showToast } = useToast();
    const [situacaoAtividade, setSituacaoAtividade] = useState([]);
    const [isLoading, setIsLoading] = useState(false);

    const formAtividade = useForm({
        defaultValues: {
            titulo: '',
            descricao: '',
            pontuacao: '',
            situacaoAtividade: 'AFazer'
        }
    });

    const salvarAtividade = async (data) => {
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
    }, []);

    return (
        <Dialog open={open} onOpenChange={onClose}>
            <DialogContent className="sm:max-w-[1200px]">
                <Form {...formAtividade}>
                    <form onSubmit={formAtividade.handleSubmit(salvarAtividade)}>
                        <DialogHeader>
                            <DialogTitle>{atividadeId ? 'Editar Atividade' : 'Adicionar Atividade'}</DialogTitle>
                            <DialogDescription />
                        </DialogHeader>
                        <div className="grid grid-cols-12 gap-4">
                            <FormField
                                control={formAtividade.control}
                                name="titulo"
                                rules={{ required: 'Título é obrigatório' }}
                                render={({ field }) => (
                                    <FormItem className="col-span-8">
                                        <FormLabel>Título</FormLabel>
                                        <FormControl>
                                            <Input placeholder="Título da atividade" {...field} />
                                        </FormControl>
                                    </FormItem>
                                )}
                            />
                            <FormField
                                control={formAtividade.control}
                                name="situacaoAtividade"
                                render={({ field }) => (
                                    <FormItem className="col-span-4 w-full">
                                        <FormLabel>Situação</FormLabel>
                                        <FormControl>
                                            <Select onValueChange={field.onChange} value={field.value}>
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
                                name="descricao"
                                render={({ field }) => (
                                    <FormItem className="col-span-8">
                                        <FormLabel>Descrição</FormLabel>
                                        <FormControl>
                                            <Textarea
                                                placeholder="Descrição da atividade"
                                                className="min-h-[200px] resize-none"
                                                {...field}
                                            />
                                        </FormControl>
                                    </FormItem>
                                )}
                            />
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