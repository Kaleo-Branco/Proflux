import React, { useEffect, useState } from 'react'
import { useForm } from 'react-hook-form'
import usuarioService from '@/service/cadastro/usuarioService'
import { Card, CardContent } from '@/components/ui/card'
import { Form, FormField, FormItem, FormLabel, FormControl } from '@/components/ui/form'
import { Input } from '@/components/ui/input'
import { Select, SelectTrigger, SelectValue, SelectContent, SelectItem } from '@/components/ui/select'
import { Button } from '@/components/ui/button'
import { SearchIcon, PlusIcon } from 'lucide-react'
import UsuarioCadastro from '@/pages/cadastro/usuario-cadastro'
import { useToast } from '@/context/ToastContext'
import {
    flexRender,
    getCoreRowModel,
    getPaginationRowModel,
    useReactTable,
} from "@tanstack/react-table"
import { Pagination, PaginationContent, PaginationItem, PaginationLink, PaginationNext, PaginationPrevious } from "@/components/ui/pagination"
import { Badge } from '@/components/ui/badge'
import { Zap, Pencil, Eye, Trash, Power, PowerOff } from 'lucide-react'
import {
    DropdownMenu,
    DropdownMenuTrigger,
    DropdownMenuContent,
    DropdownMenuItem,
    DropdownMenuSeparator,
} from '@/components/ui/dropdown-menu'
import { Dialog, DialogContent, DialogHeader, DialogFooter } from '@/components/ui/dialog'
import authorizeService from '@/utils/authorizeService'

function TabelaUsuarioEmpresa() {
    const [usuarios, setUsuarios] = useState([])
    const [isLoading, setIsLoading] = useState(false)
    const [openCadastro, setOpenCadastro] = useState(false)
    const [usuarioIdEditando, setUsuarioIdEditando] = useState(null);
    const [usuarioIdParaExcluir, setUsuarioIdParaExcluir] = useState(null);
    const [showDialog, setShowDialog] = useState(false);
    const { showToast } = useToast()

    const [usuarioIdAtivarInativar, setUsuarioIdAtivarInativar] = useState(null);
    const [showDialogAtivarInativar, setShowDialogAtivarInativar] = useState(false);
    const [acaoAtivar, setAcaoAtivar] = useState(true);

    const form = useForm({
        defaultValues: {
            termo: '',
            situacao: 'Ativo'
        }
    })

    // Permissões globais
    const canEdit = authorizeService.hasPermission("SIS.USUARIO_U");
    const canView = authorizeService.hasPermission("SIS.USUARIO_R");
    const canDelete = authorizeService.hasPermission("SIS.USUARIO_D");
    const canAdd = authorizeService.hasPermission("SIS.USUARIO_C");
    const showActions = canEdit || canView || canDelete;

    // Defina as colunas para o react-table
    const columns = [
        {
            accessorKey: "nome",
            header: () => <div className="text-left">Nome</div>,
            cell: ({ row }) => row.getValue("nome"),
        },
        {
            accessorKey: "documento",
            header: () => <div className="text-left">Documento</div>,
            cell: ({ row }) => row.getValue("documento"),
        },
        {
            accessorKey: "email",
            header: () => <div className="text-left">Email</div>,
            cell: ({ row }) => row.getValue("email"),
        },
        {
            accessorKey: "funcao",
            header: () => <div className="text-left">Função</div>,
            cell: ({ row }) => row.getValue("funcao"),
        },
        {
            accessorKey: "situacao",
            header: () => <div className="text-center">Situação</div>,
            cell: ({ row }) => {
                const situacao = row.getValue("situacao");
                let variant = "default";
                if (situacao === "Inativo") variant = "secondary";
                if (situacao === "Bloqueado") variant = "destructive";
                return (
                    <div className="flex justify-center">
                        <Badge variant={variant}>{situacao}</Badge>
                    </div>
                );
            },
        },
        // Só adiciona a coluna de ações se o usuário tiver permissão
        ...(showActions
            ? [{
                id: "actions",
                header: () => null,
                cell: ({ row }) => {
                    const usuario = row.original;
                    const isAtivo = usuario.situacao === "Ativo";
                    return (
                        <div className="flex justify-center">
                            <DropdownMenu>
                                <DropdownMenuTrigger asChild>
                                    <Button variant="outline">
                                        <Zap className="w-4 h-4 mr-2" />
                                        Opções
                                    </Button>
                                </DropdownMenuTrigger>
                                <DropdownMenuContent align="end">
                                    {(canEdit || canView) && (
                                        <DropdownMenuItem
                                            onClick={() => {
                                                setUsuarioIdEditando(usuario.id);
                                                setOpenCadastro(true);
                                            }}
                                        >
                                            {canEdit ? (
                                                <>
                                                    <Pencil className="w-4 h-4 mr-2" />
                                                    Editar
                                                </>
                                            ) : (
                                                <>
                                                    <Eye className="w-4 h-4 mr-2" />
                                                    Ver
                                                </>
                                            )}
                                        </DropdownMenuItem>
                                    )}
                                    <DropdownMenuItem
                                        onClick={() => {
                                            setUsuarioIdAtivarInativar(usuario.id);
                                            setAcaoAtivar(!isAtivo);
                                            setShowDialogAtivarInativar(true);
                                        }}
                                    >
                                        {isAtivo ? (
                                            <>
                                                <PowerOff className="w-4 h-4 mr-2 text-destructive" />
                                                Inativar
                                            </>
                                        ) : (
                                            <>
                                                <Power className="w-4 h-4 mr-2 text-green-600" />
                                                Ativar
                                            </>
                                        )}
                                    </DropdownMenuItem>
                                    {canDelete && (
                                        <>
                                            <DropdownMenuSeparator />
                                            <DropdownMenuItem
                                                variant="destructive"
                                                onClick={() => {
                                                    setUsuarioIdParaExcluir(usuario.id);
                                                    setShowDialog(true);
                                                }}
                                            >
                                                <Trash className="w-4 h-4 mr-2" />
                                                Excluir
                                            </DropdownMenuItem>
                                        </>
                                    )}
                                </DropdownMenuContent>
                            </DropdownMenu>
                        </div>
                    );
                },
            }]
            : [])
    ];

    // React Table setup
    const table = useReactTable({
        data: usuarios,
        columns,
        getCoreRowModel: getCoreRowModel(),
        getPaginationRowModel: getPaginationRowModel(),
        initialState: {
            pagination: {
                pageIndex: 0,
                pageSize: 10,
            },
        },
    });

    const buscarUsuarios = async (filtros) => {
        setIsLoading(true)
        try {
            const response = await usuarioService.getAll({
                buscarPor: filtros.buscarPor,
                status: filtros.situacao == "null" ? null : filtros.situacao
            })
            setUsuarios(response.data || [])
        } catch {
            setUsuarios([])
        } finally {
            setIsLoading(false)
        }
    }

    useEffect(() => {
        buscarUsuarios(form.getValues())
        // eslint-disable-next-line
    }, [])

    const handleConfirmDelete = async () => {
        if (!usuarioIdParaExcluir) return;
        try {
            await usuarioService.delete(usuarioIdParaExcluir);
            showToast('success', 'Usuário excluído com sucesso!');
            setShowDialog(false);
            setUsuarioIdParaExcluir(null);
            buscarUsuarios(form.getValues());
        } catch (err) {
            showToast('error', err?.response?.data?.message || 'Erro ao excluir usuário.');
            setShowDialog(false);
            setUsuarioIdParaExcluir(null);
        }
    };

    const handleConfirmAtivarInativar = async () => {
        if (!usuarioIdAtivarInativar) return;
        try {
            await usuarioService.ativarInativar(usuarioIdAtivarInativar);
            showToast(
                'success',
                acaoAtivar
                    ? 'Usuário ativado com sucesso!'
                    : 'Usuário inativado com sucesso!'
            );
            setShowDialogAtivarInativar(false);
            setUsuarioIdAtivarInativar(null);
            buscarUsuarios(form.getValues());
        } catch (err) {
            showToast(
                'error',
                err?.response?.data?.message ||
                    (acaoAtivar
                        ? 'Erro ao ativar usuário.'
                        : 'Erro ao inativar usuário.')
            );
            setShowDialogAtivarInativar(false);
            setUsuarioIdAtivarInativar(null);
        }
    };

    return (
        <Card>
            <CardContent>
                <Form {...form}>
                    <form
                        onSubmit={form.handleSubmit(buscarUsuarios)}
                        className="grid grid-cols-12 gap-4 mb-4"
                    >
                        <FormField
                            control={form.control}
                            name="buscarPor"
                            render={({ field }) => (
                                <FormItem className="col-span-5">
                                    <FormLabel>Buscar</FormLabel>
                                    <FormControl>
                                        <Input placeholder="Buscar por Nome, Apelido ou Documento..." {...field} />
                                    </FormControl>
                                </FormItem>
                            )}
                        />
                        <FormField
                            control={form.control}
                            name="situacao"
                            render={({ field }) => (
                                <FormItem className="col-span-3">
                                    <FormLabel>Situação</FormLabel>
                                    <Select value={field.value} onValueChange={field.onChange}>
                                        <FormControl>
                                            <SelectTrigger>
                                                <SelectValue placeholder="Selecione..." />
                                            </SelectTrigger>
                                        </FormControl>
                                        <SelectContent>
                                            <SelectItem value="Ativo">Ativo</SelectItem>
                                            <SelectItem value="Inativo">Inativo</SelectItem>
                                            <SelectItem value="null">Todos</SelectItem>
                                        </SelectContent>
                                    </Select>
                                </FormItem>
                            )}
                        />
                        <div className="col-span-4 flex items-end justify-end gap-2">
                            <Button type="submit" variant="outline" disabled={isLoading}>
                                <SearchIcon className="mr-2 h-4 w-4" />
                                Buscar
                            </Button>
                            {canAdd && (
                                <Button
                                    type="button"
                                    onClick={() => setOpenCadastro(true)}
                                    className="ml-2"
                                >
                                    <PlusIcon className="mr-2 h-4 w-4" />
                                    Adicionar Usuário
                                </Button>
                            )}
                        </div>
                    </form>
                </Form>
                <div className="overflow-x-auto">
                    <table className="min-w-full text-sm">
                        <thead>
                            {table.getHeaderGroups().map(headerGroup => (
                                <tr key={headerGroup.id} className="border-b">
                                    {headerGroup.headers.map(header => (
                                        <th
                                            key={header.id}
                                            className={`px-2 py-2 ${header.column.id === "situacao" ? "text-center" : "text-left"}`}
                                        >
                                            {flexRender(header.column.columnDef.header, header.getContext())}
                                        </th>
                                    ))}
                                </tr>
                            ))}
                        </thead>
                        <tbody>
                            {table.getRowModel().rows.length === 0 ? (
                                <tr>
                                    <td colSpan={columns.length} className="text-center py-4">
                                        {isLoading ? 'Carregando...' : 'Nenhum usuário encontrado.'}
                                    </td>
                                </tr>
                            ) : (
                                table.getRowModel().rows.map(row => (
                                    <tr key={row.id} className="border-b hover:bg-muted">
                                        {row.getVisibleCells().map(cell => (
                                            <td
                                                key={cell.id}
                                                className={`px-2 py-2 ${cell.column.id === "situacao" ? "text-center" : "text-left"}`}
                                            >
                                                {flexRender(cell.column.columnDef.cell, cell.getContext())}
                                            </td>
                                        ))}
                                    </tr>
                                ))
                            )}
                        </tbody>
                    </table>
                </div>
                {/* Paginação */}
                <div className="w-full flex justify-end">
                    <div className="flex items-center space-x-2 py-4">
                        <Pagination>
                            <PaginationContent>
                                <PaginationItem>
                                    <PaginationPrevious
                                        href="#"
                                        onClick={e => {
                                            e.preventDefault();
                                            table.previousPage();
                                        }}
                                        aria-disabled={!table.getCanPreviousPage()}
                                        className={!table.getCanPreviousPage() ? "pointer-events-none opacity-50" : ""}
                                    />
                                </PaginationItem>
                                {Array.from({ length: table.getPageCount() }).map((_, idx) => (
                                    <PaginationItem key={idx}>
                                        <PaginationLink
                                            href="#"
                                            isActive={table.getState().pagination.pageIndex === idx}
                                            onClick={e => {
                                                e.preventDefault();
                                                table.setPageIndex(idx);
                                            }}
                                        >
                                            {idx + 1}
                                        </PaginationLink>
                                    </PaginationItem>
                                ))}
                                <PaginationItem>
                                    <PaginationNext
                                        href="#"
                                        onClick={e => {
                                            e.preventDefault();
                                            table.nextPage();
                                        }}
                                        aria-disabled={!table.getCanNextPage()}
                                        className={!table.getCanNextPage() ? "pointer-events-none opacity-50" : ""}
                                    />
                                </PaginationItem>
                            </PaginationContent>
                        </Pagination>
                    </div>
                </div>
                {/* Renderização condicional do cadastro de usuário */}
                {openCadastro && (
                    <div className="fixed inset-0 z-50 flex items-center justify-center bg-black/40">
                        <div className="bg-white rounded-lg shadow-lg p-8 w-full max-w-4xl relative">
                            <UsuarioCadastro
                                usuarioId={usuarioIdEditando}
                                onSuccess={() => {
                                    setOpenCadastro(false);
                                    setUsuarioIdEditando(null);
                                    buscarUsuarios(form.getValues());
                                }}
                            />
                        </div>
                    </div>
                )}
                {/* Dialog de confirmação de ativar/inativar */}
                <Dialog open={showDialogAtivarInativar} onOpenChange={setShowDialogAtivarInativar}>
                    <DialogContent>
                        <DialogHeader>
                            <div className="flex items-center gap-2">
                                {acaoAtivar ? (
                                    <Power className="w-5 h-5 text-green-600" />
                                ) : (
                                    <PowerOff className="w-5 h-5 text-destructive" />
                                )}
                                <span className="font-bold text-lg">
                                    {acaoAtivar ? "Confirmar ativação" : "Confirmar inativação"}
                                </span>
                            </div>
                        </DialogHeader>
                        <div className="py-2">
                            Tem certeza que deseja {acaoAtivar ? "ativar" : "inativar"} este usuário?
                        </div>
                        <DialogFooter>
                            <Button variant="outline" onClick={() => setShowDialogAtivarInativar(false)}>
                                Cancelar
                            </Button>
                            <Button
                                variant={acaoAtivar ? "default" : "destructive"}
                                onClick={handleConfirmAtivarInativar}
                            >
                                {acaoAtivar ? "Ativar" : "Inativar"}
                            </Button>
                        </DialogFooter>
                    </DialogContent>
                </Dialog>
                {/* Dialog de confirmação de exclusão */}
                <Dialog open={showDialog} onOpenChange={setShowDialog}>
                    <DialogContent>
                        <DialogHeader>
                            <div className="flex items-center gap-2">
                                <Trash className="w-5 h-5 text-destructive" />
                                <span className="font-bold text-lg">Confirmar exclusão</span>
                            </div>
                        </DialogHeader>
                        <div className="py-2">
                            Tem certeza que deseja excluir este usuário? Esta ação não poderá ser desfeita.
                        </div>
                        <DialogFooter>
                            <Button variant="outline" onClick={() => setShowDialog(false)}>
                                Cancelar
                            </Button>
                            <Button variant="destructive" onClick={handleConfirmDelete}>
                                Excluir
                            </Button>
                        </DialogFooter>
                    </DialogContent>
                </Dialog>
            </CardContent>
        </Card>
    )
}

export default TabelaUsuarioEmpresa