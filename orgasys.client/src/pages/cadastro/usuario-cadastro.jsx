import React, { useEffect, useState } from 'react';
import { useForm } from 'react-hook-form';
import usuarioService from '@/service/cadastro/usuarioService';
import grupoService from '@/service/cadastro/grupoService';
import { Button } from '@/components/ui/button';
import { useToast } from '@/context/ToastContext';
import { Form, FormField, FormItem, FormLabel, FormControl, FormMessage } from '@/components/ui/form';
import { Input } from '@/components/ui/input';
import { IMaskInput } from "react-imask";
import { Select, SelectTrigger, SelectValue, SelectContent, SelectItem } from '@/components/ui/select';
import { MultiSelect } from '@/components/ui/multi-select';
import helperService from '@/utils/helperService';

export default function UsuarioCadastro({ usuarioId, onSuccess }) {
    const { showToast } = useToast();
    const [estadosBrasil, setEstadosBrasil] = useState([]);
    const [grupoOptions, setGrupoOptions] = useState([]);
    const [loading, setLoading] = useState(false);
    const [selectedGrupos, setSelectedGrupos] = useState([]); // <-- controle dos grupos selecionados

    const formUsuario = useForm({
        defaultValues: {
            nome: '',
            apelido: '',
            funcao: '',
            dataNascimento: '',
            documento: '',
            email: '',
            telefone: '',
            celular: '',
            endereco: '',
            cep: '',
            numero: '',
            cidade: '',
            uf: '',
            bairro: '',
            observacao: '',
            grupoIds: [],
        }
    });

    // Carregar estados e grupos
    useEffect(() => {
        helperService.getEstadosBrasil().then(setEstadosBrasil);
        grupoService.getList().then(res => {
            setGrupoOptions((res.data || []).map(g => ({
                label: g.text,
                value: g.value ? g.value : g.id?.toString() || g.id,
            })));
        });
    }, []);

    // Carregar dados do usuário para edição SOMENTE após grupoOptions carregado
    useEffect(() => {
        if (!usuarioId) {
            formUsuario.reset({
                nome: '',
                apelido: '',
                funcao: '',
                dataNascimento: '',
                documento: '',
                email: '',
                telefone: '',
                celular: '',
                endereco: '',
                cep: '',
                numero: '',
                cidade: '',
                uf: '',
                bairro: '',
                observacao: '',
                grupoIds: [],
            });
            setSelectedGrupos([]);
            return;
        }
        if (grupoOptions.length === 0) return;

        setLoading(true);
        usuarioService.getById(usuarioId)
            .then(res => {
                const data = res.data;
                const grupoIds = Array.isArray(data.grupos)
                    ? data.grupos.map(g => String(g.id))
                    : [];
                setSelectedGrupos(grupoIds);
                formUsuario.reset({
                    ...data,
                    grupoIds,
                    dataNascimento: data.dataNascimento ? data.dataNascimento.substring(0, 10) : '',
                });
            })
            .finally(() => setLoading(false));
        // eslint-disable-next-line
    }, [usuarioId, grupoOptions]);

    const onSubmit = async (data) => {
        const grupoIds = selectedGrupos;
        if (!grupoIds || grupoIds.length === 0) {
            showToast('error', 'Selecione pelo menos um grupo.');
            return;
        }
        try {
            setLoading(true);
            if (usuarioId) {
                await usuarioService.update(usuarioId, {
                    ...data,
                    grupoIds: grupoIds.map(id => parseInt(id, 10)),
                });
                showToast('success', 'Usuário atualizado com sucesso!');
            } else {
                await usuarioService.create({
                    ...data,
                    grupoIds: grupoIds.map(id => parseInt(id, 10)),
                });
                showToast('success', 'Usuário cadastrado com sucesso!');
            }
            if (onSuccess) onSuccess();
        } catch (err) {
            showToast('error', err?.response?.data?.message || 'Erro ao salvar usuário.');
        } finally {
            setLoading(false);
        }
    };

    const handleCancel = (e) => {
        e.preventDefault();
        if (onSuccess) onSuccess(false);
    };

    return (
        <div className="w-full max-w-4xl mx-auto bg-white rounded-lg shadow-lg p-8">
            <h2 className="text-xl font-bold mb-4">
                {usuarioId ? 'Editar Usuário' : 'Cadastro de Usuário'}
            </h2>
            <Form {...formUsuario}>
                <form onSubmit={formUsuario.handleSubmit(onSubmit)} className="space-y-6">
                    <div className="flex flex-col md:flex-row gap-8">
                        <div className="flex-1 space-y-4">
                            <FormField
                                control={formUsuario.control}
                                name="nome"
                                rules={{ required: 'Nome é obrigatório' }}
                                render={({ field }) => (
                                    <FormItem>
                                        <FormLabel>
                                            Nome Completo <span className="text-red-500">*</span>
                                        </FormLabel>
                                        <FormControl>
                                            <Input placeholder="Digite seu nome completo" {...field} />
                                        </FormControl>
                                        <FormMessage />
                                    </FormItem>
                                )}
                            />
                            <FormField
                                control={formUsuario.control}
                                name="apelido"
                                rules={{ required: 'Apelido é obrigatório' }}
                                render={({ field }) => (
                                    <FormItem>
                                        <FormLabel>
                                            Apelido <span className="text-red-500">*</span>
                                        </FormLabel>
                                        <FormControl>
                                            <Input placeholder="Digite seu apelido" {...field} />
                                        </FormControl>
                                        <FormMessage />
                                    </FormItem>
                                )}
                            />
                            <FormField
                                control={formUsuario.control}
                                name="funcao"
                                render={({ field }) => (
                                    <FormItem>
                                        <FormLabel>Função</FormLabel>
                                        <FormControl>
                                            <Input placeholder="Digite a função do usuário" {...field} />
                                        </FormControl>
                                        <FormMessage />
                                    </FormItem>
                                )}
                            />
                            <FormField
                                control={formUsuario.control}
                                name="dataNascimento"
                                render={({ field }) => (
                                    <FormItem>
                                        <FormLabel>
                                            Data de Nascimento
                                        </FormLabel>
                                        <FormControl>
                                            <Input
                                                type="date"
                                                placeholder="Selecione a data de nascimento"
                                                {...field}
                                            />
                                        </FormControl>
                                        <FormMessage />
                                    </FormItem>
                                )}
                            />
                            <div className="flex gap-4">
                                <FormField
                                    control={formUsuario.control}
                                    name="documento"
                                    rules={{ required: 'CPF é obrigatório' }}
                                    render={({ field }) => (
                                        <FormItem className="flex-1">
                                            <FormLabel>
                                                CPF <span className="text-red-500">*</span>
                                            </FormLabel>
                                            <FormControl>
                                                <IMaskInput
                                                    mask="000.000.000-00"
                                                    value={field.value || ""}
                                                    onAccept={(value) => field.onChange(value)}
                                                    className="file:text-foreground placeholder:text-muted-foreground selection:bg-primary selection:text-primary-foreground dark:bg-input/30 border-input flex h-9 w-full min-w-0 rounded-md border bg-transparent px-3 py-1 text-base shadow-xs transition-[color,box-shadow] outline-none file:inline-flex file:h-7 file:border-0 file:bg-transparent file:text-sm file:font-medium disabled:pointer-events-none disabled:cursor-not-allowed disabled:opacity-50 md:text-sm focus-visible:border-ring focus-visible:ring-ring/50 focus-visible:ring-[3px] aria-invalid:ring-destructive/20 dark:aria-invalid:ring-destructive/40 aria-invalid:border-destructive"
                                                    placeholder="999.999.999-99"
                                                    as={Input}
                                                    unmask={true}
                                                />
                                            </FormControl>
                                            <FormMessage />
                                        </FormItem>
                                    )}
                                />
                            </div>
                            <FormField
                                control={formUsuario.control}
                                name="email"
                                rules={{ required: 'Email é obrigatório' }}
                                render={({ field }) => (
                                    <FormItem>
                                        <FormLabel>
                                            Email <span className="text-red-500">*</span>
                                        </FormLabel>
                                        <FormControl>
                                            <Input
                                                placeholder="Digite seu email"
                                                {...field}
                                                disabled={!!usuarioId}
                                            />
                                        </FormControl>
                                        <FormMessage />
                                    </FormItem>
                                )}
                            />
                            <div className="flex gap-4">
                                <FormField
                                    control={formUsuario.control}
                                    name="telefone"
                                    render={({ field }) => (
                                        <FormItem className="flex-1">
                                            <FormLabel>Telefone</FormLabel>
                                            <FormControl>
                                                <IMaskInput
                                                    mask="(00) 0000-0000"
                                                    value={field.value || ""}
                                                    onAccept={(value) => field.onChange(value)}
                                                    className="file:text-foreground placeholder:text-muted-foreground selection:bg-primary selection:text-primary-foreground dark:bg-input/30 border-input flex h-9 w-full min-w-0 rounded-md border bg-transparent px-3 py-1 text-base shadow-xs transition-[color,box-shadow] outline-none file:inline-flex file:h-7 file:border-0 file:bg-transparent file:text-sm file:font-medium disabled:pointer-events-none disabled:cursor-not-allowed disabled:opacity-50 md:text-sm focus-visible:border-ring focus-visible:ring-ring/50 focus-visible:ring-[3px] aria-invalid:ring-destructive/20 dark:aria-invalid:ring-destructive/40 aria-invalid:border-destructive"
                                                    placeholder="(99) 9999-9999"
                                                    as={Input}
                                                    unmask={true}
                                                />
                                            </FormControl>
                                        </FormItem>
                                    )}
                                />
                                <FormField
                                    control={formUsuario.control}
                                    name="celular"
                                    render={({ field }) => (
                                        <FormItem className="flex-1">
                                            <FormLabel>Celular</FormLabel>
                                            <FormControl>
                                                <IMaskInput
                                                    mask="(00) 00000-0000"
                                                    value={field.value || ""}
                                                    onAccept={(value) => field.onChange(value)}
                                                    className="file:text-foreground placeholder:text-muted-foreground selection:bg-primary selection:text-primary-foreground dark:bg-input/30 border-input flex h-9 w-full min-w-0 rounded-md border bg-transparent px-3 py-1 text-base shadow-xs transition-[color,box-shadow] outline-none file:inline-flex file:h-7 file:border-0 file:bg-transparent file:text-sm file:font-medium disabled:pointer-events-none disabled:cursor-not-allowed disabled:opacity-50 md:text-sm focus-visible:border-ring focus-visible:ring-ring/50 focus-visible:ring-[3px] aria-invalid:ring-destructive/20 dark:aria-invalid:ring-destructive/40 aria-invalid:border-destructive"
                                                    placeholder="(99) 99999-9999"
                                                    as={Input}
                                                    unmask={true}
                                                />
                                            </FormControl>
                                        </FormItem>
                                    )}
                                />
                            </div>
                        </div>
                        <div className="flex-1 space-y-4">
                            <FormField
                                control={formUsuario.control}
                                name="endereco"
                                render={({ field }) => (
                                    <FormItem>
                                        <FormLabel>Endereço</FormLabel>
                                        <FormControl>
                                            <Input placeholder="Rua / Avenida / Rodovia" {...field} />
                                        </FormControl>
                                    </FormItem>
                                )}
                            />
                            <div className="flex gap-4">
                                <FormField
                                    control={formUsuario.control}
                                    name="cep"
                                    render={({ field }) => (
                                        <FormItem className="flex-1">
                                            <FormLabel>CEP</FormLabel>
                                            <FormControl>
                                                <IMaskInput
                                                    mask="00000-000"
                                                    value={field.value || ""}
                                                    onAccept={(value) => field.onChange(value)}
                                                    className="file:text-foreground placeholder:text-muted-foreground selection:bg-primary selection:text-primary-foreground dark:bg-input/30 border-input flex h-9 w-full min-w-0 rounded-md border bg-transparent px-3 py-1 text-base shadow-xs transition-[color,box-shadow] outline-none file:inline-flex file:h-7 file:border-0 file:bg-transparent file:text-sm file:font-medium disabled:pointer-events-none disabled:cursor-not-allowed disabled:opacity-50 md:text-sm focus-visible:border-ring focus-visible:ring-ring/50 focus-visible:ring-[3px] aria-invalid:ring-destructive/20 dark:aria-invalid:ring-destructive/40 aria-invalid:border-destructive"
                                                    placeholder="99999-999"
                                                    as={Input}
                                                    unmask={true}
                                                />
                                            </FormControl>
                                        </FormItem>
                                    )}
                                />
                                <FormField
                                    control={formUsuario.control}
                                    name="numero"
                                    render={({ field }) => (
                                        <FormItem className="flex-1">
                                            <FormLabel>Número</FormLabel>
                                            <FormControl>
                                                <Input placeholder="Número" {...field} />
                                            </FormControl>
                                        </FormItem>
                                    )}
                                />
                            </div>
                            <div className="flex gap-4">
                                <FormField
                                    control={formUsuario.control}
                                    name="cidade"
                                    render={({ field }) => (
                                        <FormItem className="flex-1">
                                            <FormLabel>Cidade</FormLabel>
                                            <FormControl>
                                                <Input placeholder="Cidade" {...field} />
                                            </FormControl>
                                        </FormItem>
                                    )}
                                />
                                <FormField
                                    control={formUsuario.control}
                                    name="uf"
                                    render={({ field }) => (
                                        <FormItem className="flex-1">
                                            <FormLabel>Estado</FormLabel>
                                            <Select value={field.value} onValueChange={field.onChange}>
                                                <FormControl>
                                                    <SelectTrigger>
                                                        <SelectValue placeholder="Selecione um estado" />
                                                    </SelectTrigger>
                                                </FormControl>
                                                <SelectContent>
                                                    {estadosBrasil.map((estado) => (
                                                        <SelectItem key={`${estado.value}-${estado.name}`} value={estado.name}>
                                                            {estado.description}
                                                        </SelectItem>
                                                    ))}
                                                </SelectContent>
                                            </Select>
                                        </FormItem>
                                    )}
                                />
                            </div>
                            <FormField
                                control={formUsuario.control}
                                name="bairro"
                                render={({ field }) => (
                                    <FormItem>
                                        <FormLabel>Bairro</FormLabel>
                                        <FormControl>
                                            <Input placeholder="Bairro" {...field} />
                                        </FormControl>
                                    </FormItem>
                                )}
                            />
                            <FormField
                                control={formUsuario.control}
                                name="observacao"
                                render={({ field }) => (
                                    <FormItem>
                                        <FormLabel>Complemento</FormLabel>
                                        <FormControl>
                                            <Input placeholder="Complemento seu endereço" {...field} />
                                        </FormControl>
                                    </FormItem>
                                )}
                            />
                            {/* MultiSelect de grupos obrigatório */}
                            <FormField
                                control={formUsuario.control}
                                name="grupoIds"
                                rules={{ required: selectedGrupos.length === 0 ? 'Selecione pelo menos um grupo' : false }}
                                render={() => (
                                    <FormItem>
                                        <FormLabel>
                                            Grupos <span className="text-red-500">*</span>
                                        </FormLabel>
                                        <FormControl>
                                            <MultiSelect
                                                options={grupoOptions}
                                                defaultValue={selectedGrupos}
                                                onValueChange={setSelectedGrupos}
                                                placeholder="Selecione os grupos"
                                            />
                                        </FormControl>
                                        <FormMessage />
                                    </FormItem>
                                )}
                            />
                        </div>
                    </div>
                    <div className="flex justify-end gap-2">
                        <Button type="button" variant="outline" onClick={handleCancel} disabled={loading}>
                            Cancelar
                        </Button>
                        <Button type="submit" disabled={loading}>
                            {loading ? 'Salvando...' : 'Salvar'}
                        </Button>
                    </div>
                </form>
            </Form>
        </div>
    );
}