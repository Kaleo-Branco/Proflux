import React, { useState, useEffect } from 'react';
import { Card } from '@/components/ui/card';
import { Table, TableHeader, TableBody, TableFooter, TableHead, TableRow, TableCell, TableCaption } from '@/components/ui/table';
import { Pagination, PaginationContent, PaginationItem, PaginationLink, PaginationPrevious, PaginationNext } from '@/components/ui/pagination';
import { Progress } from '@/components/ui/progress';
import { Bar, BarChart, LineChart, Line, CartesianGrid, XAxis, YAxis, Legend, Tooltip } from "recharts";
import { ChartContainer, ChartTooltip, ChartTooltipContent, ChartLegend, ChartLegendContent } from "@/components/ui/chart";
import { Accordion, AccordionContent, AccordionItem, AccordionTrigger } from "@/components/ui/accordion";
import { useLoaderData, useNavigate } from 'react-router-dom';
import dashboardService from '@/service/dashboard/dashboardService';
import projetoService from '@/service/movimentos/projetoService';
import { Badge } from '@/components/ui/badge';

const filtros = [
    { key: 'mes', label: 'Esse mês' },
    { key: '6meses', label: 'Últimos 6 meses' },
    { key: 'ano', label: 'Esse ano' },
    { key: 'total', label: 'Total' }
];

const situacaoProjetoVariants = {
    EmAndamento: "info",
    Concluido: "default",
    Pausado: "outline",
    Cancelado: "destructive"
};

const situacaoAtividadeVariants = {
    AFazer: "secondary",
    EmProgresso: "info",
    Concluido: "default",
    Bloqueado: "destructive",
    Atraso: "warning"
};

function getFiltroDatas(filtro) {
    const now = new Date();
    let dataInicio = null, dataFinal = null;
    switch (filtro) {
        case 'mes':
            dataInicio = new Date(now.getFullYear(), now.getMonth(), 1);
            dataFinal = new Date(now.getFullYear(), now.getMonth() + 1, 0);
            break;
        case '6meses':
            dataInicio = new Date(now.getFullYear(), now.getMonth() - 5, 1);
            dataFinal = new Date(now.getFullYear(), now.getMonth() + 1, 0);
            break;
        case 'ano':
            dataInicio = new Date(now.getFullYear(), 0, 1);
            dataFinal = new Date(now.getFullYear(), 11, 31);
            break;
        case 'total':
        default:
            dataInicio = null;
            dataFinal = null;
            break;
    }
    return {
        dataInicio: dataInicio ? dataInicio.toISOString() : undefined,
        dataFinal: dataFinal ? dataFinal.toISOString() : undefined
    };
}

function PaginaPrincipal() {
    const initialDashboard = useLoaderData();
    const [selectedFiltro, setSelectedFiltro] = useState('mes');
    const [selectedSituacao, setSelectedSituacao] = useState(null);
    const [dashBoard, setDashBoard] = useState(initialDashboard);

    // Projetos
    const [projetos, setProjetos] = useState([]);
    const [page, setPage] = useState(1);
    const [pageSize] = useState(10);
    const [totalPages, setTotalPages] = useState(1);

    // Atividades
    const [atividades, setAtividades] = useState([]);
    const [atividadesPage, setAtividadesPage] = useState(1);
    const [atividadesTotalPages, setAtividadesTotalPages] = useState(1);

    const navigate = useNavigate();

    useEffect(() => {
        async function fetchDashboard() {
            const { dataInicio, dataFinal } = getFiltroDatas(selectedFiltro);
            const params = { filtro: selectedFiltro, dataInicio, dataFinal };
            if (selectedSituacao) params.situacaoAtividade = selectedSituacao;
            const response = await dashboardService.getMeuDashboard(params);
            setDashBoard(response.data);

            // Se o backend retornar atividades, filtra por situação no frontend se necessário
            let atividadesData = response.data.atividadeLista || [];
            setAtividades(atividadesData.slice((atividadesPage - 1) * pageSize, atividadesPage * pageSize));
            setAtividadesTotalPages(Math.ceil(atividadesData.length / pageSize));
        }
        fetchDashboard();
    }, [selectedFiltro, selectedSituacao, atividadesPage]);

    useEffect(() => {
        async function fetchProjetos() {
            const { dataInicio, dataFinal } = getFiltroDatas(selectedFiltro);
            const params = {
                dataInicio,
                dataFinal,
                page,
                pageSize
            };
            const response = await projetoService.getAll(params);
            setProjetos(response.data);
            setTotalPages(Math.ceil((response.total || response.data.length) / pageSize));
        }
        fetchProjetos();
    }, [selectedFiltro, page, pageSize]);

    const dadosPessoais = dashBoard.dadosPessoais || {};
    const graficoAtividade = dashBoard.graficoAtividade || {};

    // Cards de situação
    const cards = [
        {
            key: 'AFazer',
            label: 'A Fazer',
            value: dadosPessoais.qtdeAtividadesAFazer,
            description: 'Quantidade de atividades a fazer'
        },
        {
            key: 'EmProgresso',
            label: 'Em Progresso',
            value: dadosPessoais.qtdeAtividadesEmProgresso,
            description: 'Quantidade de atividas em progresso'
        },
        {
            key: 'Concluido',
            label: 'Concluídas',
            value: dadosPessoais.qtdeAtividadesConcluidas,
            description: 'Quantidade de atividades concluídas'
        },
        {
            key: 'Atraso',
            label: 'Atraso',
            value: dadosPessoais.qtdeAtividadesEmAtraso,
            description: 'Quantidade de atividades fora do prazo de entrega'
        }
    ];

    return (
        <>
            <Accordion type="single" collapsible className="w-full" defaultValue="graficoUsuario">
                {/*
                INICIO DASHBOARD DOA DADOS PESSOAIS DO USUÁRIO
                */}
                <AccordionItem value="graficoUsuario">
                    <AccordionTrigger className="py-4 px-4 font-sans text-3xl antialiased font-bold text-gray-600">Dados Pessoais</AccordionTrigger>
                    <AccordionContent className="flex flex-col gap-4 text-balance">
                        <div className="flex gap-2 px-4 pb-2">
                            {filtros.map(f => (
                                <button
                                    key={f.key}
                                    className={`px-3 py-1 rounded-full font-semibold border transition ${selectedFiltro === f.key
                                        ? 'bg-primary text-white border-primary'
                                        : 'bg-muted text-gray-600 border-gray-300'
                                        }`}
                                    onClick={() => setSelectedFiltro(f.key)}
                                >
                                    {f.label}
                                </button>
                            ))}
                        </div>
                        <div className="grid grid-cols-1 sm:grid-cols-2 md:grid-cols-4 gap-6 pb-4 px-4">
                            {cards.map(card => (
                                <Card
                                    key={card.key}
                                    className={`flex flex-col justify-between p-4 min-w-[165px] min-h-[145px] h-full rounded-lg shadow-md cursor-pointer transition hover:shadow-lg hover:bg-muted ${selectedSituacao === card.key ? 'border-2 border-primary' : ''}`}
                                    onClick={() => { setSelectedSituacao(card.key); setAtividadesPage(1); }}
                                >
                                    <div className="flex flex-col justify-between h-full flex-1">
                                        <div>
                                            <span className="font-sans text-2xl antialiased font-bold text-gray-600">
                                                {card.label}
                                            </span>
                                        </div>
                                        <div className="flex justify-center items-center flex-1">
                                            <span className="text-4xl font-bold text-muted-foreground">
                                                {card.value}
                                            </span>
                                        </div>
                                        <div>
                                            <span className="text-sm text-muted-foreground">
                                                {card.description}
                                            </span>
                                        </div>
                                    </div>
                                </Card>
                            ))}
                        </div>
                        {/* Tabela paginada de atividades */}
                        <div className="grid sm:grid-cols-1 md:grid-cols-2 gap-6 pb-4 px-4">
                            <Card className="flex flex-col justify-between p-4 min-w-[220px] min-h-[180px] rounded-lg shadow-md cursor-pointer transition hover:shadow-lg hover:bg-muted">
                                <div>
                                    <span className="font-sans text-2xl antialiased font-bold text-gray-600">
                                        Atividades
                                    </span>
                                </div>
                                <ChartContainer config={graficoAtividade.chartConfig} className="min-h-[200px] w-full">
                                    <BarChart accessibilityLayer data={graficoAtividade.chartData}>
                                        <CartesianGrid vertical={false} />
                                        <XAxis
                                            dataKey="mes"
                                            tickLine={false}
                                            tickMargin={10}
                                            axisLine={false}
                                            tickFormatter={(value) => value.slice(0, 3)}
                                        />
                                        <ChartTooltip content={<ChartTooltipContent />} />
                                        <ChartLegend content={<ChartLegendContent />} />
                                        <Bar dataKey="taskCompleted" fill="var(--color-taskCompleted)" radius={4} />
                                        <Bar dataKey="taskLate" fill="var(--color-taskLate)" radius={4} />
                                        <Bar dataKey="totalTask" fill="var(--color-totalTask)" radius={4} />
                                    </BarChart>
                                </ChartContainer>
                            </Card>
                            <Card className="flex flex-col justify-start p-4 min-w-[220px] min-h-[180px] rounded-lg shadow-md">
                                <div>
                                    <span className="font-sans text-2xl antialiased font-bold text-gray-600">
                                        Projetos
                                    </span>
                                </div>
                                <div className="flex flex-col flex-1">
                                    <Table className="mt-4 flex-1">
                                        <TableHeader>
                                            <TableRow>
                                                <TableHead className="text-center">Codigo</TableHead>
                                                <TableHead>Nome</TableHead>
                                                <TableHead>Situação</TableHead>
                                                <TableHead>Progresso</TableHead>
                                            </TableRow>
                                        </TableHeader>
                                        <TableBody>
                                            {projetos.map(projeto => (
                                                <TableRow
                                                    key={projeto.id}
                                                    className="cursor-pointer"
                                                    onClick={() => navigate(`/projeto/${projeto.id}`)}
                                                >
                                                    <TableCell className="text-center">{projeto.id}</TableCell>
                                                    <TableCell>{projeto.nomeProjeto}</TableCell>
                                                    <TableCell>
                                                        <Badge variant={situacaoProjetoVariants[projeto.situacao] || "default"}>
                                                            {projeto.situacaoDescricao}
                                                        </Badge>
                                                    </TableCell>
                                                    <TableCell>
                                                        <div className="flex items-center gap-2">
                                                            <Progress value={projeto.progresso} />
                                                            <span className="text-xs font-semibold">{projeto.progresso}%</span>
                                                        </div>
                                                    </TableCell>
                                                </TableRow>
                                            ))}
                                        </TableBody>
                                        {projetos.length === 0 && (
                                            <TableCaption>Nenhum projeto encontrado.</TableCaption>
                                        )}
                                    </Table>
                                    <div className="mt-2">
                                        <Pagination>
                                            <PaginationContent>
                                                <PaginationItem>
                                                    <PaginationPrevious
                                                        onClick={() => setPage(p => Math.max(1, p - 1))}
                                                        disabled={page === 1}
                                                    />
                                                </PaginationItem>
                                                {[...Array(totalPages)].map((_, idx) => (
                                                    <PaginationItem key={idx}>
                                                        <PaginationLink
                                                            isActive={page === idx + 1}
                                                            onClick={() => setPage(idx + 1)}
                                                        >
                                                            {idx + 1}
                                                        </PaginationLink>
                                                    </PaginationItem>
                                                ))}
                                                <PaginationItem>
                                                    <PaginationNext
                                                        onClick={() => setPage(p => Math.min(totalPages, p + 1))}
                                                        disabled={page === totalPages}
                                                    />
                                                </PaginationItem>
                                            </PaginationContent>
                                        </Pagination>
                                    </div>
                                </div>
                            </Card>
                        </div>
                        <div className="grid grid-cols-1 gap-6 pb-4 px-4">
                            <Card className="flex flex-col justify-start p-4 min-w-[220px] min-h-[180px] rounded-lg shadow-md">
                                <div>
                                    <span className="font-sans text-2xl antialiased font-bold text-gray-600">
                                        Backlog
                                    </span>
                                </div>
                                <div className="flex flex-col flex-1">
                                    <Table className="mt-4 flex-1">
                                        <TableHeader>
                                            <TableRow>
                                                <TableHead className="text-center">Código</TableHead>
                                                <TableHead>Título</TableHead>
                                                <TableHead>Situação</TableHead>
                                                <TableHead>Prazo</TableHead>
                                            </TableRow>
                                        </TableHeader>
                                        <TableBody>
                                            {atividades.map(atividade => (
                                                <TableRow
                                                    key={atividade.id}
                                                    className="cursor-pointer"
                                                    onClick={() => navigate(`/projeto/${atividade.projetoId}`)}
                                                >
                                                    <TableCell className="text-center">{atividade.id}</TableCell>
                                                    <TableCell>{atividade.titulo}</TableCell>
                                                    <TableCell>
                                                        <Badge variant={situacaoAtividadeVariants[atividade.situacao] || "default"}>
                                                            {atividade.situacaoDescription}
                                                        </Badge>
                                                    </TableCell>
                                                    <TableCell>{atividade.dataPrazo ? new Date(atividade.dataPrazo).toLocaleDateString() : '-'}</TableCell>
                                                </TableRow>
                                            ))}
                                        </TableBody>
                                        {atividades.length === 0 && (
                                            <TableCaption>Nenhuma atividade encontrada.</TableCaption>
                                        )}
                                    </Table>
                                    <div className="mt-2">
                                        <Pagination>
                                            <PaginationContent>
                                                <PaginationItem>
                                                    <PaginationPrevious
                                                        onClick={() => setAtividadesPage(p => Math.max(1, p - 1))}
                                                        disabled={atividadesPage === 1}
                                                    />
                                                </PaginationItem>
                                                {[...Array(atividadesTotalPages)].map((_, idx) => (
                                                    <PaginationItem key={idx}>
                                                        <PaginationLink
                                                            isActive={atividadesPage === idx + 1}
                                                            onClick={() => setAtividadesPage(idx + 1)}
                                                        >
                                                            {idx + 1}
                                                        </PaginationLink>
                                                    </PaginationItem>
                                                ))}
                                                <PaginationItem>
                                                    <PaginationNext
                                                        onClick={() => setAtividadesPage(p => Math.min(atividadesTotalPages, p + 1))}
                                                        disabled={atividadesPage === atividadesTotalPages}
                                                    />
                                                </PaginationItem>
                                            </PaginationContent>
                                        </Pagination>
                                    </div>
                                </div>
                            </Card>
                        </div>
                    </AccordionContent>
                </AccordionItem>
                {/*
                    FIM DASHBOARD DOA DADOS PESSOAIS DO USUÁRIO
                */}
            </Accordion>
        </>
    );
};

export default PaginaPrincipal;