import React, { useEffect, useState, useRef } from "react";
import { Button } from "@/components/ui/button";
import { Sheet, SheetClose, SheetContent, SheetDescription, SheetFooter, SheetHeader, SheetTitle, SheetTrigger } from "@/components/ui/sheet";
import { Form, FormControl, FormField, FormItem, FormLabel } from '@/components/ui/form';
import { useForm } from 'react-hook-form';
import { MultiSelect } from '@/components/ui/multi-select';
import { UserRoundPlus } from 'lucide-react';
import usuarioService from "@/service/cadastro/usuarioService";
import grupoService from "@/service/cadastro/grupoService";
import projetoService from "@/service/movimentos/projetoService";
import participanteProjetoService from "@/service/movimentos/participanteProjetoService";
import { useToast } from "@/context/ToastContext";

export default function AdicionarParticipanteProjetoSheet({ onSave, projetoId, gerentesProjeto, empresaId }) {
    const [isLoading, setIsLoading] = useState(false);
    const [sheetOpen, setSheetOpen] = useState(false);
    const obsRef = useRef(null);
    const { showToast } = useToast();

    const [usuarioLista, setUsuarioLista] = useState([]);
    const [grupoLista, setGrupoLista] = useState([]);

    const [grupoDataPicker, setGrupoDataPicker] = useState([]);
    const [usuarioDataPicker, setUsuarioDataPicker] = useState([]);

    const formParticipante = useForm({
        defaultValues: {
            usuarios: [],
            grupos: [],
        }
    });

    const loadOptionsAndSelections = async () => {
        try {
            // Busca em paralelo usuarios, grupos e participantes do projeto
            const [usuariosResp, gruposResp, participantes] = await Promise.all([
                usuarioService.getList(),
                grupoService.getList(),
                participanteProjetoService.getListByProjeto(projetoId)
            ]);

            // usuarios e grupos do servidor (response.data em cada serviço)
            const usuarios = (usuariosResp.data || []).filter(usuario =>
                !(gerentesProjeto || []).some(gerente =>
                    gerente.entidadeGerente === 'Usuario' && gerente.entidadeId === usuario.id
                )
            );

            const grupos = (gruposResp.data || []).filter(grupo =>
                !(gerentesProjeto || []).some(gerente =>
                    gerente.entidadeGerente === 'GrupoPermissa' && gerente.entidadeId === grupo.id
                )
            );

            setUsuarioLista(usuarios);
            setGrupoLista(grupos);

            // Agora usamos value numérico (id) em vez de text
            setUsuarioDataPicker(usuarios.map(usuario => ({
                label: usuario.text,
                value: usuario.id,
            })));

            setGrupoDataPicker(grupos.map(grupo => ({
                label: grupo.text,
                value: grupo.id,
            })));

            // Processa participantes para preencher seleções usando additionalData
            const participantesList = participantes || [];

            const selectedUsuarioIds = [];
            const selectedGrupoIds = [];

            participantesList.forEach(p => {
                const additional = p.additionalData ?? {};
                const entidadeId = additional.entidadeId;
                const tipo = (additional.tipoEntidade ?? "").toString();

                if (!entidadeId || !tipo) return;

                if (tipo.toLowerCase().includes('usuario')) {
                    const match = usuarios.find(u => Number(u.id) === Number(entidadeId));
                    if (match && match.id != null) selectedUsuarioIds.push(match.id);
                } else if (tipo.toLowerCase().includes('grup')) {
                    const match = grupos.find(g => Number(g.id) === Number(entidadeId));
                    if (match && match.id != null) selectedGrupoIds.push(match.id);
                }
            });

            // Define valores selecionados no form — agora são arrays de ids numéricos
            formParticipante.setValue('usuarios', [...new Set(selectedUsuarioIds)]);
            formParticipante.setValue('grupos', [...new Set(selectedGrupoIds)]);
        } catch (error) {
            showToast('error', error?.response?.data?.message || 'Erro ao carregar opções/participantes.');
        }
    };

    const handleSheetChange = (isOpen) => {
        setSheetOpen(isOpen);
        if (!isOpen) {
            formParticipante.reset();
            if (obsRef.current) obsRef.current.value = "";
        } else {
            // Ao abrir, carrega usuários, grupos e participantes do projeto e preenche os multiselects
            loadOptionsAndSelections();
        }
    };

    const handleSalvar = async (data) => {
        setIsLoading(true);
        try {
            const usuarioPayload = (data.usuarios || []).map(id => {
                const usuario = usuarioLista.find(u => Number(u.id) === Number(id));
                return usuario ? { id: usuario.id, text: usuario.text } : null;
            }).filter(Boolean);

            const grupoPayload = (data.grupos || []).map(id => {
                const grupo = grupoLista.find(g => Number(g.id) === Number(id));
                return grupo ? { id: grupo.id, text: grupo.text } : null;
            }).filter(Boolean);

            const participantes = [
                ...usuarioPayload.map(usuario => ({
                    EmpresaId: empresaId,
                    TipoEntidade: 'Usuario',
                    EntidadeId: usuario.id,
                    ProjetoId: projetoId
                })),
                ...grupoPayload.map(grupo => ({
                    EmpresaId: empresaId,
                    TipoEntidade: 'GrupoPermissa',
                    EntidadeId: grupo.id,
                    ProjetoId: projetoId
                }))
            ];

            await projetoService.salvarParticipantes(projetoId, participantes);
            showToast('success', 'Participantes adicionados com sucesso.');
            onSave();
            handleSheetChange(false);
        } catch (error) {
            showToast('error', error?.response?.data?.message || 'Erro ao adicionar participantes.');
        } finally {
            setIsLoading(false);
        }
    };

    // Mantém pré-carregamento opcional; seleção final é feita ao abrir pelo loadOptionsAndSelections
    useEffect(() => {
        usuarioService.getList()
            .then(response => {
                const filtered = (response.data || []).filter(usuario =>
                    !(gerentesProjeto || []).some(gerente =>
                        gerente.entidadeGerente === 'Usuario' && gerente.entidadeId === usuario.id
                    )
                );
                setUsuarioLista(filtered);
                setUsuarioDataPicker(filtered.map(usuario => ({
                    label: usuario.text,
                    value: usuario.id,
                })));
            })
            .catch((error) => {
                showToast('error', error?.response?.data?.message || 'Erro ao obter usuários.');
            });

        grupoService.getList()
            .then(response => {
                const filtered = (response.data || []).filter(grupo =>
                    !(gerentesProjeto || []).some(gerente =>
                        gerente.entidadeGerente === 'GrupoPermissa' && gerente.entidadeId === grupo.id
                    )
                );
                setGrupoLista(filtered);
                setGrupoDataPicker(filtered.map(grupo => ({
                    label: grupo.text,
                    value: grupo.id,
                })));
            })
            .catch((error) => {
                showToast('error', error?.response?.data?.message || 'Erro ao obter grupos.');
            });
    }, []);

    return (
        <Sheet open={sheetOpen} onOpenChange={handleSheetChange}>
            <SheetTrigger asChild>
                <Button><UserRoundPlus/></Button>
            </SheetTrigger>
            <SheetContent>
                <div className="flex justify-between items-center">
                    <SheetHeader>
                        <SheetTitle>Adicionar Participante ao Projeto</SheetTitle>
                        <SheetDescription>
                            Selecione um usuário ou grupo para adicioná‑lo como participante deste projeto.
                        </SheetDescription>
                    </SheetHeader>
                </div>

                <div className="grid flex-1 auto-rows-min gap-6 px-4">
                    <Form {...formParticipante}>
                        <form onSubmit={formParticipante.handleSubmit(handleSalvar)} className="grid gap-6">
                            <div className="grid gap-3">
                                <FormField
                                    control={formParticipante.control}
                                    name="usuarios"
                                    render={({ field }) => (
                                        <FormItem>
                                            <FormLabel>Usuários</FormLabel>
                                            <FormControl>
                                                <MultiSelect
                                                    defaultValue={field.value}
                                                    onValueChange={field.onChange}
                                                    options={usuarioDataPicker}
                                                    placeholder="Selecione usuários..."
                                                    className="w-full"
                                                />
                                            </FormControl>
                                        </FormItem>
                                    )}
                                />
                            </div>

                            <div className="grid gap-3">
                                <FormField
                                    control={formParticipante.control}
                                    name="grupos"
                                    render={({ field }) => (
                                        <FormItem>
                                            <FormLabel>Grupos</FormLabel>
                                            <FormControl>
                                                <MultiSelect
                                                    defaultValue={field.value}
                                                    onValueChange={field.onChange}
                                                    options={grupoDataPicker}
                                                    placeholder="Selecione grupos..."
                                                    className="w-full"
                                                />
                                            </FormControl>
                                        </FormItem>
                                    )}
                                />
                            </div>
                            <SheetFooter>
                                <Button type="button" onClick={formParticipante.handleSubmit(handleSalvar)} disabled={isLoading}>
                                    {isLoading ? "Salvando..." : "Salvar"}
                                </Button>
                                <SheetClose asChild>
                                    <Button
                                        variant="outline"
                                        onClick={() => {
                                            formParticipante.reset();
                                            if (obsRef.current) obsRef.current.value = "";
                                        }}
                                    >
                                        Cancelar
                                    </Button>
                                </SheetClose>
                            </SheetFooter>
                        </form>
                    </Form>
                </div>
            </SheetContent>
        </Sheet>
    );
};