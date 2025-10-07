import React from 'react';
import { Card } from '@/components/ui/card';;
import { Bar, BarChart, LineChart, Line, CartesianGrid, XAxis, YAxis, Legend, Tooltip } from "recharts";;
import { ChartContainer, ChartTooltip, ChartTooltipContent, ChartLegend, ChartLegendContent } from "@/components/ui/chart";
import { Accordion, AccordionContent, AccordionItem, AccordionTrigger } from "@/components/ui/accordion";
import { useLoaderData } from 'react-router-dom';

function PaginaPrincipal() {
    const dashBoard = useLoaderData();
    const dadosPessoais = dashBoard.dadosPessoais || {};
    const graficoAtividade = dashBoard.graficoAtividade || {};
    const graficoProjetosIniciadosFinalizados = dashBoard.graficoProjetosIniciadosFinalizados || {};

    return (
        <>
            <Accordion type="single" collapsible className="w-full" defaultValue="graficoUsuario">
                {/*
                INICIO DASHBOARD DOA DADOS PESSOAIS DO USUÁRIO
                */}
                <AccordionItem value="graficoUsuario">
                    <AccordionTrigger className="py-4 px-4 font-sans text-3xl antialiased font-bold text-gray-600">Dados Pessoais</AccordionTrigger>
                    <AccordionContent className="flex flex-col gap-4 text-balance">
                        <div className="grid grid-cols-1 sm:grid-cols-2 md:grid-cols-3 gap-6 pb-4 px-4">
                            <Card className="flex flex-col justify-between p-4 min-w-[220px] min-h-[180px] h-full rounded-lg shadow-md cursor-pointer transition hover:shadow-lg hover:bg-muted">
                                <div className="flex flex-col justify-between h-full flex-1">
                                    <div>
                                        <span className="font-sans text-2xl antialiased font-bold text-gray-600">
                                            Projetos Ativos
                                        </span>
                                    </div>
                                    <div className="flex justify-center items-center flex-1">
                                        <span className="text-4xl font-bold text-muted-foreground">
                                            {dadosPessoais.qtdeProjetoParticipante}
                                        </span>
                                    </div>
                                    <div>
                                        <span className="text-sm text-muted-foreground">
                                            Quantidade de projetos que você faz parte
                                        </span>
                                    </div>
                                </div>
                            </Card>
                            <Card className="flex flex-col justify-between p-4 min-w-[220px] min-h-[180px] rounded-lg shadow-md cursor-pointer transition hover:shadow-lg hover:bg-muted">
                                <div className="flex flex-col justify-between h-full flex-1">
                                    <div>
                                        <span className="font-sans text-2xl antialiased font-bold text-gray-600">
                                            Atividades Vinculadas
                                        </span>
                                    </div>
                                    <div className="flex justify-center items-center flex-1">
                                        <span className="text-4xl font-bold text-muted-foreground">
                                            {dadosPessoais.qtdeAtividadesVinculadas}
                                        </span>
                                    </div>
                                    <div>
                                        <span className="text-sm text-muted-foreground">
                                            Quantidade de atividades em aberto vinculadas a você
                                        </span>
                                    </div>
                                </div>
                            </Card>
                            <Card className="flex flex-col justify-between p-4 min-w-[220px] min-h-[180px] rounded-lg shadow-md cursor-pointer transition hover:shadow-lg hover:bg-muted">
                                <div className="flex flex-col justify-between h-full flex-1">
                                    <div>
                                        <span className="font-sans text-2xl antialiased font-bold text-gray-600">
                                            Atividades em Atraso
                                        </span>
                                    </div>
                                    <div className="flex justify-center items-center flex-1">
                                        <span className="text-4xl font-bold text-muted-foreground">
                                            {dadosPessoais.qtdeAtividadesAtrasadas}
                                        </span>
                                    </div>
                                    <div>
                                        <span className="text-sm text-muted-foreground">
                                            Quantidade de atividades fora do prazo de entrega
                                        </span>
                                    </div>
                                </div>
                            </Card>
                        </div>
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
                            <Card className="flex flex-col justify-between p-4 min-w-[220px] min-h-[180px] rounded-lg shadow-md cursor-pointer transition hover:shadow-lg hover:bg-muted">
                                <div>
                                    <span className="font-sans text-2xl antialiased font-bold text-gray-600">
                                        Projetos
                                    </span>
                                </div>
                                <ChartContainer config={graficoProjetosIniciadosFinalizados.chartConfig} className="min-h-[200px] w-full">
                                    <BarChart accessibilityLayer data={graficoProjetosIniciadosFinalizados.chartData}>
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
                                        <Bar dataKey="projetosIniciado" fill="var(--color-projetosIniciado)" radius={4} />
                                        <Bar dataKey="projetosFinalizados" fill="var(--color-projetosFinalizados)" radius={4} />
                                    </BarChart>
                                </ChartContainer>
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