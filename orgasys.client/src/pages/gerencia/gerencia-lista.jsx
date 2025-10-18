import React, { useEffect, useState } from "react";
import { Card, CardContent } from "@/components/ui/card";
import { Input } from "@/components/ui/input";
import { Button } from "@/components/ui/button";
import { SearchIcon, Calendar as CalendarIcon } from "lucide-react";
import authorizeService from "@/utils/authorizeService";
import usuarioService from "@/service/cadastro/usuarioService";
import projetoService from "@/service/movimentos/projetoService";
import helperService from "@/utils/helperService";
import { flexRender, getCoreRowModel, getPaginationRowModel, useReactTable } from "@tanstack/react-table";
import { Pagination, PaginationContent, PaginationItem, PaginationLink, PaginationNext, PaginationPrevious } from "@/components/ui/pagination";
import { Badge } from "@/components/ui/badge";
import { PageHeader } from "@/components/ui/page-header";
import { Select, SelectTrigger, SelectValue, SelectContent, SelectItem } from "@/components/ui/select";
import { Popover, PopoverTrigger, PopoverContent } from "@/components/ui/popover";
import { Calendar } from "@/components/ui/calendar";
import { format, parseISO, endOfMonth, startOfMonth } from "date-fns";
import { Tabs, TabsContent, TabsList, TabsTrigger } from "@/components/ui/tabs";
import { Progress } from "@/components/ui/progress";
import { useNavigate } from "react-router-dom";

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
    const [projetos, setProjetos] = useState([]);
    const [isLoadingUsuarios, setIsLoadingUsuarios] = useState(false);
    const [isLoadingProjetos, setIsLoadingProjetos] = useState(false);
    const [tipoDataOptions, setTipoDataOptions] = useState([]);
    const [situacaoProjetoOptions, setSituacaoProjetoOptions] = useState([]);
    const [tipoDataProjetoOption, setTipoDataProjetoOption] = useState([]);
    const navigate = useNavigate();

    // Inicializa datas com primeiro e último dia do mês atual
    const defaultDates = getDefaultMonthDates();

    const [filtrosUsuarios, setFiltrosUsuarios] = useState({
        termo: null,
        dataInicio: defaultDates.dataInicio,
        dataFim: defaultDates.dataFim,
        tipoDataGerencia: 'DataCriacao',
    });

    const [filtrosProjetos, setFiltrosProjetos] = useState({
        buscarPor: null,
        dataInicio: defaultDates.dataInicio,
        dataFim: defaultDates.dataFim,
        tipoDataProjeto: "DataCriacao",
        situacaoProjeto: "EmAndamento",
    });

    useEffect(() => {
        helperService.getTipoDataGerencia().then(res => {
            setTipoDataOptions(res.data || []);
        });

        helperService.getSituacaoProjeto().then(res => {
            setSituacaoProjetoOptions(res.data || []);
        });

        helperService.getTipoDataProjeto().then(res => {
            setTipoDataProjetoOption(res.data || []);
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

    // Colunas para tabela de projetos
    const projetosColumns = [
        {
            accessorKey: "titulo",
            header: () => <div className="text-left">Nome do Projeto</div>,
            cell: ({ row }) => (
                <div className="text-left px-2 py-2">{row.getValue("titulo")}</div>
            ),
        },
        {
            accessorKey: "descricao",
            header: () => <div className="text-left">Descrição</div>,
            cell: ({ row }) => (
                <div className="text-left px-2 py-2">{row.getValue("descricao")}</div>
            ),
        },
        {
            accessorKey: "situacaoDescricao",
            header: () => <div className="text-center">Situação</div>,
            cell: ({ row }) => {
                const situacao = row.getValue("situacaoDescricao");
                let variant = "default";
                if (situacao === "Concluído") variant = "success";
                if (situacao === "Cancelado") variant = "destructive";
                if (situacao === "Pausado") variant = "secondary";
                return (
                    <div className="flex justify-center">
                        <Badge variant={variant}>{situacao}</Badge>
                    </div>
                );
            },
        },
        {
            accessorKey: "qtdeParticipantesProjetos",
            header: () => <div className="text-center">Participantes</div>,
            cell: ({ row }) => (
                <div className="text-center">{row.getValue("qtdeParticipantesProjetos")}</div>
            ),
        },
        {
            accessorKey: "progresso",
            header: () => <div className="text-center">Progresso (%)</div>,
            cell: ({ row }) => {
                const value = row.getValue("progresso");
                return (
                    <div className="flex flex-col items-center justify-center gap-1">
                        <Progress value={value} className="w-32" />
                        <span className="text-xs font-medium">{value}%</span>
                    </div>
                );
            },
        },
        {
            accessorKey: "somaPontuacao",
            header: () => <div className="text-center">Pontuação Total</div>,
            cell: ({ row }) => (
                <div className="text-center">{row.getValue("somaPontuacao")}</div>
            ),
        },
        {
            accessorKey: "prazoDecorrido",
            header: () => <div className="text-center">Dias Decorridos</div>,
            cell: ({ row }) => (
                <div className="text-center">{row.getValue("prazoDecorrido")}</div>
            ),
        },
    ];

    // React Table para projetos
    const projetosTable = useReactTable({
        data: projetos,
        columns: projetosColumns,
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
        setIsLoadingUsuarios(true);
        try {
            const isAdmin = authorizeService.isInGrupoAdmin();
            const params = {
                buscarPor: filtrosUsuarios.termo,
                dataInicio: filtrosUsuarios.dataInicio,
                dataFim: filtrosUsuarios.dataFim,
                tipoDataGerencia: filtrosUsuarios.tipoDataGerencia,
            };
            if (!isAdmin) {
                params.isApenasGerenciados = true;
            }
            const response = await usuarioService.getUsuariosForGerencia(params);
            setUsuarios(response.data || []);
        } catch {
            setUsuarios([]);
        } finally {
            setIsLoadingUsuarios(false);
        }
    };

    // Função para buscar projetos
    const buscarProjetos = async (event) => {
        if (event) event.preventDefault();
        setIsLoadingProjetos(true);
        try {
            const params = {
                BuscarPor: filtrosProjetos.buscarPor,
                DataInicio: filtrosProjetos.dataInicio,
                DataFim: filtrosProjetos.dataFim,
                TipoDataProjeto: filtrosProjetos.tipoDataProjeto,
                SituacaoProjeto: filtrosProjetos.situacaoProjeto,
            };
            const response = await projetoService.getProjetoGerencia(params);
            setProjetos(response.data || []);
        } catch {
            setProjetos([]);
        } finally {
            setIsLoadingProjetos(false);
        }
    };

    useEffect(() => {
        buscarUsuarios();
        buscarProjetos();
        // eslint-disable-next-line
    }, []);

    // Funções auxiliares para datas
    const handleDateChangeUsuarios = (field, date) => {
        setFiltrosUsuarios({
            ...filtrosUsuarios,
            [field]: date ? format(date, "yyyy-MM-dd") : null,
        });
    };

    const handleDateChangeProjetos = (field, date) => {
        setFiltrosProjetos({
            ...filtrosProjetos,
            [field]: date ? format(date, "yyyy-MM-dd") : null,
        });
    };

    return (
        <>
            <PageHeader
                title="Gerência"
                breadcrumbs={[
                    { label: "Dashboard", to: "/home" },
                    { label: "Gerência", active: true }
                ]}
            />
            <Tabs defaultValue="projetos">
                <TabsList className="flex justify-center gap-6 pb-4 px-4 mt-10">
                    <TabsTrigger
                        value="projetos"
                        className="flex-1 max-w-[300px] h-14 text-3xl font-bold text-muted-foreground rounded-lg transition-colors
                                   data-[state=active]:bg-primary data-[state=active]:text-white data-[state=active]:shadow-lg
                                   flex items-center justify-center"
                    >
                        Projetos
                    </TabsTrigger>
                    <TabsTrigger
                        value="usuarios"
                        className="flex-1 max-w-[300px] h-14 text-3xl font-bold text-muted-foreground rounded-lg transition-colors
                                   data-[state=active]:bg-primary data-[state=active]:text-white data-[state=active]:shadow-lg
                                   flex items-center justify-center"
                    >
                        Usuários
                    </TabsTrigger>
                </TabsList>
                <TabsContent value="projetos" className="mt-3 px-3">
                    <Card>
                        <CardContent>
                            <form onSubmit={buscarProjetos}>
                                <div className="grid grid-cols-12 gap-4 mb-4">
                                    <div className="col-span-4">
                                        <label className="block mb-1 text-sm font-medium text-gray-700">
                                            Nome do Projeto
                                        </label>
                                        <Input
                                            placeholder="Buscar por nome do projeto..."
                                            value={filtrosProjetos.buscarPor || ""}
                                            onChange={e => setFiltrosProjetos({ ...filtrosProjetos, buscarPor: e.target.value })}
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
                                                    data-empty={!filtrosProjetos.dataInicio}
                                                    className="data-[empty=true]:text-muted-foreground w-full justify-start text-left font-normal"
                                                    type="button"
                                                >
                                                    <CalendarIcon className="mr-2 h-4 w-4" />
                                                    {filtrosProjetos.dataInicio
                                                        ? format(parseISO(filtrosProjetos.dataInicio), "dd/MM/yyyy")
                                                        : <span>Selecione a data</span>
                                                    }
                                                </Button>
                                            </PopoverTrigger>
                                            <PopoverContent className="w-auto p-0">
                                                <Calendar
                                                    mode="single"
                                                    selected={filtrosProjetos.dataInicio ? parseISO(filtrosProjetos.dataInicio) : undefined}
                                                    onSelect={date => handleDateChangeProjetos("dataInicio", date)}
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
                                                    data-empty={!filtrosProjetos.dataFim}
                                                    className="data-[empty=true]:text-muted-foreground w-full justify-start text-left font-normal"
                                                    type="button"
                                                >
                                                    <CalendarIcon className="mr-2 h-4 w-4" />
                                                    {filtrosProjetos.dataFim
                                                        ? format(parseISO(filtrosProjetos.dataFim), "dd/MM/yyyy")
                                                        : <span>Selecione a data</span>
                                                    }
                                                </Button>
                                            </PopoverTrigger>
                                            <PopoverContent className="w-auto p-0">
                                                <Calendar
                                                    mode="single"
                                                    selected={filtrosProjetos.dataFim ? parseISO(filtrosProjetos.dataFim) : undefined}
                                                    onSelect={date => handleDateChangeProjetos("dataFim", date)}
                                                />
                                            </PopoverContent>
                                        </Popover>
                                    </div>
                                    {/* Tipo de Data do Projeto */}
                                    <div className="col-span-2">
                                        <label className="block mb-1 text-sm font-medium text-gray-700">
                                            Tipo de Data
                                        </label>
                                        <Select
                                            value={filtrosProjetos.tipoDataProjeto}
                                            onValueChange={value => setFiltrosProjetos({ ...filtrosProjetos, tipoDataProjeto: value })}
                                        >
                                            <SelectTrigger className="w-full">
                                                <SelectValue placeholder="Selecione..." />
                                            </SelectTrigger>
                                            <SelectContent>
                                                {tipoDataProjetoOption.map((opt) => (
                                                    <SelectItem key={`${opt.value}-${opt.name}`} value={opt.name}>
                                                        {opt.description}
                                                    </SelectItem>
                                                ))}
                                            </SelectContent>
                                        </Select>
                                    </div>
                                    {/* Situação do Projeto */}
                                    <div className="col-span-2">
                                        <label className="block mb-1 text-sm font-medium text-gray-700">
                                            Situação do Projeto
                                        </label>
                                        <Select
                                            value={filtrosProjetos.situacaoProjeto}
                                            onValueChange={value => setFiltrosProjetos({ ...filtrosProjetos, situacaoProjeto: value })}
                                        >
                                            <SelectTrigger className="w-full">
                                                <SelectValue placeholder="Selecione..." />
                                            </SelectTrigger>
                                            <SelectContent>
                                                {situacaoProjetoOptions.map((opt) => (
                                                    <SelectItem key={`${opt.value}-${opt.name}`} value={opt.name}>
                                                        {opt.description}
                                                    </SelectItem>
                                                ))}
                                            </SelectContent>
                                        </Select>
                                    </div>
                                </div>
                                <div className="grid grid-cols-12 gap-4 mb-4">
                                    <div className="col-span-12 flex items-end justify-end gap-2">
                                        <Button type="submit" variant="outline" disabled={isLoadingProjetos}>
                                            <SearchIcon className="mr-2 h-4 w-4" />
                                            Buscar
                                        </Button>
                                    </div>
                                </div>
                            </form>
                        </CardContent>
                    </Card>
                    <Card className="mt-5">
                        <CardContent>
                            <div className="overflow-x-auto">
                                <table className="min-w-full text-sm">
                                    <thead>
                                        {projetosTable.getHeaderGroups().map(headerGroup => (
                                            <tr key={headerGroup.id} className="border-b">
                                                {headerGroup.headers.map(header => (
                                                    <th
                                                        key={header.id}
                                                        className={
                                                            header.column.id === "Titulo" || header.column.id === "Descricao"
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
                                        {projetosTable.getRowModel().rows.length === 0 ? (
                                            <tr>
                                                <td colSpan={projetosColumns.length} className="text-center py-4">
                                                    {isLoadingProjetos ? 'Carregando...' : 'Nenhum projeto encontrado.'}
                                                </td>
                                            </tr>
                                        ) : (
                                            projetosTable.getRowModel().rows.map(row => (
                                                <tr
                                                    key={row.id}
                                                    className="border-b hover:bg-muted cursor-pointer transition"
                                                    onClick={() => navigate(`/gerencia/projeto/${row.original.id}`)}
                                                >
                                                    {row.getVisibleCells().map(cell => (
                                                        <td
                                                            key={cell.id}
                                                            className={
                                                                cell.column.id === "Titulo" || cell.column.id === "Descricao"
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
                                                        projetosTable.previousPage();
                                                    }}
                                                    aria-disabled={!projetosTable.getCanPreviousPage()}
                                                    className={!projetosTable.getCanPreviousPage() ? "pointer-events-none opacity-50" : ""}
                                                />
                                            </PaginationItem>
                                            {Array.from({ length: projetosTable.getPageCount() }).map((_, idx) => (
                                                <PaginationItem key={idx}>
                                                    <PaginationLink
                                                        href="#"
                                                        isActive={projetosTable.getState().pagination.pageIndex === idx}
                                                        onClick={e => {
                                                            e.preventDefault();
                                                            projetosTable.setPageIndex(idx);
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
                                                        projetosTable.nextPage();
                                                    }}
                                                    aria-disabled={!projetosTable.getCanNextPage()}
                                                    className={!projetosTable.getCanNextPage() ? "pointer-events-none opacity-50" : ""}
                                                />
                                            </PaginationItem>
                                        </PaginationContent>
                                    </Pagination>
                                </div>
                            </div>  
                        </CardContent>
                    </Card>
                </TabsContent>
                <TabsContent value="usuarios" className="mt-3 px-3">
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
                                        value={filtrosUsuarios.termo || ""}
                                        onChange={e => setFiltrosUsuarios({ ...filtrosUsuarios, termo: e.target.value })}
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
                                                data-empty={!filtrosUsuarios.dataInicio}
                                                className="data-[empty=true]:text-muted-foreground w-full justify-start text-left font-normal"
                                                type="button"
                                            >
                                                <CalendarIcon className="mr-2 h-4 w-4" />
                                                {filtrosUsuarios.dataInicio
                                                    ? format(parseISO(filtrosUsuarios.dataInicio), "dd/MM/yyyy")
                                                    : <span>Selecione a data</span>
                                                }
                                            </Button>
                                        </PopoverTrigger>
                                        <PopoverContent className="w-auto p-0">
                                            <Calendar
                                                mode="single"
                                                selected={filtrosUsuarios.dataInicio ? parseISO(filtrosUsuarios.dataInicio) : undefined}
                                                onSelect={date => handleDateChangeUsuarios("dataInicio", date)}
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
                                                data-empty={!filtrosUsuarios.dataFim}
                                                className="data-[empty=true]:text-muted-foreground w-full justify-start text-left font-normal"
                                                type="button"
                                            >
                                                <CalendarIcon className="mr-2 h-4 w-4" />
                                                {filtrosUsuarios.dataFim
                                                    ? format(parseISO(filtrosUsuarios.dataFim), "dd/MM/yyyy")
                                                    : <span>Selecione a data</span>
                                                }
                                            </Button>
                                        </PopoverTrigger>
                                        <PopoverContent className="w-auto p-0">
                                            <Calendar
                                                mode="single"
                                                selected={filtrosUsuarios.dataFim ? parseISO(filtrosUsuarios.dataFim) : undefined}
                                                onSelect={date => handleDateChangeUsuarios("dataFim", date)}
                                            />
                                        </PopoverContent>
                                    </Popover>
                                </div>
                                <div className="col-span-2">
                                    <label className="block mb-1 text-sm font-medium text-gray-700">
                                        Tipo de Data
                                    </label>
                                    <Select
                                        value={filtrosUsuarios.tipoDataGerencia}
                                        onValueChange={value => setFiltrosUsuarios({ ...filtrosUsuarios, tipoDataGerencia: value })}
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
                                    <Button type="submit" variant="outline" disabled={isLoadingUsuarios}>
                                        <SearchIcon className="mr-2 h-4 w-4" />
                                        Buscar
                                    </Button>
                                </div>
                            </form>
                        </CardContent>
                    </Card>
                    <Card className="mt-5">
                        <CardContent>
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
                                                    {isLoadingUsuarios ? 'Carregando...' : 'Nenhum usuário encontrado.'}
                                                </td>
                                            </tr>
                                        ) : (
                                            table.getRowModel().rows.map(row => (
                                                <tr
                                                    key={row.id}
                                                    className="border-b hover:bg-muted cursor-pointer transition"
                                                    onClick={() => navigate(`/gerencia/usuario/${row.original.id}`)}
                                                >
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
                </TabsContent>
            </Tabs>            
        </>
    );
}

export default GerenciaLista;