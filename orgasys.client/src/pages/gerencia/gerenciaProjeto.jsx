import { PageHeader } from "@/components/ui/page-header";
import React, { useEffect, useState } from "react";
import { useLoaderData, useParams } from "react-router-dom";
import { Card, CardContent, CardHeader, CardFooter, CardTitle, CardDescription } from "@/components/ui/card";
import { Badge } from "@/components/ui/badge";
import { Progress } from "@/components/ui/progress";
import { Pie, PieChart, ResponsiveContainer, Tooltip, Cell, BarChart, Bar, XAxis, YAxis, CartesianGrid, Legend } from 'recharts';
import { Separator } from "@/components/ui/separator";
import { Pagination, PaginationContent, PaginationItem, PaginationLink, PaginationPrevious, PaginationNext } from '@/components/ui/pagination';
import { Table, TableHeader, TableBody, TableFooter, TableHead, TableRow, TableCell, TableCaption } from '@/components/ui/table';
import { Popover, PopoverTrigger, PopoverContent } from "@/components/ui/popover";
import { Calendar } from "@/components/ui/calendar";
import { Select, SelectTrigger, SelectValue, SelectContent, SelectItem } from "@/components/ui/select";
import { Checkbox } from "@/components/ui/checkbox"
import { Label } from "@/components/ui/label"
import { Button } from "@/components/ui/button";
import { SearchIcon, Calendar as CalendarIcon } from "lucide-react";
import { format, parseISO, endOfMonth, startOfMonth } from "date-fns";
import projetoService from "@/service/movimentos/projetoService";
import helperService from "@/utils/helperService";
import usuarioService from "@/service/cadastro/usuarioService";
import { Input } from "@/components/ui/input";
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

function GerenciaUsuario() {
    const { id: projetoId } = useParams();
    const data = useLoaderData().data;
    const dadosGerais = data?.dadosGerais || {};
    const progressoProjeto = data?.progressoProjeto || {};
    const COLORS = ['#A9A9A9', '#0088FE', '#3CB371', '#ef4444'];
    const navigate = useNavigate();
    // Inicializa datas com primeiro e último dia do mês atual
    const defaultDates = getDefaultMonthDates();

    // Atividades
    const [atividades, setAtividades] = useState([]);
    const [atividadesPage, setAtividadesPage] = useState(1);
    const [atividadesTotalPages, setAtividadesTotalPages] = useState(1);
    const [isLoadingAtividades, setIsLoadingAtividades] = useState(false);
    const atividadesPaginadas = atividades.slice(
        (atividadesPage - 1) * 10,
        atividadesPage * 10
    );
    const [graficoPizza, setGraficoPizza] = useState([]);
    useEffect(() => {
        setAtividadesTotalPages(Math.max(1, Math.ceil(atividades.length / 10)));
    }, [atividades]);
    const [tipoSituacaoAtividadeOptions, setTipoSituacaoAtividadeOptions] = useState([]);
    const [tipoDataAtividadeOptions, setTipoDataAtividadeOptions] = useState([]);

    useEffect(() => {
        helperService.getSituacaoAtividade().then(res => {
            setTipoSituacaoAtividadeOptions(res.data || []);
        });

        helperService.getTipoDataGerencia().then(res => {
            setTipoDataAtividadeOptions(res.data || []);
        });
    }, []);

    const buscarAtividades = async (event) => {
        if (event) event.preventDefault();

        try {
            if (!projetoId) return;

            setIsLoadingAtividades(true);

            const params = {
                DataInicio: filtrosAtividades.dataInicio,
                DataFim: filtrosAtividades.dataFim,
                SituacaoAtividade: filtrosAtividades.situacaoAtividade,
                TipoDataAtividade: filtrosAtividades.tipoDataAtividade,
                IsMostrarApenasSemUsuario: filtrosAtividades.isMostrarApenasSemUsuario,
            };

            const responseAtividades = await projetoService.getAtividades(projetoId, params);
            const responseGraficoAtividades = await projetoService.getProjetoForGerenciaById(projetoId, params);

            setGraficoPizza(responseGraficoAtividades.data.progressoProjeto?.graficoProgresso?.distribuicaoStatus || [])
            setAtividades(responseAtividades.data || []);
            setAtividadesTotalPages(1);
            setAtividadesPage(1);
            setIsLoadingAtividades(false);
        } catch (error) {
            setAtividades([]);
            setAtividadesTotalPages(1);
            setAtividadesPage(1);
            setIsLoadingAtividades(false);
        }
    };

    const [filtrosAtividades, setFiltrosAtividades] = useState({
        dataInicio: defaultDates.dataInicio,
        dataFim: defaultDates.dataFim,
        situacaoAtividade: null,
        tipoDataAtividade: "DataCriacao",
        isMostrarApenasSemUsuario: false
    });

    const situacaoAtividadeVariants = {
        AFazer: "secondary",
        EmProgresso: "info",
        Concluido: "default",
        Bloqueado: "destructive",
        Atraso: "warning"
    };

    const handleDateChangeAtividades = (field, date) => {
        setFiltrosAtividades({
            ...filtrosAtividades,
            [field]: date ? format(date, "yyyy-MM-dd") : null,
        });
    };

    //Usuarios e filtros de usuários
    const [usuarios, setUsuarios] = useState([]);
    const [isLoadingUsuarios, setIsLoadingUsuarios] = useState(false);
    const [filtrosUsuarios, setFiltrosUsuarios] = useState({
        buscarPor: null,
        dataInicio: defaultDates.dataInicio,
        dataFim: defaultDates.dataFim,
        tipoDataGerencia: 'DataCriacao',
    });

    // Função para buscar usuários
    const buscarUsuarios = async (event) => {
        if (event) event.preventDefault();
        setIsLoadingUsuarios(true);
        try {

            const params = {
                buscarPor: filtrosUsuarios.buscarPor,
                dataInicio: filtrosUsuarios.dataInicio,
                dataFim: filtrosUsuarios.dataFim,
                tipoDataGerencia: filtrosUsuarios.tipoDataGerencia,
            };

            const response = await usuarioService.getParticipantesProjetoGerencia(projetoId, params);
            setUsuarios(response.data || []);
        } catch {
            setUsuarios([]);
        } finally {
            setIsLoadingUsuarios(false);
        }
    };

    // Funções auxiliares para datas
    const handleDateChangeUsuarios = (field, date) => {
        setFiltrosUsuarios({
            ...filtrosUsuarios,
            [field]: date ? format(date, "yyyy-MM-dd") : null,
        });
    };

    // Paginação para usuários
    const USUARIOS_POR_PAGINA = 10;
    const [usuariosPage, setUsuariosPage] = useState(1);
    const [usuariosTotalPages, setUsuariosTotalPages] = useState(1);
    const usuariosPaginados = usuarios.slice(
        (usuariosPage - 1) * USUARIOS_POR_PAGINA,
        usuariosPage * USUARIOS_POR_PAGINA
    );

    useEffect(() => {
        setUsuariosTotalPages(Math.max(1, Math.ceil(usuarios.length / USUARIOS_POR_PAGINA)));
    }, [usuarios]);

    useEffect(() => {
        buscarAtividades();
        buscarUsuarios();
        // eslint-disable-next-line
    }, []);

    return (
        <>
            <PageHeader
                title="Gerência do Projeto"
                breadcrumbs={[
                    { label: "Dashboard", to: "/home" },
                    { label: "Gerência", to: "/gerencia" },
                    { label: "Projeto", active: true }
                ]}
            />
            <Card className="mt-5 mx-5">
                <CardHeader>
                    <div className="flex items-center gap-4">
                        <label className="text-left text-3xl font-bold text-gray-600">{dadosGerais.titulo}</label>
                        <Badge variant="default">Em Progresso</Badge>
                    </div>
                    <CardDescription>
                        {dadosGerais.descricao}
                    </CardDescription>
                </CardHeader>
                <CardContent>
                    <div className="grid grid-cols-12 gap-4 mb-4">
                        <div className="col-span-3">
                            <label className="block mb-1 font-semibold text-gray-700">
                                Data de criação:
                            </label>
                            <label className="text-sm">{dadosGerais.dataCriacao}</label>
                        </div>
                        <div className="col-span-3">
                            <label className="block mb-1 font-semibold text-gray-700">
                                Pontuação Total:
                            </label>
                            <label className="text-sm">{dadosGerais.somaPontuacao} {dadosGerais.somaPontuacao > 0 ? 'Pontos' : 'Ponto'}</label>
                        </div>
                        <div className="col-span-3">
                            <label className="block mb-1 font-semibold text-gray-700">
                                Quantidade de participantes:
                            </label>
                            <label className="text-sm">{dadosGerais.qtdeParticipantes} {dadosGerais.qtdeParticipantes > 0 ? 'Participantes' : 'Participante'}</label>
                        </div>
                        <div className="col-span-3">
                            <label className="block mb-1 font-semibold text-gray-700">
                                Quantidade de gerentes:
                            </label>
                            <label className="text-sm">{dadosGerais.qtdeGerentes} {dadosGerais.qtdeGerentes > 0 ? 'Gerentes' : 'Gerente'}</label>
                        </div>
                    </div>
                    <div className="flex flex-col items-center justify-center gap-1 mt-10">
                        <span className="text-2xl font-medium font-semibold text-gray-700">{progressoProjeto.progresso}%</span>
                        <Progress value={progressoProjeto.progresso} />
                    </div>
                </CardContent>
            </Card>
            <Card className="mt-5 mx-5">
                <CardHeader>
                    <div className="flex items-center gap-4">
                        <label className="text-left text-1xl font-bold text-gray-600">Atividades</label>
                    </div>
                    <CardDescription>
                        Analise das atividades do projeto.
                    </CardDescription>
                    <Separator />
                </CardHeader>
                <CardContent>
                    <div className="grid grid-cols-12 gap-4 mb-4">
                        <div className="col-span-6 flex flex-col">
                            {/* Informações lado a lado */}
                            <div className="flex gap-8 mb-4">
                                <div>
                                    <label className="block mb-1 font-semibold text-gray-700">
                                        Totais de atividades:
                                    </label>
                                    <label className="text-sm">{progressoProjeto.graficoProgresso.totalAtividades} {progressoProjeto.graficoProgresso.totalAtividades > 0 ? 'Atividades' : 'Atividade'}</label>
                                </div>
                                <div>
                                    <label className="block mb-1 font-semibold text-gray-700">
                                        Atividades concluidas:
                                    </label>
                                    <label className="text-sm">{progressoProjeto.graficoProgresso.atividadesConcluidas} {progressoProjeto.graficoProgresso.atividadesConcluidas > 0 ? 'Concluídas' : 'Concluida'}</label>
                                </div>
                            </div>
                            {/* Gráfico de barras */}
                            <div className="mt-4 mr-5">
                                <ResponsiveContainer width="100%" height={350}>
                                    <BarChart width={100} height={40} data={graficoPizza}>
                                        <XAxis dataKey="name" />
                                        <YAxis />
                                        <Tooltip />
                                        <Bar dataKey="quantidade">
                                            {graficoPizza.map((entry, index) => (
                                                <Cell key={`cell-${index}`} fill={COLORS[index % COLORS.length]} />
                                            ))}
                                        </Bar>
                                    </BarChart>
                                </ResponsiveContainer>
                            </div>
                        </div>
                        <div className="col-span-6">
                            <ResponsiveContainer width="100%" height={450}>
                                <PieChart>
                                    <Pie
                                        dataKey="quantidade"
                                        isAnimationActive={false}
                                        data={graficoPizza}
                                        cx="50%"
                                        cy="50%"
                                        outerRadius={150}
                                        fill="#8884d8"
                                        label
                                    >
                                        {graficoPizza.map((entry, index) => (
                                            <Cell key={`cell-${entry.name}`} fill={COLORS[index % COLORS.length]} />
                                        ))}
                                    </Pie>
                                    <Tooltip />
                                </PieChart>
                            </ResponsiveContainer>
                        </div>
                    </div>
                    <Separator />
                    <form onSubmit={buscarAtividades} className="mt-5">
                        <div className="grid grid-cols-12 gap-4 mb-4">
                            {/* Data Inicial com Popover */}
                            <div className="col-span-2">
                                <label className="block mb-1 text-sm font-medium text-gray-700">
                                    Data Inicial
                                </label>
                                <Popover>
                                    <PopoverTrigger asChild>
                                        <Button
                                            variant="outline"
                                            data-empty={!filtrosAtividades.dataInicio}
                                            className="data-[empty=true]:text-muted-foreground w-full justify-start text-left font-normal"
                                            type="button"
                                        >
                                            <CalendarIcon className="mr-2 h-4 w-4" />
                                            {filtrosAtividades.dataInicio
                                                ? format(parseISO(filtrosAtividades.dataInicio), "dd/MM/yyyy")
                                                : <span>Selecione a data</span>
                                            }
                                        </Button>
                                    </PopoverTrigger>
                                    <PopoverContent className="w-auto p-0">
                                        <Calendar
                                            mode="single"
                                            selected={filtrosAtividades.dataInicio ? parseISO(filtrosAtividades.dataInicio) : undefined}
                                            onSelect={date => handleDateChangeAtividades("dataInicio", date)}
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
                                            data-empty={!filtrosAtividades.dataFim}
                                            className="data-[empty=true]:text-muted-foreground w-full justify-start text-left font-normal"
                                            type="button"
                                        >
                                            <CalendarIcon className="mr-2 h-4 w-4" />
                                            {filtrosAtividades.dataFim
                                                ? format(parseISO(filtrosAtividades.dataFim), "dd/MM/yyyy")
                                                : <span>Selecione a data</span>
                                            }
                                        </Button>
                                    </PopoverTrigger>
                                    <PopoverContent className="w-auto p-0">
                                        <Calendar
                                            mode="single"
                                            selected={filtrosAtividades.dataFim ? parseISO(filtrosAtividades.dataFim) : undefined}
                                            onSelect={date => handleDateChangeAtividades("dataFim", date)}
                                        />
                                    </PopoverContent>
                                </Popover>
                            </div>
                            {/* Situação do Atividade */}
                            <div className="col-span-2">
                                <label className="block mb-1 text-sm font-medium text-gray-700">
                                    Situação
                                </label>
                                <Select
                                    value={filtrosAtividades.situacaoAtividade ?? null}
                                    onValueChange={value => setFiltrosAtividades({ ...filtrosAtividades, situacaoAtividade: value === null ? null : value })}
                                >
                                    <SelectTrigger className="w-full">
                                        <SelectValue placeholder="Selecione..." />
                                    </SelectTrigger>
                                    <SelectContent>
                                        <SelectItem value={null}>Todos</SelectItem>
                                        {tipoSituacaoAtividadeOptions.map((opt) => (
                                            <SelectItem key={`${opt.value}-${opt.name}`} value={opt.name}>
                                                {opt.description}
                                            </SelectItem>
                                        ))}
                                    </SelectContent>
                                </Select>
                            </div>
                            <div className="col-span-2">
                                <label className="block mb-1 text-sm font-medium text-gray-700">
                                    Tipo Data
                                </label>
                                <Select
                                    value={filtrosAtividades.tipoDataAtividade ?? null}
                                    onValueChange={value => setFiltrosAtividades({ ...filtrosAtividades, tipoDataAtividade: value })}
                                >
                                    <SelectTrigger className="w-full">
                                        <SelectValue placeholder="Selecione..." />
                                    </SelectTrigger>
                                    <SelectContent>
                                        {tipoDataAtividadeOptions.map((opt) => (
                                            <SelectItem key={`${opt.value}-${opt.name}`} value={opt.name}>
                                                {opt.description}
                                            </SelectItem>
                                        ))}
                                    </SelectContent>
                                </Select>
                            </div>
                            <div className="col-span-4">
                                <div className="flex items-center gap-3 mt-8">
                                    <Checkbox
                                        id="isMostrarApenasSemUsuario"
                                        checked={filtrosAtividades.isMostrarApenasSemUsuario}
                                        onCheckedChange={checked =>
                                            setFiltrosAtividades({ ...filtrosAtividades, isMostrarApenasSemUsuario: checked })
                                        }
                                    />
                                    <Label htmlFor="isMostrarApenasSemUsuario">Mostrar apenas atividades sem usuário</Label>
                                </div>
                            </div>
                        </div>
                        <div className="grid grid-cols-12 gap-4 mb-4">
                            <div className="col-span-12 flex items-end justify-end gap-2">
                                <Button type="submit" variant="outline" disabled={isLoadingAtividades}>
                                    <SearchIcon className="mr-2 h-4 w-4" />
                                    Buscar
                                </Button>
                            </div>
                        </div>
                        <div className="grid grid-cols-1 gap-6 pb-4 px-4">
                            <div className="flex flex-col flex-1">
                                <Table className="mt-4 flex-1">
                                    <TableHeader>
                                        <TableRow>
                                            <TableHead className="text-center">Código</TableHead>
                                            <TableHead>Título</TableHead>
                                            <TableHead>Situação</TableHead>
                                            <TableHead>Prazo</TableHead>
                                            <TableHead>Data Criação</TableHead>
                                            <TableHead>Data Conclusão</TableHead>
                                            <TableHead>Pontuação</TableHead>
                                        </TableRow>
                                    </TableHeader>
                                    <TableBody>
                                        {atividadesPaginadas.map(atividade => (
                                            <TableRow
                                                key={atividade.id}
                                            >
                                                <TableCell className="text-center">{atividade.id}</TableCell>
                                                <TableCell>{atividade.titulo}</TableCell>
                                                <TableCell>
                                                    <Badge variant={situacaoAtividadeVariants[atividade.situacao] || "default"}>
                                                        {atividade.situacaoDescription}
                                                    </Badge>
                                                </TableCell>
                                                <TableCell>{atividade.dataPrazo ? new Date(atividade.dataPrazo).toLocaleDateString() : '-'}</TableCell>
                                                <TableCell>{atividade.dataCriacao ? new Date(atividade.dataCriacao).toLocaleDateString() : '-'}</TableCell>
                                                <TableCell>{atividade.dataConclusao ? new Date(atividade.dataConclusao).toLocaleDateString() : '-'}</TableCell>
                                                <TableCell>{atividade.pontuacao}</TableCell>
                                            </TableRow>
                                        ))}
                                    </TableBody>
                                    {atividadesPaginadas.length === 0 && (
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
                        </div>
                    </form>
                </CardContent>
            </Card>
            <Card className="mt-5 mx-5">
                <CardHeader>
                    <div className="flex items-center gap-4">
                        <label className="text-left text-1xl font-bold text-gray-600">Usuários</label>
                    </div>
                    <CardDescription>
                        Usuários vinculados ao projeto.
                    </CardDescription>
                    <Separator />
                </CardHeader>
                <CardContent>
                    <form onSubmit={buscarUsuarios} className="mt-5">
                        <div className="grid grid-cols-12 gap-4 mb-4">
                            <div className="col-span-4">
                                <label className="block mb-1 text-sm font-medium text-gray-700">
                                    Nome ou documento do usuário
                                </label>
                                <Input
                                    placeholder="Buscar por nome ou documento..."
                                    value={filtrosUsuarios.buscarPor || ""}
                                    onChange={e => setFiltrosUsuarios({ ...filtrosUsuarios, buscarPor: e.target.value })}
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
                                        {tipoDataAtividadeOptions.map((opt) => (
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
                        </div>
                        <div className="grid grid-cols-1 gap-6 pb-4 px-4">
                            <div className="flex flex-col flex-1">
                                <Table className="mt-4 flex-1">
                                    <TableHeader>
                                        <TableRow>
                                            <TableHead className="text-center">Código</TableHead>
                                            <TableHead>Nome</TableHead>
                                            <TableHead>Email</TableHead>
                                            <TableHead className="text-center">Abertas</TableHead>
                                            <TableHead className="text-center">Concluídas</TableHead>
                                            <TableHead className="text-center">Em Atraso</TableHead>
                                            <TableHead className="text-center">Média de Pontos</TableHead>
                                            <TableHead className="text-center">Total de Pontos</TableHead>
                                            <TableHead className="text-center">Percentual Responsável Conclusão</TableHead>
                                        </TableRow>
                                    </TableHeader>
                                    <TableBody>
                                        {usuariosPaginados.map(usuario => (
                                            <TableRow key={usuario.id} className="cursor-pointer" onClick={() => navigate(`/gerencia/usuario/${usuario.id}`)}>
                                                <TableCell className="text-center">{usuario.id}</TableCell>
                                                <TableCell>{usuario.nome}</TableCell>
                                                <TableCell>{usuario.email}</TableCell>
                                                <TableCell className="text-center">{usuario.qtdeAtividadesAbertas}</TableCell>
                                                <TableCell className="text-center">{usuario.qtdeAtividadesConcluidas}</TableCell>
                                                <TableCell className="text-center">{usuario.qtdeAtividadesEmAtraso}</TableCell>
                                                <TableCell className="text-center">{usuario.mediaPontosProjeto}</TableCell>
                                                <TableCell className="text-center">{usuario.totalPontosProjeto}</TableCell>
                                                <TableCell className="text-center">{usuario.percentualResponsavelConclusaoProjeto}%</TableCell>
                                            </TableRow>
                                        ))}
                                    </TableBody>
                                    {usuariosPaginados.length === 0 && (
                                        <TableCaption>Nenhum usuário encontrado.</TableCaption>
                                    )}
                                </Table>
                                <div className="mt-2">
                                    <Pagination>
                                        <PaginationContent>
                                            <PaginationItem>
                                                <PaginationPrevious
                                                    onClick={() => setUsuariosPage(p => Math.max(1, p - 1))}
                                                    disabled={usuariosPage === 1}
                                                />
                                            </PaginationItem>
                                            {[...Array(usuariosTotalPages)].map((_, idx) => (
                                                <PaginationItem key={idx}>
                                                    <PaginationLink
                                                        isActive={usuariosPage === idx + 1}
                                                        onClick={() => setUsuariosPage(idx + 1)}
                                                    >
                                                        {idx + 1}
                                                    </PaginationLink>
                                                </PaginationItem>
                                            ))}
                                            <PaginationItem>
                                                <PaginationNext
                                                    onClick={() => setUsuariosPage(p => Math.min(usuariosTotalPages, p + 1))}
                                                    disabled={usuariosPage === usuariosTotalPages}
                                                />
                                            </PaginationItem>
                                        </PaginationContent>
                                    </Pagination>
                                </div>
                            </div>
                        </div>
                    </form>
                </CardContent>
            </Card>
        </>
    )
}

export default GerenciaUsuario;