import { Button } from '@/components/ui/button'
import { Card, CardContent } from '@/components/ui/card'
import { Form, FormControl, FormField, FormItem, FormLabel } from '@/components/ui/form'
import { Input } from '@/components/ui/input'
import { Select, SelectContent, SelectItem, SelectTrigger, SelectValue } from '@/components/ui/select'
import { useToast } from '@/context/ToastContext'
import helperService from '@/utils/helperService'
import { SearchIcon, ArrowUpDown, Eye } from 'lucide-react'
import React, { useEffect, useMemo, useState } from 'react'
import { useForm } from 'react-hook-form'
import projetoService from '@/service/movimentos/projetoService'
import { Table, TableBody, TableCell, TableHead, TableHeader, TableRow } from '@/components/ui/table'
import { Badge } from '@/components/ui/badge'
import { Progress } from '@/components/ui/progress'
import { Pagination, PaginationContent, PaginationItem, PaginationLink, PaginationNext, PaginationPrevious } from '@/components/ui/pagination'
import { flexRender, getCoreRowModel, getPaginationRowModel, getSortedRowModel, useReactTable } from '@tanstack/react-table'
import { DropdownMenu, DropdownMenuContent, DropdownMenuItem, DropdownMenuLabel, DropdownMenuSeparator, DropdownMenuTrigger } from '@/components/ui/dropdown-menu'
import { useNavigate } from 'react-router-dom';

function TabelaProjeto() {
    const { showToast } = useToast();
    const [isLoading, setIsLoading] = useState(false);
    const [situacaoProjeto, setSituacaoProjeto] = useState([]);
    const [projetosLista, setProjetosLista] = useState([]);
    const navigate = useNavigate();

    const formBuscaProjetos = useForm({
        defaultValues: {
            nomeProjeto: "",
            situacaoProjeto: "EmAndamento",
            dataInicio: "",
            dataFinal: "",
        }
    });

    const buscaProjetos = async (filtro) => {
        setIsLoading(true);
        projetoService.getAll(filtro)
            .then((response) => {
                setProjetosLista(response.data || []);
            })
            .catch(() => {
                showToast('error', 'Erro ao buscar projetos.');
            })
            .finally(() => {
                setIsLoading(false);
            });
    };

    useEffect(() => {
        helperService.getSituacaoProjeto()
            .then((response) => setSituacaoProjeto(response.data || []))
            .catch(() => { });
    }, []);

    useEffect(() => {
        const valores = formBuscaProjetos.getValues();
        buscaProjetos(valores);
    }, []);

    const columns = useMemo(() => [
        {
            accessorKey: 'nomeProjeto',
            header: () => <div className="w-full text-left">Nome do Projeto</div>,
            cell: ({ row }) => (
                <div className="w-full capitalize">{row.getValue('nomeProjeto')}</div>
            ),
        },
        {
            accessorKey: 'situacao',
            header: ({ column }) => (
                <div className="w-full text-center">
                    <Button
                        variant="ghost"
                        onClick={() => column.toggleSorting(column.getIsSorted() === 'asc')}
                    >
                        Situação
                        <ArrowUpDown />
                    </Button>
                </div>
            ),
            cell: ({ row }) => {
                const situacao = row.getValue('situacao');
                const descricao = row.original?.situacaoDescricao || situacao;

                let variant = 'default';
                if (situacao === 'Concluido') variant = 'secondary';
                else if (situacao === 'Pausado') variant = 'outline';
                else if (situacao === 'Cancelado') variant = 'destructive';

                return (
                    <div className="w-full flex justify-center">
                        <Badge variant={variant}>{descricao}</Badge>
                    </div>
                );
            },
            sortingFn: 'alphanumeric',
        },
        {
            accessorKey: 'progresso',
            header: ({ column }) => (
                <div className="w-full text-center">
                    <Button
                        variant="ghost"
                        onClick={() => column.toggleSorting(column.getIsSorted() === 'asc')}
                    >
                        Progresso
                        <ArrowUpDown />
                    </Button>
                </div>
            ),
            cell: ({ row }) => {
                const progresso = Number(row.getValue('progresso') || 0);
                return (
                    <div className="w-full flex items-center gap-3">
                        <div className="min-w-40 w-full">
                            <Progress value={progresso} />
                        </div>
                        <span className="text-sm text-muted-foreground w-10 text-right">{progresso}%</span>
                    </div>
                );
            },
            sortingFn: 'basic',
        },
        {
            id: 'actions',
            enableHiding: false,
            cell: ({ row }) => {
                const projeto = row.original;
                return (
                    <div className="text-right">
                        <DropdownMenu>
                            <DropdownMenuTrigger asChild>
                                <Button variant="outline">Opções</Button>
                            </DropdownMenuTrigger>
                            <DropdownMenuContent align="end">
                                <DropdownMenuLabel>Detalhes do Projeto</DropdownMenuLabel>
                                <DropdownMenuSeparator />
                                <DropdownMenuItem onClick={() => navigate(`/projeto/${projeto.id}`)}>
                                    <Eye className="mr-2 h-4 w-4" /> Ver
                                </DropdownMenuItem>
                            </DropdownMenuContent>
                        </DropdownMenu>
                    </div>
                );
            },
        },
    ], [navigate, showToast]);

    const [sorting, setSorting] = useState([]);

    const table = useReactTable({
        data: projetosLista,
        columns,
        onSortingChange: setSorting,
        getCoreRowModel: getCoreRowModel(),
        getPaginationRowModel: getPaginationRowModel(),
        getSortedRowModel: getSortedRowModel(),
        state: { sorting },
    });

    return (
        <div className="flex grid grid-cols-12 gap-4 p-4">
            <Card className="col-span-12" disabled={isLoading}>
                <Form {...formBuscaProjetos}>
                    <form onSubmit={formBuscaProjetos.handleSubmit(buscaProjetos)}>
                        <CardContent>
                            <div className="grid grid-cols-12 gap-4">
                                <FormField
                                    control={formBuscaProjetos.control}
                                    name="nomeProjeto"
                                    render={({ field }) => (
                                        <FormItem className="col-span-4">
                                            <FormLabel>Nome do Projeto</FormLabel>
                                            <FormControl>
                                                <Input type="text" placeholder="Nome do projeto" {...field} />
                                            </FormControl>
                                        </FormItem>
                                    )}
                                />
                                <FormField
                                    control={formBuscaProjetos.control}
                                    name="situacaoProjeto"
                                    render={({ field }) => (
                                        <FormItem className="col-span-2 w-full">
                                            <FormLabel>Situação</FormLabel>
                                            <Select value={field.value} onValueChange={field.onChange}>
                                                <FormControl>
                                                    <SelectTrigger className="w-full">
                                                        <SelectValue placeholder="Selecione..." />
                                                    </SelectTrigger>
                                                </FormControl>
                                                <SelectContent>
                                                    {situacaoProjeto.map((situacao) => (
                                                        <SelectItem key={`${situacao.value}-${situacao.name}`} value={situacao.name}>
                                                            {situacao.description}
                                                        </SelectItem>
                                                    ))}
                                                </SelectContent>
                                            </Select>
                                        </FormItem>
                                    )}
                                />
                                <FormField
                                    control={formBuscaProjetos.control}
                                    name="dataInicio"
                                    render={({ field }) => (
                                        <FormItem className="col-span-2">
                                            <FormLabel>Data Início</FormLabel>
                                            <FormControl>
                                                <Input type="date" {...field} />
                                            </FormControl>
                                        </FormItem>
                                    )}
                                />
                                <FormField
                                    control={formBuscaProjetos.control}
                                    name="dataFinal"
                                    render={({ field }) => (
                                        <FormItem className="col-span-2">
                                            <FormLabel>Data Final</FormLabel>
                                            <FormControl>
                                                <Input type="date" {...field} />
                                            </FormControl>
                                        </FormItem>
                                    )}
                                />
                                <div className="flex flex-row-reverse col-span-2 place-items-end">
                                    <Button type="submit" disabled={isLoading}>
                                        <SearchIcon className="mr-2 h-4 w-4" />
                                        {isLoading ? 'Buscando...' : 'Buscar'}
                                    </Button>
                                </div>
                            </div>
                        </CardContent>
                    </form>
                </Form>
            </Card>
            <Card className="col-span-12">
                <CardContent>
                    <div className="overflow-hidden rounded-md border">
                        <Table>
                            <TableHeader>
                                {table.getHeaderGroups().map((headerGroup) => (
                                    <TableRow key={headerGroup.id}>
                                        {headerGroup.headers.map((header) => (
                                            <TableHead key={header.id}>
                                                {header.isPlaceholder ? null : (
                                                    flexRender(header.column.columnDef.header, header.getContext())
                                                )}
                                            </TableHead>
                                        ))}
                                    </TableRow>
                                ))}
                            </TableHeader>
                            <TableBody>
                                {table.getRowModel().rows?.length ? (
                                    table.getRowModel().rows.map((row) => (
                                        <TableRow key={row.id}>
                                            {row.getVisibleCells().map((cell) => (
                                                <TableCell key={cell.id}>
                                                    {flexRender(cell.column.columnDef.cell, cell.getContext())}
                                                </TableCell>
                                            ))}
                                        </TableRow>
                                    ))
                                ) : (
                                    <TableRow>
                                        <TableCell colSpan={columns.length} className="h-24 text-center">
                                            {isLoading ? 'Carregando...' : 'Nenhum resultado.'}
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
                                            onClick={(e) => {
                                                e.preventDefault();
                                                table.previousPage();
                                            }}
                                            aria-disabled={!table.getCanPreviousPage()}
                                            className={!table.getCanPreviousPage() ? 'pointer-events-none opacity-50' : ''}
                                        />
                                    </PaginationItem>
                                    {Array.from({ length: table.getPageCount() }).map((_, idx) => (
                                        <PaginationItem key={idx}>
                                            <PaginationLink
                                                href="#"
                                                isActive={table.getState().pagination?.pageIndex === idx}
                                                onClick={(e) => {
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
                                            onClick={(e) => {
                                                e.preventDefault();
                                                table.nextPage();
                                            }}
                                            aria-disabled={!table.getCanNextPage()}
                                            className={!table.getCanNextPage() ? 'pointer-events-none opacity-50' : ''}
                                        />
                                    </PaginationItem>
                                </PaginationContent>
                            </Pagination>
                        </div>
                    </div>
                </CardContent>
            </Card>
        </div>
    );
};

export default TabelaProjeto;