"use client"

import React, { useEffect, useState } from 'react';
import { flexRender, getCoreRowModel, getFilteredRowModel, getPaginationRowModel, getSortedRowModel, useReactTable } from "@tanstack/react-table";
import { ArrowUpDown, ChevronDown, MoreHorizontal, Eye } from "lucide-react";
import { Button } from "@/components/ui/button";
import { Badge } from "@/components/ui/badge";
import { DropdownMenu, DropdownMenuCheckboxItem, DropdownMenuContent, DropdownMenuItem, DropdownMenuLabel, DropdownMenuSeparator, DropdownMenuTrigger } from "@/components/ui/dropdown-menu";
import { Input } from "@/components/ui/input";
import { Table, TableBody, TableCell, TableHead, TableHeader, TableRow } from "@/components/ui/table";
import { Trash, ShieldCheck, ShieldMinus, Pencil } from 'lucide-react';
import { Pagination, PaginationContent, PaginationEllipsis, PaginationItem, PaginationLink, PaginationNext, PaginationPrevious } from "@/components/ui/pagination";
import grupoService from '@/service/cadastro/grupoService';
import { useToast } from '@/context/ToastContext';
import { AdicionarGrupoSheet } from '@/pages/empresa/components/adicionar-grupo-sheet';
import { GrupoFormModal } from '@/pages/empresa/components/form-dados-grupo';
import { AlertDialog, AlertDialogTrigger, AlertDialogContent, AlertDialogHeader, AlertDialogFooter, AlertDialogTitle, AlertDialogDescription, AlertDialogAction, AlertDialogCancel } from "@/components/ui/alert-dialog";
import authorizeService from "@/utils/authorizeService";

export function DataTableGrupo() {
    const [data, setData] = useState([]);
    const [loading, setLoading] = useState(true);
    const { showToast } = useToast();
    const [grupoIdParaEditar, setGrupoIdParaEditar] = useState(null);
    const [abrirModalGrupo, setAbrirModalGrupo] = useState(false);

    useEffect(() => {
        async function fetchGrupo() {
            try {
                await grupoService.getAll()
                    .then(response => {
                        setData(response.data);
                    })
                    .catch(error => {
                        if (error.response && error.response.data && error.response.data.message) {
                            showToast('error', error.response.data.message);
                        } else {
                            showToast('error', 'Erro ao conectar com o servidor.');
                        }
                        showToast('error', 'Erro ao consultar dados dos grupos.');
                    })
                    .finally(() => {
                        setLoading(false);
                    });
            } catch (e) {
                showToast('error', 'Erro ao consultar dados dos grupos.');
            };
        }
        fetchGrupo();
        // eslint-disable-next-line
    }, []);

    // Função para atualizar a tabela após criar grupo
    const handleGrupoCriado = async (novoGrupoId, isAbrirModalEdicao) => {
        try {
            setLoading(true);
            const response = await grupoService.getAll();
            setData(response.data);
            if (isAbrirModalEdicao) {
                setGrupoIdParaEditar(novoGrupoId);
                setAbrirModalGrupo(true);
            };
        } catch (e) {
            showToast('error', 'Erro ao atualizar lista de grupos.');
        } finally {
            setLoading(false);
        }
    };

    // Função para excluir grupo
    const handleGrupoExcluir = async (grupoId) => {
        setLoading(true);
        try {
            await grupoService.delete(grupoId)
            .then(response => {
                showToast('success', 'Grupo excluído com sucesso!');
                handleGrupoCriado(null, false);
            })
            .catch(error => {
                if (error.response && error.response.data && error.response.data.message) {
                    showToast('error', error.response.data.message);
                } else {
                    showToast('error', 'Erro ao conectar com o servidor.');
                }
                showToast('error', 'Erro ao excluir grupo.');
            });
        } catch (error) {
            showToast('error', 'Erro ao excluir grupo.');
        } finally {
            setLoading(false);
        }
    };

    // Função para ativar/inativar grupo
    const handleGrupoAtivarInativar = async (grupoId, isAtivo) => {
        setLoading(true);
        try {
            await grupoService.ativarInativar(grupoId);
            showToast(
                'success',
                isAtivo
                    ? 'Grupo inativado com sucesso!'
                    : 'Grupo ativado com sucesso!'
            );
            handleGrupoCriado(null, false);
        } catch (error) {
            showToast('error', 'Erro ao alterar situação do grupo.');
        } finally {
            setLoading(false);
        }
    };

    // Verifica permissão de edição de grupo para o usuário logado (válido para todos os grupos)
    const isPermiteEditarGrupo = authorizeService.hasPermission("SIS.GRUPO_U");
    // Verifica permissão para ativar/inativar grupo
    const isPermiteAtivarInativarGrupo = authorizeService.hasPermission("SIS.GRUPO_INATIVAR_ATIVAR");
    // Verifica permissão para excluir grupo
    const isPermiteExcluirGrupo = authorizeService.hasPermission("SIS.GRUPO_D");
    // Verifica permissão de adicionar grupo
    const isPermiteAdicionar = authorizeService.hasPermission("SIS.GRUPO_C");

    const columns = [
        {
            accessorKey: "nome",
            header: () => <div className="w-full text-left">Nome do Grupo</div>,
            cell: ({ row }) => (
                <div className="w-full capitalize">{row.getValue("nome")}</div>
            ),
        },
        {
            accessorKey: "isAtivo",
            header: ({ column }) => {
                return (
                    <div className="w-full text-center">
                        <Button
                            variant="ghost"
                            onClick={() => column.toggleSorting(column.getIsSorted() === "asc")}
                        >
                            Situação
                            <ArrowUpDown />
                        </Button>
                    </div>
                )
            },
            cell: ({ row }) => {
                const ativo = row.getValue("isAtivo");
                return (
                    <div className="w-full flex justify-center">
                        {ativo ? <Badge variant="default">Ativo</Badge> : <Badge variant="destructive">Inativo</Badge>}
                    </div>
                );
            },
        },
        {
            id: "actions",
            enableHiding: false,
            cell: ({ row }) => {
                const grupo = row.original;

                return (
                    <div className="text-right">
                        <DropdownMenu>
                            <DropdownMenuTrigger asChild>
                                <Button variant="outline">Opções</Button>
                            </DropdownMenuTrigger>
                            <DropdownMenuContent align="end">
                                <DropdownMenuLabel>Detalhes do Grupo</DropdownMenuLabel>
                                <DropdownMenuSeparator />
                                <DropdownMenuItem
                                    onClick={() => {
                                        setGrupoIdParaEditar(grupo.id);
                                        setAbrirModalGrupo(true);
                                    }}
                                >
                                    {isPermiteEditarGrupo
                                        ? (<><Pencil /> Editar</>)
                                        : (<><Eye /> Ver</>)
                                    }
                                </DropdownMenuItem>
                                {isPermiteAtivarInativarGrupo && (
                                    <AlertDialog>
                                        <AlertDialogTrigger asChild>
                                            <DropdownMenuItem onSelect={e => e.preventDefault()}>
                                                {grupo.isAtivo ? <><ShieldMinus /> Inativar</> : <><ShieldCheck /> Ativar</>}
                                            </DropdownMenuItem>
                                        </AlertDialogTrigger>
                                        <AlertDialogContent>
                                            <AlertDialogHeader>
                                                <AlertDialogTitle>
                                                    {grupo.isAtivo ? 'Inativar Grupo' : 'Ativar Grupo'}
                                                </AlertDialogTitle>
                                                <AlertDialogDescription>
                                                    {grupo.isAtivo
                                                        ? 'Tem certeza que deseja inativar este grupo? Usuários vinculados perderão acesso às permissões deste grupo.'
                                                        : 'Tem certeza que deseja ativar este grupo?'}
                                                </AlertDialogDescription>
                                            </AlertDialogHeader>
                                            <AlertDialogFooter>
                                                <AlertDialogCancel>Cancelar</AlertDialogCancel>
                                                <AlertDialogAction
                                                    onClick={async (e) => {
                                                        e.preventDefault();
                                                        await handleGrupoAtivarInativar(grupo.id, grupo.isAtivo);
                                                    }}
                                                    style={{ backgroundColor: grupo.isAtivo ? "#dc2626" : "#22c55e" }}
                                                >
                                                    {grupo.isAtivo ? 'Sim, inativar' : 'Sim, ativar'}
                                                </AlertDialogAction>
                                            </AlertDialogFooter>
                                        </AlertDialogContent>
                                    </AlertDialog>
                                )}
                                <DropdownMenuSeparator />
                                {isPermiteExcluirGrupo && (
                                    <AlertDialog>
                                        <AlertDialogTrigger asChild>
                                            <DropdownMenuItem onSelect={e => e.preventDefault()}>
                                                <Trash /> Excluir
                                            </DropdownMenuItem>
                                        </AlertDialogTrigger>
                                        <AlertDialogContent>
                                            <AlertDialogHeader>
                                                <AlertDialogTitle>Excluir Grupo</AlertDialogTitle>
                                                <AlertDialogDescription>
                                                    Tem certeza que deseja excluir este grupo? Esta ação não poderá ser desfeita.
                                                </AlertDialogDescription>
                                            </AlertDialogHeader>
                                            <AlertDialogFooter>
                                                <AlertDialogCancel>Cancelar</AlertDialogCancel>
                                                <AlertDialogAction
                                                    onClick={async (e) => {
                                                        e.preventDefault();
                                                        await handleGrupoExcluir(grupo.id);
                                                    }}
                                                    style={{ backgroundColor: "#dc2626" }}
                                                >
                                                    Sim, excluir
                                                </AlertDialogAction>
                                            </AlertDialogFooter>
                                        </AlertDialogContent>
                                    </AlertDialog>
                                )}
                            </DropdownMenuContent>
                        </DropdownMenu>
                    </div>
                )
            },
        },
    ];

    const [sorting, setSorting] = React.useState([])
    const [columnFilters, setColumnFilters] = React.useState([])
    const [columnVisibility, setColumnVisibility] = React.useState({})
    const [rowSelection, setRowSelection] = React.useState({})

    const table = useReactTable({
        data,
        columns,
        onSortingChange: setSorting,
        onColumnFiltersChange: setColumnFilters,
        getCoreRowModel: getCoreRowModel(),
        getPaginationRowModel: getPaginationRowModel(),
        getSortedRowModel: getSortedRowModel(),
        getFilteredRowModel: getFilteredRowModel(),
        onColumnVisibilityChange: setColumnVisibility,
        onRowSelectionChange: setRowSelection,
        state: {
            sorting,
            columnFilters,
            columnVisibility,
            rowSelection,
        },
    })

    return (
        <div className="w-full">
            <div className="flex items-center justify-between py-4">
                <Input
                    placeholder="Filtrar por nome..."
                    value={table.getColumn("nome")?.getFilterValue() ?? ""}
                    onChange={(event) =>
                        table.getColumn("nome")?.setFilterValue(event.target.value)
                    }
                    className="max-w-sm"
                />
                {isPermiteAdicionar && (
                    <AdicionarGrupoSheet onGrupoCriado={handleGrupoCriado} />
                )}
                {abrirModalGrupo && (
                    <GrupoFormModal
                        grupoId={grupoIdParaEditar}
                        onClose={() => setAbrirModalGrupo(false)}
                        onSaved={async () => {
                            handleGrupoCriado(null, false);
                            setAbrirModalGrupo(false);
                        }}
                    />
                )}
            </div>
            <div className="overflow-hidden rounded-md border">
                <Table>
                    <TableHeader>
                        {table.getHeaderGroups().map((headerGroup) => (
                            <TableRow key={headerGroup.id}>
                                {headerGroup.headers.map((header) => {
                                    return (
                                        <TableHead key={header.id}>
                                            {header.isPlaceholder
                                                ? null
                                                : flexRender(
                                                    header.column.columnDef.header,
                                                    header.getContext()
                                                )}
                                        </TableHead>
                                    )
                                })}
                            </TableRow>
                        ))}
                    </TableHeader>
                    <TableBody>
                        {table.getRowModel().rows?.length ? (
                            table.getRowModel().rows.map((row) => (
                                <TableRow
                                    key={row.id}
                                    data-state={row.getIsSelected() && "selected"}
                                >
                                    {row.getVisibleCells().map((cell) => (
                                        <TableCell key={cell.id}>
                                            {flexRender(
                                                cell.column.columnDef.cell,
                                                cell.getContext()
                                            )}
                                        </TableCell>
                                    ))}
                                </TableRow>
                            ))
                        ) : (
                            <TableRow>
                                <TableCell
                                    colSpan={columns.length}
                                    className="h-24 text-center"
                                >
                                    No results.
                                </TableCell>
                            </TableRow>
                        )}
                    </TableBody>
                </Table>
            </div>
            <div className="flex items-center justify-end space-x-2 py-4">
                <div className="space-x-2">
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
        </div>
    )
}
