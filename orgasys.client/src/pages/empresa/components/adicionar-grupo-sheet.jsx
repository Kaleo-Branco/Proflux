import { Button } from "@/components/ui/button";
import { Input } from "@/components/ui/input";
import { Label } from "@/components/ui/label";
import { Sheet, SheetClose, SheetContent, SheetDescription, SheetFooter, SheetHeader, SheetTitle, SheetTrigger } from "@/components/ui/sheet";
import { Plus, Check, ChevronsUpDown, X } from 'lucide-react';
import { cn } from "@/lib/utils";
import { Command, CommandEmpty, CommandGroup, CommandInput, CommandItem, CommandList } from "@/components/ui/command";
import { Popover, PopoverContent, PopoverTrigger } from "@/components/ui/popover";
import React, { useState, useEffect, useRef } from "react";
import usuarioService from "@/service/cadastro/usuarioService";
import grupoService from "@/service/cadastro/grupoService";
import { useToast } from '@/context/ToastContext';

export function AdicionarGrupoSheet({ onGrupoCriado }) {
    const [usuarioLista, setUsuarioLista] = useState([]);
    const [loading, setLoading] = useState(true);
    const [open, setOpen] = useState(false);
    const [value, setValue] = useState("");
    const [sheetOpen, setSheetOpen] = useState(false);
    const [saving, setSaving] = useState(false);
    const nomeRef = useRef(null);
    const { showToast } = useToast();

    useEffect(() => {
        async function fetchUsuario() {
            try {
                await usuarioService.getAll()
                    .then(response => {
                        setUsuarioLista(response.data);  
                    })
                    .catch(error => {
                        if (error.response && error.response.data && error.response.data.message) {
                            showToast('error', error.response.data.message);
                        } else {
                            showToast('error', 'Erro ao conectar com o servidor.');
                        }
                        showToast('error', 'Erro ao consultar usuários.');
                    })
                    .finally(() => {
                        setLoading(false);
                    });
            } catch (e) {
                setUsuarioLista([]);
                showToast('error', 'Erro ao consultar usuários.');
            };
        }
        fetchUsuario();
        // eslint-disable-next-line
    }, []);

    // Limpa seleção ao fechar o Sheet
    const handleSheetChange = (isOpen) => {
        setSheetOpen(isOpen);
        if (!isOpen) {
            setValue("");
            if (nomeRef.current) nomeRef.current.value = "";
        }
    };

    // Limpa seleção ao clicar no X
    const handleClearUser = (e) => {
        e.stopPropagation();
        setValue("");
    };

    // Salvar grupo
    const handleSalvar = async () => {
        const nome = nomeRef.current?.value?.trim();
        if (!nome) {
            showToast("info", "Informe o nome do grupo.");
            return;
        }
        setSaving(true);
        try {
            const payload = {
                nome,
                usuarioResponsavelId: value ? Number(value) : null
            };
            const response = await grupoService.create(payload);
            if (response?.data?.id) {
                if (onGrupoCriado) onGrupoCriado(response.data.id);
                setSheetOpen(false);
            }
        } catch (err) {
            alert("Erro ao criar grupo.");
        } finally {
            setSaving(false);
        }
    };

    return (
        <Sheet open={sheetOpen} onOpenChange={handleSheetChange}>
            <SheetTrigger asChild>
                <Button><Plus /> Adicionar Grupo</Button>
            </SheetTrigger>
            <SheetContent>
                <div className="flex justify-between items-center">
                    <SheetHeader>
                        <SheetTitle>Adicionar Grupo</SheetTitle>
                        <SheetDescription>
                            Adicione um novo grupo e configure suas permissões de acesso do sistema!
                        </SheetDescription>
                    </SheetHeader>
                </div>
                <div className="grid flex-1 auto-rows-min gap-6 px-4">
                    <div className="grid gap-3">
                        <Label htmlFor="name">Nome</Label>
                        <Input id="name" placeholder="Digite o nome do grupo" ref={nomeRef} />
                    </div>
                    <div className="grid gap-3">
                        <Label htmlFor="usuarioResponsavel">Usuário Responsável</Label>
                        <div className="flex items-center gap-2">
                            <Popover open={open} onOpenChange={setOpen}>
                                <PopoverTrigger asChild>
                                    <Button
                                        variant="outline"
                                        role="combobox"
                                        aria-expanded={open}
                                        className="w-[200px] justify-between"
                                    >
                                        {value
                                            ? usuarioLista.find((usuario) => usuario.id === Number(value))?.nome
                                            : "Selecione um Usuário..."}
                                        <ChevronsUpDown className="opacity-50" />
                                    </Button>
                                </PopoverTrigger>
                                <PopoverContent className="w-[200px] p-0">
                                    <Command>
                                        <CommandInput placeholder="Pesquise pelo Usuário..." className="h-9" />
                                        <CommandList>
                                            <CommandEmpty>Nenhum usuário encontrado.</CommandEmpty>
                                            <CommandGroup>
                                                {usuarioLista
                                                  .filter(usuario => usuario && usuario.id !== undefined && usuario.nome !== undefined)
                                                  .map((usuario) => (
                                                    <CommandItem
                                                      key={usuario.id}
                                                      value={usuario.id.toString()}
                                                      onSelect={(currentValue) => {
                                                        setValue(currentValue === value ? "" : currentValue)
                                                        setOpen(false)
                                                      }}
                                                    >
                                                      {usuario.nome}
                                                      <Check
                                                        className={cn(
                                                          "ml-auto",
                                                          value === usuario.id.toString() ? "opacity-100" : "opacity-0"
                                                        )}
                                                      />
                                                    </CommandItem>
                                                ))}
                                            </CommandGroup>
                                        </CommandList>
                                    </Command>
                                </PopoverContent>
                            </Popover>
                            {value && (
                                <button
                                    type="button"
                                    onClick={handleClearUser}
                                    title="Remover usuário selecionado"
                                    className="text-red-600 hover:text-red-800"
                                    style={{ background: "none", border: "none", padding: 0, cursor: "pointer" }}
                                >
                                    <X size={20} />
                                </button>
                            )}
                        </div>
                    </div>
                </div>
                <SheetFooter>
                    <Button type="button" onClick={handleSalvar} disabled={saving}>
                        {saving ? "Salvando..." : "Salvar"}
                    </Button>
                    <SheetClose asChild>
                        <Button
                            variant="outline"
                            onClick={() => setValue("")}
                        >
                            Fechar
                        </Button>
                    </SheetClose>
                </SheetFooter>
            </SheetContent>
        </Sheet>
    )
}
