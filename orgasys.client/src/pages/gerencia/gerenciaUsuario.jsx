import { PageHeader } from "@/components/ui/page-header";
import React, { useEffect, useState } from "react";
import { useParams } from "react-router-dom";
import { Card, CardContent, CardHeader, CardTitle, CardDescription } from "@/components/ui/card";
import { Pie, PieChart, ResponsiveContainer, Tooltip, Cell } from 'recharts';
import { Separator } from "@/components/ui/separator";
import { Popover, PopoverTrigger, PopoverContent } from "@/components/ui/popover";
import { Calendar } from "@/components/ui/calendar";
import { Select, SelectTrigger, SelectValue, SelectContent, SelectItem } from "@/components/ui/select";
import { Button } from "@/components/ui/button";
import { SearchIcon, Calendar as CalendarIcon } from "lucide-react";
import { format, parseISO, endOfMonth, startOfMonth } from "date-fns";
import usuarioService from "@/service/cadastro/usuarioService";
import helperService from "@/utils/helperService";
import projetoService from "@/service/movimentos/projetoService";
import { Input } from "@/components/ui/input";
import { Table, TableBody, TableCell, TableHead, TableHeader, TableRow, TableCaption } from "@/components/ui/table";
import { Progress } from "@/components/ui/progress";
import { Pagination, PaginationContent, PaginationItem, PaginationLink, PaginationPrevious, PaginationNext } from '@/components/ui/pagination';
import { Badge } from "@/components/ui/badge";

function getDefaultMonthDates() {
    const now = new Date();
    const firstDay = startOfMonth(now);
    const lastDay = endOfMonth(now);
    return {
        dataInicio: format(firstDay, "yyyy-MM-dd"),
        dataFim: format(lastDay, "yyyy-MM-dd"),
    };
}

const situacaoProjetoVariants = {
    EmAndamento: "info",
    Concluido: "default",
    Pausado: "outline",
    Cancelado: "destructive"
};

function GerenciaUsuario() {
    const { id: usuarioId } = useParams();
    const [dadosUsuario, setDadosUsuario] = useState(null);
    const [isLoading, setIsLoading] = useState(true);
    const defaultDates = getDefaultMonthDates();
    const COLORS = ['#A9A9A9', '#0088FE', '#3CB371', '#ef4444'];

    const [filtros, setFiltros] = useState({
        dataInicio: defaultDates.dataInicio,
        dataFim: defaultDates.dataFim,
        tipoDataGerencia: 'DataCriacao',
        projetoId: null,
    });

    const [tipoDataOptions, setTipoDataOptions] = useState([]);
    const [projetosOptions, setProjetosOptions] = useState([]);
    const [projetosTabela, setProjetosTabela] = useState([]);
    const [filtrosProjetos, setFiltrosProjetos] = useState({
        nomeProjeto: '',
        dataInicio: null,
        dataFinal: null,
    });

    // Paginação para a tabela de projetos
    const [projetosPage, setProjetosPage] = useState(1);
    const [projetosTotalPages, setProjetosTotalPages] = useState(1);
    const projetosPaginados = projetosTabela.slice(
        (projetosPage - 1) * 5,
        projetosPage * 5
    );

    useEffect(() => {
        setProjetosTotalPages(Math.max(1, Math.ceil(projetosTabela.length / 5)));
    }, [projetosTabela]);


    const buscarProjetosTabela = async (event) => {
        if (event) event.preventDefault();
        try {
            const params = {
                nomeProjeto: filtrosProjetos.nomeProjeto,
                dataInicio: filtrosProjetos.dataInicio,
                dataFinal: filtrosProjetos.dataFinal,
            };
            const res = await projetoService.getProjetosDoUsuario(usuarioId, params);
            setProjetosTabela(res.data || []);
            setProjetosPage(1);
        } catch (error) {
            console.error("Erro ao buscar projetos do usuário:", error);
        }
    };

    useEffect(() => {
        helperService.getTipoDataGerencia().then(res => {
            setTipoDataOptions(res.data || []);
        });
        projetoService.getProjetosDoUsuario(usuarioId).then(res => {
            setProjetosOptions(res.data || []);
        });
        buscarProjetosTabela();
        // eslint-disable-next-line
    }, [usuarioId]);

    const buscarDados = async (event) => {
        if (event) event.preventDefault();
        setIsLoading(true);
        try {
            const params = {
                dataInicio: filtros.dataInicio,
                dataFim: filtros.dataFim,
                tipoDataGerencia: filtros.tipoDataGerencia,
                projetoId: filtros.projetoId,
            };
            const response = await usuarioService.getUsuarioForGerenciaById(usuarioId, params);
            setDadosUsuario(response.data);
        } catch (error) {
            console.error("Erro ao buscar dados de gerência do usuário:", error);
            setDadosUsuario(null);
        } finally {
            setIsLoading(false);
        }
    };

    useEffect(() => {
        buscarDados();
        // eslint-disable-next-line
    }, [usuarioId]);

    const handleDateChange = (field, date) => {
        setFiltros({
            ...filtros,
            [field]: date ? format(date, "yyyy-MM-dd") : null,
        });
    };

    const handleFiltroProjetoDateChange = (field, date) => {
        setFiltrosProjetos({
            ...filtrosProjetos,
            [field]: date ? format(date, "yyyy-MM-dd") : null,
        });
    };

    if (isLoading) {
        return <div>Carregando...</div>;
    }

    if (!dadosUsuario) {
        return <div>Usuário não encontrado.</div>;
    }

    const { usuario, totalProjetos, totalAtividades, totalAtividadesConcluidas, totalAtividadesAbertas, totalAtividadesEmAtraso, totalPontos, mediaPontos, distribuicaoStatusAtividades } = dadosUsuario;

    return (
        <>
            <PageHeader
                title="Gerência do Usuário"
                breadcrumbs={[
                    { label: "Dashboard", to: "/home" },
                    { label: "Gerência", to: "/gerencia" },
                    { label: "Usuário", active: true }
                ]}
            />

            <Card className="mt-5 mx-5">
                <CardHeader>
                    <CardTitle className="text-3xl font-bold text-gray-600">{usuario.nome}</CardTitle>
                    <CardDescription>{usuario.email}</CardDescription>
                </CardHeader>
                <CardContent>
                    <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-4 gap-4">
                        <Card>
                            <CardHeader>
                                <CardTitle>{totalProjetos}</CardTitle>
                                <CardDescription>Projetos</CardDescription>
                            </CardHeader>
                        </Card>
                        <Card>
                            <CardHeader>
                                <CardTitle>{totalAtividades}</CardTitle>
                                <CardDescription>Total de Atividades</CardDescription>
                            </CardHeader>
                        </Card>
                        <Card>
                            <CardHeader>
                                <CardTitle>{totalAtividadesConcluidas}</CardTitle>
                                <CardDescription>Atividades Concluídas</CardDescription>
                            </CardHeader>
                        </Card>
                        <Card>
                            <CardHeader>
                                <CardTitle>{totalAtividadesEmAtraso}</CardTitle>
                                <CardDescription>Atividades em Atraso</CardDescription>
                            </CardHeader>
                        </Card>
                    </div>
                </CardContent>
            </Card>

            <Card className="mt-5 mx-5">
                <CardHeader>
                    <CardTitle>Análise de Atividades</CardTitle>
                    <Separator />
                </CardHeader>
                <CardContent>
                    <form onSubmit={buscarDados} className="mb-5">
                        <div className="grid grid-cols-12 gap-4 mb-4">
                            <div className="col-span-3">
                                <label className="block mb-1 text-sm font-medium text-gray-700">Data Inicial</label>
                                <Popover>
                                    <PopoverTrigger asChild>
                                        <Button variant="outline" className="w-full justify-start text-left font-normal">
                                            <CalendarIcon className="mr-2 h-4 w-4" />
                                            {filtros.dataInicio ? format(parseISO(filtros.dataInicio), "dd/MM/yyyy") : <span>Selecione</span>}
                                        </Button>
                                    </PopoverTrigger>
                                    <PopoverContent className="w-auto p-0">
                                        <Calendar mode="single" selected={filtros.dataInicio ? parseISO(filtros.dataInicio) : undefined} onSelect={date => handleDateChange("dataInicio", date)} />
                                    </PopoverContent>
                                </Popover>
                            </div>
                            <div className="col-span-3">
                                <label className="block mb-1 text-sm font-medium text-gray-700">Data Final</label>
                                <Popover>
                                    <PopoverTrigger asChild>
                                        <Button variant="outline" className="w-full justify-start text-left font-normal">
                                            <CalendarIcon className="mr-2 h-4 w-4" />
                                            {filtros.dataFim ? format(parseISO(filtros.dataFim), "dd/MM/yyyy") : <span>Selecione</span>}
                                        </Button>
                                    </PopoverTrigger>
                                    <PopoverContent className="w-auto p-0">
                                        <Calendar mode="single" selected={filtros.dataFim ? parseISO(filtros.dataFim) : undefined} onSelect={date => handleDateChange("dataFim", date)} />
                                    </PopoverContent>
                                </Popover>
                            </div>
                            <div className="col-span-2">
                                <label className="block mb-1 text-sm font-medium text-gray-700">Tipo de Data</label>
                                <Select value={filtros.tipoDataGerencia} onValueChange={value => setFiltros({ ...filtros, tipoDataGerencia: value })}>
                                    <SelectTrigger>
                                        <SelectValue placeholder="Selecione..." />
                                    </SelectTrigger>
                                    <SelectContent>
                                        {tipoDataOptions.map((opt) => (
                                            <SelectItem key={`${opt.value}-${opt.name}`} value={opt.name}>{opt.description}</SelectItem>
                                        ))}
                                    </SelectContent>
                                </Select>
                            </div>
                            <div className="col-span-3">
                                <label className="block mb-1 text-sm font-medium text-gray-700">Projeto</label>
                                <Select
                                    value={filtros.projetoId ? String(filtros.projetoId) : "null"}
                                    onValueChange={value => setFiltros({ ...filtros, projetoId: value === "null" ? null : Number(value) })}
                                >
                                    <SelectTrigger>
                                        <SelectValue placeholder="Todos" />
                                    </SelectTrigger>
                                    <SelectContent>
                                        <SelectItem value="null">Todos</SelectItem>
                                        {projetosOptions.map((opt) => (
                                            <SelectItem key={opt.id} value={String(opt.id)}>{opt.nomeProjeto}</SelectItem>
                                        ))}
                                    </SelectContent>
                                </Select>
                            </div>
                            <div className="col-span-1 flex items-end">
                                <Button type="submit" className="w-full" disabled={isLoading}>
                                    <SearchIcon className="mr-2 h-4 w-4" />
                                    Buscar
                                </Button>
                            </div>
                        </div>
                    </form>
                    <div className="grid grid-cols-1 md:grid-cols-2 gap-8 items-center">
                        <div>
                            <ResponsiveContainer width="100%" height={300}>
                                <PieChart>
                                    <Pie data={distribuicaoStatusAtividades} dataKey="quantidade" nameKey="name" cx="50%" cy="50%" outerRadius={100} fill="#8884d8" label>
                                        {distribuicaoStatusAtividades.map((entry, index) => (
                                            <Cell key={`cell-${index}`} fill={COLORS[index % COLORS.length]} />
                                        ))}
                                    </Pie>
                                    <Tooltip />
                                </PieChart>
                            </ResponsiveContainer>
                        </div>
                        <div className="flex flex-col gap-4">
                            <Card>
                                <CardHeader>
                                    <CardTitle>{totalPontos}</CardTitle>
                                    <CardDescription>Total de Pontos Concluídos</CardDescription>
                                </CardHeader>
                            </Card>
                            <Card>
                                <CardHeader>
                                    <CardTitle>{mediaPontos.toFixed(2)}</CardTitle>
                                    <CardDescription>Média de Pontos por Atividade</CardDescription>
                                </CardHeader>
                            </Card>
                            <Card>
                                <CardHeader>
                                    <CardTitle>{totalAtividadesAbertas}</CardTitle>
                                    <CardDescription>Atividades Abertas</CardDescription>
                                </CardHeader>
                            </Card>
                        </div>
                    </div>
                </CardContent>
            </Card>

            <Card className="mt-5 mx-5">
                <CardHeader>
                    <CardTitle>Projetos do Usuário</CardTitle>
                    <Separator />
                </CardHeader>
                <CardContent>
                    <form onSubmit={buscarProjetosTabela} className="mb-5">
                        <div className="grid grid-cols-12 gap-4 mb-4">
                            <div className="col-span-4">
                                <label className="block mb-1 text-sm font-medium text-gray-700">Nome do Projeto</label>
                                <Input
                                    placeholder="Buscar por nome..."
                                    value={filtrosProjetos.nomeProjeto}
                                    onChange={e => setFiltrosProjetos({ ...filtrosProjetos, nomeProjeto: e.target.value })}
                                />
                            </div>
                            <div className="col-span-3">
                                <label className="block mb-1 text-sm font-medium text-gray-700">Data Inicial</label>
                                <Popover>
                                    <PopoverTrigger asChild>
                                        <Button variant="outline" className="w-full justify-start text-left font-normal">
                                            <CalendarIcon className="mr-2 h-4 w-4" />
                                            {filtrosProjetos.dataInicio ? format(parseISO(filtrosProjetos.dataInicio), "dd/MM/yyyy") : <span>Selecione</span>}
                                        </Button>
                                    </PopoverTrigger>
                                    <PopoverContent className="w-auto p-0">
                                        <Calendar mode="single" selected={filtrosProjetos.dataInicio ? parseISO(filtrosProjetos.dataInicio) : undefined} onSelect={date => handleFiltroProjetoDateChange("dataInicio", date)} />
                                    </PopoverContent>
                                </Popover>
                            </div>
                            <div className="col-span-3">
                                <label className="block mb-1 text-sm font-medium text-gray-700">Data Final</label>
                                <Popover>
                                    <PopoverTrigger asChild>
                                        <Button variant="outline" className="w-full justify-start text-left font-normal">
                                            <CalendarIcon className="mr-2 h-4 w-4" />
                                            {filtrosProjetos.dataFinal ? format(parseISO(filtrosProjetos.dataFinal), "dd/MM/yyyy") : <span>Selecione</span>}
                                        </Button>
                                    </PopoverTrigger>
                                    <PopoverContent className="w-auto p-0">
                                        <Calendar mode="single" selected={filtrosProjetos.dataFinal ? parseISO(filtrosProjetos.dataFinal) : undefined} onSelect={date => handleFiltroProjetoDateChange("dataFinal", date)} />
                                    </PopoverContent>
                                </Popover>
                            </div>
                            <div className="col-span-2 flex items-end">
                                <Button type="submit" className="w-full">
                                    <SearchIcon className="mr-2 h-4 w-4" />
                                    Buscar
                                </Button>
                            </div>
                        </div>
                    </form>
                    <Table>
                        <TableHeader>
                            <TableRow>
                                <TableHead>Nome do Projeto</TableHead>
                                <TableHead>Descrição</TableHead>
                                <TableHead>Situação</TableHead>
                                <TableHead className="w-[150px]">Progresso</TableHead>
                            </TableRow>
                        </TableHeader>
                        <TableBody>
                            {projetosPaginados.length > 0 ? (
                                projetosPaginados.map(projeto => (
                                    <TableRow key={projeto.id}>
                                        <TableCell>{projeto.nomeProjeto}</TableCell>
                                        <TableCell>{projeto.descricao}</TableCell>
                                        <TableCell>
                                            <Badge variant={situacaoProjetoVariants[projeto.situacao] || "default"}>
                                                {projeto.situacaoDescricao}
                                            </Badge>
                                        </TableCell>
                                        <TableCell>
                                            <div className="flex items-center gap-2">
                                                <Progress value={projeto.progresso} />
                                                <span className="text-sm text-muted-foreground">{projeto.progresso}%</span>
                                            </div>
                                        </TableCell>
                                    </TableRow>
                                ))
                            ) : (
                                <TableRow>
                                    <TableCell colSpan="4" className="text-center">Nenhum projeto encontrado.</TableCell>
                                </TableRow>
                            )}
                        </TableBody>
                    </Table>
                    <div className="mt-4">
                        <Pagination>
                            <PaginationContent>
                                <PaginationItem>
                                    <PaginationPrevious
                                        onClick={() => setProjetosPage(p => Math.max(1, p - 1))}
                                        disabled={projetosPage === 1}
                                    />
                                </PaginationItem>
                                {[...Array(projetosTotalPages)].map((_, idx) => (
                                    <PaginationItem key={idx}>
                                        <PaginationLink
                                            isActive={projetosPage === idx + 1}
                                            onClick={() => setProjetosPage(idx + 1)}
                                        >
                                            {idx + 1}
                                        </PaginationLink>
                                    </PaginationItem>
                                ))}
                                <PaginationItem>
                                    <PaginationNext
                                        onClick={() => setProjetosPage(p => Math.min(projetosTotalPages, p + 1))}
                                        disabled={projetosPage === projetosTotalPages}
                                    />
                                </PaginationItem>
                            </PaginationContent>
                        </Pagination>
                    </div>
                </CardContent>
            </Card>
        </>
    )
}

export default GerenciaUsuario;