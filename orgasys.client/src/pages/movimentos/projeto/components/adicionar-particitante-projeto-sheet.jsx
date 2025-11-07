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

    const handleSheetChange = (isOpen) => {
        setSheetOpen(isOpen);
        if (!isOpen) {
            formParticipante.reset();
            if (obsRef.current) obsRef.current.value = "";
        }
    };

    const formParticipante = useForm({
        defaultValues: {
            usuarios: [],
            grupos: [],
        }
    });

    const handleSalvar = async (data) => {
        const usuarioPayload = data.usuarios.map(id => {
            const usuario = usuarioLista.find(u => u.text === id);
            return {
                id: usuario.id,
                text: usuario.text
            };
        })

        const grupoPayload = data.grupos.map(id => {
            const grupo = grupoLista.find(g => g.text === id);
            return {
                id: grupo.id,
                text: grupo.text
            };
        });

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

        projetoService.salvarParticipantes(projetoId, participantes)
            .then(() => {
                showToast('success', 'Participantes adicionados com sucesso.');
                onSave();
                handleSheetChange(false);
            })
            .catch((error) => {
                showToast('error', error?.response?.data?.message || 'Erro ao adicionar participantes.');
            })
    };

    useEffect(() => {
        usuarioService.getList()
            .then(response => {
                const filtered = (response.data || []).filter(usuario =>
                    !gerentesProjeto.some(gerente =>
                        gerente.entidadeGerente === 'Usuario' && gerente.entidadeId === usuario.id
                    )
                );
                setUsuarioLista(filtered);
                setUsuarioDataPicker(filtered.map(usuario => ({
                    label: usuario.text,
                    value: usuario.text,
                })));
            })
            .catch((error) => {
                showToast('error', error?.response?.data?.message || 'Erro ao obter usuários.');
            })

        grupoService.getList()
            .then(response => {
                const filtered = (response.data || []).filter(grupo =>
                    !gerentesProjeto.some(gerente =>
                        gerente.entidadeGerente === 'GrupoPermissa' && gerente.entidadeId === grupo.id
                    )
                );
                setGrupoLista(filtered);
                setGrupoDataPicker(filtered.map(grupo => ({
                    label: grupo.text,
                    value: grupo.text,
                })));
            })
            .catch((error) => {
                showToast('error', error?.response?.data?.message || 'Erro ao obter grupos.');
            })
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
                                                    value={field.value}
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
                                                    value={field.value}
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