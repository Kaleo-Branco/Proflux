import { useEffect, useState } from "react";
import grupoService from "@/service/cadastro/grupoService";
import permissaoService from "@/service/cadastro/permissaoService";
import usuarioService from "@/service/cadastro/usuarioService";
import { Form } from '@/components/ui/form';
import { Button } from "@/components/ui/button";
import { Card, CardAction, CardContent, CardDescription, CardFooter, CardHeader, CardTitle } from "@/components/ui/card";
import { Dialog, DialogClose, DialogContent, DialogDescription, DialogFooter, DialogHeader, DialogTitle, DialogTrigger } from "@/components/ui/dialog";
import { ResizableHandle, ResizablePanel, ResizablePanelGroup } from "@/components/ui/resizable";
import { Tabs, TabsContent, TabsList, TabsTrigger } from "@/components/ui/tabs";
import { Accordion, AccordionContent, AccordionItem, AccordionTrigger } from "@/components/ui/accordion";
import { FormField, FormItem, FormLabel, FormControl, FormMessage } from '@/components/ui/form';
import { ScrollArea } from "@/components/ui/scroll-area";
import { Switch } from "@/components/ui/switch";
import { Separator } from "@/components/ui/separator";
import { useToast } from '@/context/ToastContext';
import { Input } from "@/components/ui/input";
import { Label } from "@/components/ui/label";
import { Popover, PopoverContent, PopoverTrigger } from "@/components/ui/popover";
import { Command, CommandEmpty, CommandGroup, CommandInput, CommandItem, CommandList } from "@/components/ui/command";
import { ChevronsUpDown, Check, X, Trash, BadgeCheck, BadgeAlert } from 'lucide-react';
import { cn } from "@/lib/utils";
import { Table, TableBody, TableCell, TableHead, TableHeader, TableRow } from "@/components/ui/table";
import TabelaUsuarioModal from '@/pages/empresa/components/tabela-usuario';
import { AlertDialog, AlertDialogTrigger, AlertDialogContent, AlertDialogHeader, AlertDialogFooter, AlertDialogTitle, AlertDialogDescription, AlertDialogAction, AlertDialogCancel } from "@/components/ui/alert-dialog";
import { Tooltip, TooltipContent, TooltipTrigger } from "@/components/ui/tooltip"
import authorizeService from "@/utils/authorizeService";

export function GrupoFormModal({ grupoId, onClose, onSaved }) {
    const [grupo, setGrupo] = useState(null);
    const [loading, setLoading] = useState(true);
    const [permissoes, setPermissoes] = useState([]);
    const [usuariosVinculados, setUsuariosVinculados] = useState([]);
    const [expandedAccordions, setExpandedAccordions] = useState({});
    const [categoriaSelecionada, setCategoriaSelecionada] = useState("Todos");
    const { showToast } = useToast();

    // Usuário responsável state
    const [usuarioLista, setUsuarioLista] = useState([]);
    const [usuarioPopoverOpen, setUsuarioPopoverOpen] = useState(false);
    const [usuarioResponsavelId, setUsuarioResponsavelId] = useState("");
    
    // Nome do grupo state
    const [nomeGrupo, setNomeGrupo] = useState("");

    // Filtro de usuários
    const [usuarioFiltro, setUsuarioFiltro] = useState("");
    const [abrirModalVincular, setAbrirModalVincular] = useState(false);

    // Desvincular usuário do grupo
    const [usuarioParaDesvincular, setUsuarioParaDesvincular] = useState(null);
    const [abrirDialogDesvincular, setAbrirDialogDesvincular] = useState(false);

    // Situacao do Dialog para permissao da categoria
    const [categoriaDialog, setCategoriaDialog] = useState({
        open: false,
        categoria: null,
        action: null // 'add' or 'remove'
    });

    // Verifica permissão de edição do grupo
    const isPermiteEditar = authorizeService.hasPermission("SIS.GRUPO_U") /*&& !(grupo?.isGrupoAdministrador === true)*/;

    // Verifica permissão para vincular usuários ao grupo
    const isPermiteVincularUsuarios = authorizeService.hasPermission("SIS.GRUPO_VINCULAR_USUARIO");

    useEffect(() => {
        // Carrega grupo e permissões
        if (grupoId) {
            setLoading(true)
            grupoService.getById(grupoId)
                .then(response => {
                    setGrupo(response.data);
                    setNomeGrupo(response.data?.nome || "");
                    setUsuarioResponsavelId(response.data?.usuarioResponsavelId ? String(response.data.usuarioResponsavelId) : "");

                    const usuario = JSON.parse(localStorage.getItem('usuario'));
                    if (!usuario?.empresaId) return;

                    permissaoService.getAllPermissoesPorGrupo(usuario?.empresaId, grupoId)
                        .then(response => setPermissoes(response.data))
                        .catch(() => setPermissoes([]));

                    grupoService.getAllUsuariosPorGrupo(grupoId)
                        .then(response => setUsuariosVinculados(response.data))
                        .catch(() => setUsuariosVinculados([]))
                        .finally(() => setLoading(false));
                })
                .catch(() => setGrupo(null));
        } else {
            setGrupo(null);
            setNomeGrupo("");
            setUsuarioResponsavelId("");
        }
    }, [grupoId]);

    // Carrega lista de usuários
    useEffect(() => {
        usuarioService.getAll()
            .then(response => setUsuarioLista(response.data))
            .catch(() => setUsuarioLista([]));
    }, []);

    // Handler para expand/collapse do Accordion
    const handleAccordionToggle = (accordionId, enabled) => {
        if (!enabled) return;
        setExpandedAccordions(prev => ({
            ...prev,
            [accordionId]: !prev[accordionId]
        }));
    };

    // Handler para o switch do Accordion (agora para todos os filhos)
    const handleAccordionSwitch = (categoriaId, filhoId, checked) => {
        setPermissoes(perms =>
            perms.map(cat => {
                if (cat.id === categoriaId) {
                    return {
                        ...cat,
                        filhos: cat.filhos.map(f =>
                            f.id === filhoId
                                ? {
                                    ...f,
                                    checked,
                                    filhos: f.filhos.map(ff => ({ ...ff, checked }))
                                }
                                : f
                        )
                    };
                }
                return cat;
            })
        );
        if (!checked) {
            setExpandedAccordions(prev => ({ ...prev, [filhoId]: false }));
        }
    };

    // Handler para switches dos filhos do Accordion (agora para todos os filhos)
    const handleChildSwitch = (categoriaId, accordionId, filhoId, checked) => {
        setPermissoes(perms =>
            perms.map(cat => {
                if (cat.id === categoriaId) {
                    return {
                        ...cat,
                        filhos: cat.filhos.map(f =>
                            f.id === accordionId
                                ? {
                                    ...f,
                                    filhos: f.filhos.map(ff =>
                                        ff.id === filhoId ? { ...ff, checked } : ff
                                    )
                                }
                                : f
                        )
                    };
                }
                return cat;
            })
        );
    };

    // Filtra as permissões conforme a categoria selecionada
    const permissoesFiltradas = categoriaSelecionada === "Todos"
        ? permissoes
        : permissoes.filter(cat => cat.nome === categoriaSelecionada);

    // Função utilitária para coletar permissões marcadas
    function coletarPermissoesMarcadas(permissoes) {
        const result = [];
        for (const categoria of permissoes) {
            let categoriaChecked = false;
            for (const accordion of categoria.filhos) {
                if (accordion.checked) {
                    categoriaChecked = true;
                    result.push({ id: accordion.id, valor: accordion.valor ?? "" });
                    if (Array.isArray(accordion.filhos)) {
                        for (const filho of accordion.filhos) {
                            if (filho.checked) {
                                result.push({ id: filho.id, valor: filho.valor ?? "" });
                            }
                        }
                    }
                }
            }
            // Se a categoria está marcada, adiciona o id dela também
            if (categoriaChecked && categoria.id) {
                result.push({ id: categoria.id, valor: categoria.valor ?? "" });
            }
        }
        return result;
    }

    // Handler do submit do formulário
    const handleSubmit = async (e) => {
        e.preventDefault();
        if (!grupo) return;

        const usuario = JSON.parse(localStorage.getItem('usuario'));
        if (!usuario?.empresaId) return;

        // Monta o objeto PermissaoRequest
        const permissoesMarcadas = coletarPermissoesMarcadas(permissoes);
        const permissaoRequest = {
            empresaId: usuario.empresaId,
            grupoId: grupo.id,
            permissoes: permissoesMarcadas.map(p => ({
                Id: p.id,
                Valor: p.valor
            }))
        };

        try {
            await grupoService.update({
                id: grupo.id,
                nome: nomeGrupo,
                usuarioResponsavelId: usuarioResponsavelId ? Number(usuarioResponsavelId) : null
            });

            await permissaoService.salvarPermissoes(permissaoRequest)
                .then(() => {
                    showToast('success','Grupo salvo com sucesso!');
                    if (onSaved) onSaved();
                })
                .catch(error => {
                    if (error.response && error.response.data && error.response.data.message) {
                        showToast('error', error.response.data.message);
                    } else {
                        showToast('error', 'Erro ao conectar com o servidor.');
                    }
                    showToast('error', 'Erro ao salvar grupo.');
                });
        } catch (error) {
            showToast("error", "Erro ao salvar grupo.");
        }
    };

    // Limpa seleção do usuário responsável
    const handleClearUser = (e) => {
        e.stopPropagation();
        setUsuarioResponsavelId("");
    };

    // Filtra usuários vinculados pelo nome
    const usuariosFiltrados = usuarioFiltro
      ? usuariosVinculados.filter(u =>
          u.nome?.toLowerCase().includes(usuarioFiltro.toLowerCase())
        )
      : usuariosVinculados;

    // Handler para remover usuário do grupo
    const handleRemoverUsuario = async (usuarioId) => {
        try {
            await grupoService.desvincularUsuario(grupoId, usuarioId);
            showToast('success', 'Usuário desvinculado do grupo com sucesso!');
            grupoService.getAllUsuariosPorGrupo(grupoId)
                .then(response => setUsuariosVinculados(response.data))
                .catch(() => setUsuariosVinculados([]));
        } catch (error) {
            showToast('error', 'Erro ao desvincular usuário do grupo.');
        }
    };

    // Handler para vincular usuários ao grupo
    const handleVincularUsuarios = async (usuarioIds) => {
        if (!grupoId || !usuarioIds?.length) return;
        try {
            await grupoService.vincularUsuarios(grupoId, usuarioIds);
            showToast('success', 'Usuários vinculados com sucesso!');
            // Atualiza a lista de usuários vinculados
            grupoService.getAllUsuariosPorGrupo(grupoId)
                .then(response => setUsuariosVinculados(response.data))
                .catch(() => setUsuariosVinculados([]));
        } catch (error) {
            showToast('error', 'Erro ao vincular usuários ao grupo.');
        }
    };

    // Verifica se todos os filhos da categoria estão habilitados
    const isCategoriaEnabled = (categoria) => {
        return categoria.filhos.length > 0 && categoria.filhos.some(filho => filho.checked);
    };

    // Manipulador: abre o diálogo para adicionar/remover todos os filhos da categoria
    const handleCategoriaIconClick = (categoria, enabled) => {
        setCategoriaDialog({
            open: true,
            categoria,
            action: enabled ? 'remove' : 'add'
        });
    };

    // Manipulador: confirma adicionar/remover todos os filhos da categoria
    const handleCategoriaDialogConfirm = () => {
        setPermissoes(perms =>
            perms.map(cat => {
                if (cat.id === categoriaDialog.categoria.id) {
                    return {
                        ...cat,
                        filhos: cat.filhos.map(filho => ({
                            ...filho,
                            checked: categoriaDialog.action === 'add',
                            filhos: filho.filhos.map(filho2 => ({
                                ...filho2,
                                checked: categoriaDialog.action === 'add'
                            }))
                        }))
                    };
                }
                return cat;
            })
        );
        setCategoriaDialog({ open: false, categoria: null, action: null });
    };

    // Manipulador: cancela o diálogo
    const handleCategoriaDialogCancel = () => {
        setCategoriaDialog({ open: false, categoria: null, action: null });
    };

    return (
        <Dialog open={!!grupoId} onOpenChange={onClose}>
          <DialogContent className="h-[600px] sm:max-w-[1000px]">
            <form onSubmit={handleSubmit}>
              <DialogHeader>
                <DialogTitle>Dados do Grupo</DialogTitle>
                <DialogDescription>
                  Configure seu grupo adicionando ou removendo permissões, além de vincular usuários.
                </DialogDescription>
              </DialogHeader>
              <Tabs>
                <TabsList>
                  <TabsTrigger value="dados-basicos">Dados Básicos</TabsTrigger>
                  <TabsTrigger value="permissao">Permissões</TabsTrigger>
                  <TabsTrigger value="usuarios">Usuários Vinculados</TabsTrigger>
                </TabsList>
                <TabsContent value="dados-basicos" className="md:min-h-[400px]">
                    <Card className="md:max-h-[385px]">
                        <div className="grid flex-1 auto-rows-min gap-6 px-4">
                            <div className="grid gap-3">
                                <Label htmlFor="nomeGrupo">Nome do Grupo</Label>
                                <Input
                                    id="nomeGrupo"
                                    placeholder="Digite o nome do grupo"
                                    value={nomeGrupo}
                                    onChange={e => setNomeGrupo(e.target.value)}
                                    disabled={!isPermiteEditar}
                                />
                            </div>
                            <div className="grid gap-3">
                                <Label htmlFor="usuarioResponsavel">Usuário Responsável</Label>
                                <div className="flex items-center gap-2">
                                    <Popover open={usuarioPopoverOpen} onOpenChange={setUsuarioPopoverOpen}>
                                        <PopoverTrigger asChild>
                                            <Button
                                                variant="outline"
                                                role="combobox"
                                                aria-expanded={usuarioPopoverOpen}
                                                className="w-[200px] justify-between"
                                                type="button"
                                                disabled={!isPermiteEditar}
                                            >
                                                {usuarioResponsavelId
                                                    ? usuarioLista.find((usuario) => usuario.id === Number(usuarioResponsavelId))?.nome
                                                    : "Selecione um Usuário..."}
                                                <ChevronsUpDown className="opacity-50" />
                                            </Button>
                                        </PopoverTrigger>
                                        <PopoverContent className="w-[200px] p-0">
                                            <Command>
                                                <CommandInput placeholder="Pesquise pelo Usuário..." className="h-9" disabled={!isPermiteEditar} />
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
                                                                        if (!isPermiteEditar) return;
                                                                        setUsuarioResponsavelId(currentValue === usuarioResponsavelId ? "" : currentValue)
                                                                        setUsuarioPopoverOpen(false)
                                                                    }}
                                                                >
                                                                    {usuario.nome}
                                                                    <Check
                                                                        className={cn(
                                                                            "ml-auto",
                                                                            usuarioResponsavelId === usuario.id.toString() ? "opacity-100" : "opacity-0"
                                                                        )}
                                                                    />
                                                                </CommandItem>
                                                            ))}
                                                    </CommandGroup>
                                                </CommandList>
                                            </Command>
                                        </PopoverContent>
                                    </Popover>
                                    {usuarioResponsavelId && (
                                        <button
                                            type="button"
                                            onClick={handleClearUser}
                                            title="Remover usuário selecionado"
                                            className="text-red-600 hover:text-red-800"
                                            style={{ background: "none", border: "none", padding: 0, cursor: "pointer" }}
                                            disabled={!isPermiteEditar}
                                        >
                                            <X size={20} />
                                        </button>
                                    )}
                                </div>
                            </div>
                        </div>
                    </Card>                    
                </TabsContent>
                <TabsContent value="permissao" className="md:min-h-[400px]">
                    <Card className="md:max-h-[385px]">
                        <ResizablePanelGroup direction="horizontal" className="rounded-lg bordeWr md:min-h-[350px] w-full md:min-w-[900px] ">
                            <ResizablePanel defaultSize={12}>
                                <div className="flex flex-col items-start p-6 gap-2">
                                    <span className="text-lg font-medium">Categorias:</span>
                                    <div
                                        className={`font-sans text-sm indent-8 text-[#454e5c] cursor-pointer ${categoriaSelecionada === "Todos" ? "font-bold underline" : ""}`}
                                        onClick={() => setCategoriaSelecionada("Todos")}
                                    >
                                        Todos
                                    </div>
                                    {permissoes.map(cat => (
                                        <div
                                            key={cat.id}
                                            className={`font-sans text-sm indent-8 text-[#454e5c] cursor-pointer flex items-center ${categoriaSelecionada === cat.nome ? "font-bold underline" : ""}`}
                                            onClick={() => setCategoriaSelecionada(cat.nome)}
                                        >
                                            {cat.nome}
                                            <Tooltip>
                                                <TooltipTrigger asChild>
                                                    <span
                                                        className="ml-2 cursor-pointer"
                                                        onClick={e => {
                                                            e.stopPropagation();
                                                            if (isPermiteEditar) handleCategoriaIconClick(cat, isCategoriaEnabled(cat));
                                                        }}
                                                    >
                                                        {isCategoriaEnabled(cat) ? (
                                                            <BadgeCheck color="#58ff4d" size={20} />
                                                        ) : (
                                                            <BadgeAlert color="#ff2e2e" size={20} />
                                                        )}
                                                    </span>
                                                </TooltipTrigger>
                                                <TooltipContent className="bg-gray-100 text-black">
                                                    {isCategoriaEnabled(cat)
                                                        ? "Remover todas as permissões da categoria"
                                                        : "Adicionar todas as permissões da categoria"}
                                                </TooltipContent>
                                            </Tooltip>
                                        </div>
                                    ))}
                                </div>
                            </ResizablePanel>
                            <ResizableHandle />
                            <ResizablePanel defaultSize={50}>
                                <ResizablePanelGroup direction="vertical">
                                    <ResizablePanel defaultSize={10}>
                                        <div className="flex h-full items-center justify-start p-6">
                                            <span className="font-medium">Permissões do grupo</span>
                                        </div>
                                    </ResizablePanel>
                                    <ResizableHandle />
                                    <ResizablePanel defaultSize={75}>
                                        <ScrollArea className="h-full w-full">
                                            <div className="flex flex-col w-full p-6 gap-2 bg-scroll">
                                                {permissoesFiltradas.map(categoria =>
                                                    categoria.filhos.map(accordion => {
                                                        if (!accordion) return null;
                                                        const isExpanded = !!expandedAccordions[accordion.id];
                                                        return (
                                                            <div key={accordion.id} className="w-full">
                                                                <div
                                                                    className={`flex items-center gap-2 cursor-pointer select-none ${!accordion.checked ? "opacity-50 cursor-not-allowed" : ""}`}
                                                                    onClick={() => {
                                                                        handleAccordionToggle(accordion.id, accordion.checked);
                                                                    }}
                                                                    tabIndex={0}
                                                                    role="button"
                                                                    aria-disabled={!accordion.checked}
                                                                >
                                                                    <span>{accordion.nome}</span>
                                                                    <Switch
                                                                        checked={accordion.checked}
                                                                        onCheckedChange={checked =>
                                                                            isPermiteEditar && handleAccordionSwitch(categoria.id, accordion.id, checked)
                                                                        }
                                                                        disabled={!isPermiteEditar}
                                                                    />
                                                                </div>
                                                                {isExpanded && accordion.checked && (
                                                                    <div className="flex flex-col gap-4 text-balance mt-2">
                                                                        <Separator />
                                                                        {accordion.filhos.map(filho => (
                                                                            <div className="flex justify-between" key={filho.id}>
                                                                                <div className="indent-8">{filho.nome}</div>
                                                                                <div>
                                                                                    <Switch
                                                                                        checked={filho.checked}
                                                                                        onCheckedChange={checked =>
                                                                                            isPermiteEditar && handleChildSwitch(categoria.id, accordion.id, filho.id, checked)
                                                                                        }
                                                                                        disabled={!accordion.checked || !isPermiteEditar}
                                                                                    />
                                                                                </div>
                                                                            </div>
                                                                        ))}
                                                                    </div>
                                                                )}
                                                                <Separator className="mt-2" />
                                                            </div>
                                                        );
                                                    })
                                                )}
                                            </div>
                                        </ScrollArea>
                                    </ResizablePanel>
                                </ResizablePanelGroup>
                            </ResizablePanel>
                        </ResizablePanelGroup>
                    </Card>
                        {/* Dialog for add/remove category permissions */}
                        <Dialog open={categoriaDialog.open} onOpenChange={handleCategoriaDialogCancel}>
                            <DialogContent>
                                <DialogHeader>
                                    <DialogTitle>
                                        {categoriaDialog.action === 'remove'
                                            ? `Remover permissões da categoria ${categoriaDialog.categoria ? categoriaDialog.categoria.nome : ""}`
                                            : `Adicionar permissões da categoria ${categoriaDialog.categoria ? categoriaDialog.categoria.nome : ""}`}
                                    </DialogTitle>
                                    <DialogDescription>
                                        {categoriaDialog.action === 'remove'
                                            ? `Deseja remover todas as permissões da categoria ${categoriaDialog.categoria ? categoriaDialog.categoria.nome : ""}?`
                                            : `Deseja adicionar a categoria ${categoriaDialog.categoria ? categoriaDialog.categoria.nome : ""} de permissões ao grupo?`}
                                    </DialogDescription>
                                </DialogHeader>
                                <DialogFooter>
                                    <Button variant="outline" onClick={handleCategoriaDialogCancel}>Não</Button>
                                    <Button
                                        variant={categoriaDialog.action === 'remove' ? "destructive" : "default"}
                                        onClick={handleCategoriaDialogConfirm}
                                        disabled={!isPermiteEditar}
                                    >
                                        Sim
                                    </Button>
                                </DialogFooter>
                            </DialogContent>
                        </Dialog>
                </TabsContent>
                <TabsContent value="usuarios" className="md:min-h-[400px]">
                    <Card className="md:max-h-[385px]">
                        <div className="flex items-center justify-between py-4 px-4">
                            <Input
                                placeholder="Filtrar por nome do usuário..."
                                value={usuarioFiltro}
                                onChange={e => setUsuarioFiltro(e.target.value)}
                                className="max-w-sm"
                            />
                            <Button
                                type="button"
                                variant="success"
                                className="bg-green-600 text-white hover:bg-green-700"
                                onClick={() => setAbrirModalVincular(true)}
                                disabled={!isPermiteVincularUsuarios}
                            >
                                Vincular Usuários
                            </Button>
                        </div>
                        <div className="overflow-hidden rounded-md border mx-4 mb-4">
                            <Table>
                              <TableHeader>
                                <TableRow>
                                  <TableHead>Usuário</TableHead>
                                  <TableHead className="text-center"></TableHead>
                                </TableRow>
                              </TableHeader>
                              <TableBody>
                                {usuariosFiltrados.length ? (
                                  usuariosFiltrados.map(usuario => (
                                    <TableRow key={usuario.id}>
                                      <TableCell>{usuario.nome}</TableCell>
                                          <TableCell className="text-center">
                                              <AlertDialog open={abrirDialogDesvincular && usuarioParaDesvincular === usuario.id} onOpenChange={open => {
                                                  setAbrirDialogDesvincular(open);
                                                  if (!open) setUsuarioParaDesvincular(null);
                                              }}>
                                                  <AlertDialogTrigger asChild>
                                                      <button
                                                          type="button"
                                                          title="Remover usuário do grupo"
                                                          onClick={() => {
                                                              if (!isPermiteVincularUsuarios) return;
                                                              setUsuarioParaDesvincular(usuario.id);
                                                              setAbrirDialogDesvincular(true);
                                                          }}
                                                          style={{
                                                              background: "none",
                                                              border: "none",
                                                              padding: 0,
                                                              cursor: isPermiteVincularUsuarios ? "pointer" : "not-allowed"
                                                          }}
                                                          disabled={!isPermiteVincularUsuarios}
                                                      >
                                                          <Trash color="#dc2626" size={20} />
                                                      </button>
                                                  </AlertDialogTrigger>
                                                  <AlertDialogContent>
                                                      <AlertDialogHeader>
                                                          <AlertDialogTitle>Desvincular Usuário</AlertDialogTitle>
                                                          <AlertDialogDescription>
                                                              Tem certeza que deseja desvincular este usuário do grupo? Esta ação não poderá ser desfeita.
                                                          </AlertDialogDescription>
                                                      </AlertDialogHeader>
                                                      <AlertDialogFooter>
                                                          <AlertDialogCancel>Cancelar</AlertDialogCancel>
                                                          <AlertDialogAction
                                                              onClick={async (e) => {
                                                                  e.preventDefault();
                                                                  if (!isPermiteVincularUsuarios) return;
                                                                  await handleRemoverUsuario(usuario.id);
                                                                  setAbrirDialogDesvincular(false);
                                                                  setUsuarioParaDesvincular(null);
                                                              }}
                                                              style={{ backgroundColor: "#dc2626" }}
                                                              disabled={!isPermiteVincularUsuarios}
                                                          >
                                                              Sim, desvincular
                                                          </AlertDialogAction>
                                                      </AlertDialogFooter>
                                                  </AlertDialogContent>
                                              </AlertDialog>
                                          </TableCell>
                                    </TableRow>
                                  ))
                                ) : (
                                  <TableRow>
                                    <TableCell colSpan={2} className="h-24 text-center">
                                      Nenhum usuário vinculado.
                                    </TableCell>
                                  </TableRow>
                                )}
                              </TableBody>
                            </Table>
                        </div>
                        {abrirModalVincular && (
                            <TabelaUsuarioModal
                                open={abrirModalVincular}
                                onClose={() => setAbrirModalVincular(false)}
                                grupoId={grupoId}
                                onVincularUsuarios={handleVincularUsuarios}
                                disabled={!isPermiteVincularUsuarios}
                            />
                        )}
                    </Card>
                </TabsContent>
              </Tabs>
              <DialogFooter>
                <DialogClose asChild>
                  <Button variant="outline">Cancel</Button>
                </DialogClose>
                {(isPermiteEditar || isPermiteVincularUsuarios) && (
                  <Button type="submit">Salvar</Button>
                )}
              </DialogFooter>
            </form>
          </DialogContent>
        </Dialog>
    );
}