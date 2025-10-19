import React, { useEffect, useState, useRef } from "react";
import { Button } from "@/components/ui/button";
import { Label } from "@/components/ui/label";
import { Sheet, SheetClose, SheetContent, SheetDescription, SheetFooter, SheetHeader, SheetTitle, SheetTrigger } from "@/components/ui/sheet";
import { Form, FormControl, FormField, FormItem, FormLabel } from '@/components/ui/form';
import { useForm } from 'react-hook-form';
import { MultiSelect } from '@/components/ui/multi-select';
import { UserRoundPlus } from 'lucide-react';
import usuarioService from "@/service/cadastro/usuarioService";
import grupoService from "@/service/cadastro/grupoService";
import { useToast } from "@/context/ToastContext";

export default function AdicionarParticipanteProjetoSheet({ projetoId }) {
    const [usuarioLista, setUsuarioLista] = useState([]);
    const [grupoLista, setGrupoLista] = useState([]);
    const [isLoading, setIsLoading] = useState(false);
    const [sheetOpen, setSheetOpen] = useState(false);
    const obsRef = useRef(null);
    const { showToast } = useToast();

    const handleSheetChange = (isOpen) => {
        setSheetOpen(isOpen);
        if (!isOpen) {
            // reset form / fields when closing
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
        // data = { usuarios: [...], grupos: [...] }
        if ((!data.usuarios || data.usuarios.length === 0) && (!data.grupos || data.grupos.length === 0)) {
            showToast('info', 'Selecione pelo menos um usuário ou um grupo.');
            return;
        }

        setIsLoading(true);
        try {
            // TODO: call service to save participants for projetoId
            // Example payload could be built here and sent to API.
            // For now just log and show success toast.
            console.log('Salvar participantes para projeto', projetoId, data);
            showToast('success', 'Participantes adicionados (simulado).');
            setSheetOpen(false);
        } catch (err) {
            showToast('error', err?.response?.data?.message || 'Erro ao salvar participantes.');
        } finally {
            setIsLoading(false);
        }
    };

    useEffect(() => {
        usuarioService.getList()
            .then(response => {
                // normalize to array of objects with id and nome
                setUsuarioLista(response.data || []);
            })
            .catch((error) => {
                showToast('error', error?.response?.data?.message || 'Erro ao obter usuários.');
            });

        grupoService.getList()
            .then(response => {
                setGrupoLista(response.data || []);
            })
            .catch((error) => {
                showToast('error', error?.response?.data?.message || 'Erro ao obter grupos.');
            })
    }, []);


    // map lists to options expected by MultiSelect (value as string)
    const usuarioOptions = usuarioLista
        .filter(u => u && u.id !== undefined && u.nome !== undefined)
        .map(u => ({ value: u.id.toString(), label: u.nome }));

    const grupoOptions = grupoLista
        .filter(g => g && g.id !== undefined && g.nome !== undefined)
        .map(g => ({ value: g.id.toString(), label: g.nome }));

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
                                                    onChange={(val) => field.onChange(val)}
                                                    options={usuarioOptions}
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
                                                    onChange={(val) => field.onChange(val)}
                                                    options={grupoOptions}
                                                    placeholder="Selecione grupos..."
                                                    className="w-full"
                                                />
                                            </FormControl>
                                        </FormItem>
                                    )}
                                />
                            </div>
                        </form>
                    </Form>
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
            </SheetContent>
        </Sheet>
    );
};