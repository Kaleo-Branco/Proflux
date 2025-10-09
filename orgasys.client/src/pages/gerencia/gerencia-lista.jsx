import React, { useEffect, useState } from "react";
import { Card, CardContent } from "@/components/ui/card";
import { Input } from "@/components/ui/input";
import { Button } from "@/components/ui/button";
import { SearchIcon, Calendar as CalendarIcon } from "lucide-react";
import authorizeService from "@/utils/authorizeService";
import usuarioService from "@/service/cadastro/usuarioService";
import helperService from "@/utils/helperService";
import {
    flexRender,
    getCoreRowModel,
    getPaginationRowModel,
    useReactTable,
} from "@tanstack/react-table";
import { Pagination, PaginationContent, PaginationItem, PaginationLink, PaginationNext, PaginationPrevious } from "@/components/ui/pagination";
import { Badge } from "@/components/ui/badge";
import { PageHeader } from "@/components/ui/page-header";
import { Select, SelectTrigger, SelectValue, SelectContent, SelectItem } from "@/components/ui/select";
import { Popover, PopoverTrigger, PopoverContent } from "@/components/ui/popover";
import { Calendar } from "@/components/ui/calendar";
import { format, parseISO, endOfMonth, startOfMonth } from "date-fns";

function getDefaultMonthDates() {
    const now = new Date();
    const firstDay = startOfMonth(now);
    const lastDay = endOfMonth(now);
    return {
        dataInicio: format(firstDay, "yyyy-MM-dd"),
        dataFim: format(lastDay, "yyyy-MM-dd"),
    };
}

function GerenciaLista() {
    const [usuarios, setUsuarios] = useState([]);
    const [isLoading, setIsLoading] = useState(false);
    const [tipoDataOptions, setTipoDataOptions] = useState([]);

    // Inicializa datas com primeiro e último dia do mês atual
    const defaultDates = getDefaultMonthDates();
    const [filtros, setFiltros] = useState({
        termo: null,
        dataInicio: defaultDates.dataInicio,
        dataFim: defaultDates.dataFim,
        tipoDataGerencia: 'DataCriacao',
    });

    useEffect(() => {
        helperService.getTipoDataGerencia().then(res => {
            setTipoDataOptions(res.data || []);
        });
    }, []);

    const columns = [
        {
            accessorKey: "nome",
            header: () => <div className="text-left">Nome</div>,
            cell: ({ row }) => (
                <div className="text-left px-2 py-2">{row.getValue("nome")}</div>
            ),
        },
        {
            accessorKey: "email",
            header: () => <div className="text-left">Email</div>,
            cell: ({ row }) => (
                <div className="text-left px-2 py-2">{row.getValue("email")}</div>
            ),
        },
        {
            accessorKey: "statusDescription",
            header: () => <div className="text-center">Situação</div>,
            cell: ({ row }) => {
                const situacao = row.getValue("statusDescription");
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
        {
            accessorKey: "qtdeProjetosAtivos",
            header: () => <div className="text-center">Projetos Ativos</div>,
            cell: ({ row }) => (
                <div className="text-center">{row.getValue("qtdeProjetosAtivos")}</div>
            ),
        },
        {
            accessorKey: "qtdeAtividadesAbertas",
            header: () => <div className="text-center">Atividades Abertas</div>,
            cell: ({ row }) => (
                <div className="text-center">{row.getValue("qtdeAtividadesAbertas")}</div>
            ),
        },
        {
            accessorKey: "qtdeAtividadesConcluidas",
            header: () => <div className="text-center">Atividades Concluídas</div>,
            cell: ({ row }) => (
                <div className="text-center">{row.getValue("qtdeAtividadesConcluidas")}</div>
            ),
        },
        {
            accessorKey: "qtdeAtividadesEmAtraso",
            header: () => <div className="text-center">Atividades em Atraso</div>,
            cell: ({ row }) => (
                <div className="text-center">{row.getValue("qtdeAtividadesEmAtraso")}</div>
            ),
        },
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

    // Função para buscar usuários
    const buscarUsuarios = async (event) => {
        if (event) event.preventDefault();
        setIsLoading(true);
        try {
            const isAdmin = authorizeService.isInGrupoAdmin();
            const params = {
                buscarPor: filtros.termo,
                dataInicio: filtros.dataInicio,
                dataFim: filtros.dataFim,
                tipoDataGerencia: filtros.tipoDataGerencia,
            };
            if (!isAdmin) {
                params.isApenasGerenciados = true;
            }
            const response = await usuarioService.getUsuariosForGerencia(params);
            setUsuarios(response.data || []);
        } catch {
            setUsuarios([]);
        } finally {
            setIsLoading(false);
        }
    };

    useEffect(() => {
        buscarUsuarios();
        // eslint-disable-next-line
    }, []);

    // Funções auxiliares para datas
    const handleDateChange = (field, date) => {
        setFiltros({
            ...filtros,
            [field]: date ? format(date, "yyyy-MM-dd") : null,
        });
    };

    return (
        <>
            <PageHeader
                title="Gerência de Usuários"
                breadcrumbs={[
                    { label: "Dashboard", to: "/home" },
                    { label: "Gerência de Usuários", active: true }
                ]}
            />
            <Card>
                <CardContent>
                    <form
                        onSubmit={buscarUsuarios}
                        className="grid grid-cols-12 gap-4 mb-4"
                    >
                        <div className="col-span-4">
                            <label className="block mb-1 text-sm font-medium text-gray-700">
                                Nome ou documento do usuário
                            </label>
                            <Input
                                placeholder="Buscar por nome ou documento..."
                                value={filtros.termo || ""}
                                onChange={e => setFiltros({ ...filtros, termo: e.target.value })}
                            />
                        </div>
                        {/* Data Inicial com Popover */}
                        <div className="col-span-2">
                            <label className="block mb-1 text-sm font-medium text-gray-700">
                                Data Inicial
                            </label>
                            <Popover>
                                <PopoverTrigger asChild>
                                    <Button
                                        variant="outline"
                                        data-empty={!filtros.dataInicio}
                                        className="data-[empty=true]:text-muted-foreground w-full justify-start text-left font-normal"
                                        type="button"
                                    >
                                        <CalendarIcon className="mr-2 h-4 w-4" />
                                        {filtros.dataInicio
                                            ? format(parseISO(filtros.dataInicio), "dd/MM/yyyy")
                                            : <span>Selecione a data</span>
                                        }
                                    </Button>
                                </PopoverTrigger>
                                <PopoverContent className="w-auto p-0">
                                    <Calendar
                                        mode="single"
                                        selected={filtros.dataInicio ? parseISO(filtros.dataInicio) : undefined}
                                        onSelect={date => handleDateChange("dataInicio", date)}
                                    />
                                </PopoverContent>
                            </Popover>
                        </div>
                        {/* Data Final com Popover */}
                        <div className="col-span-2">
                            <label className="block mb-1 text-sm font-medium text-gray-700">
                                Data Final
                            </label>
                            <Popover>
                                <PopoverTrigger asChild>
                                    <Button
                                        variant="outline"
                                        data-empty={!filtros.dataFim}
                                        className="data-[empty=true]:text-muted-foreground w-full justify-start text-left font-normal"
                                        type="button"
                                    >
                                        <CalendarIcon className="mr-2 h-4 w-4" />
                                        {filtros.dataFim
                                            ? format(parseISO(filtros.dataFim), "dd/MM/yyyy")
                                            : <span>Selecione a data</span>
                                        }
                                    </Button>
                                </PopoverTrigger>
                                <PopoverContent className="w-auto p-0">
                                    <Calendar
                                        mode="single"
                                        selected={filtros.dataFim ? parseISO(filtros.dataFim) : undefined}
                                        onSelect={date => handleDateChange("dataFim", date)}
                                    />
                                </PopoverContent>
                            </Popover>
                        </div>
                        <div className="col-span-2">
                            <label className="block mb-1 text-sm font-medium text-gray-700">
                                Tipo de Data
                            </label>
                            <Select
                                value={filtros.tipoDataGerencia}
                                onValueChange={value => setFiltros({ ...filtros, tipoDataGerencia: value })}
                            >
                                <SelectTrigger className="w-[200px]">
                                    <SelectValue placeholder="Selecione..." />
                                </SelectTrigger>
                                <SelectContent>
                                    {tipoDataOptions.map((opt) => (
                                        <SelectItem key={`${opt.value}-${opt.name}`} value={opt.name} >
                                            {opt.description}
                                        </SelectItem>
                                    ))}
                                </SelectContent>
                            </Select>
                        </div>
                        <div className="col-span-2 flex items-end justify-end gap-2">
                            <Button type="submit" variant="outline" disabled={isLoading}>
                                <SearchIcon className="mr-2 h-4 w-4" />
                                Buscar
                            </Button>
                        </div>
                    </form>
                    <div className="overflow-x-auto">
                        <table className="min-w-full text-sm">
                            <thead>
                                {table.getHeaderGroups().map(headerGroup => (
                                    <tr key={headerGroup.id} className="border-b">
                                        {headerGroup.headers.map(header => (
                                            <th
                                                key={header.id}
                                                className={
                                                    header.column.id === "nome" || header.column.id === "email"
                                                        ? "px-2 py-2 text-left"
                                                        : "px-2 py-2 text-center"
                                                }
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
                                                    className={
                                                        cell.column.id === "nome" || cell.column.id === "email"
                                                            ? "px-2 py-2 text-left"
                                                            : "px-2 py-2 text-center"
                                                    }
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
                </CardContent>
            </Card>
        </>
    );
}

export default GerenciaLista;