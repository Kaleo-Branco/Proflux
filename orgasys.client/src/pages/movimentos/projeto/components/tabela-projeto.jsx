import { Button } from '@/components/ui/button'
import { Card, CardContent } from '@/components/ui/card'
import { Form, FormControl, FormField, FormItem, FormLabel } from '@/components/ui/form'
import { Input } from '@/components/ui/input'
import { Select, SelectContent, SelectItem, SelectTrigger, SelectValue } from '@/components/ui/select'
import { useToast } from '@/context/ToastContext'
import helperService from '@/utils/helperService'
import { SearchIcon } from 'lucide-react'
import React, { useEffect, useState, useCallback } from 'react'
import { useForm } from 'react-hook-form'
import projetoService from '@/service/movimentos/projetoService'
import { Pagination, PaginationContent, PaginationItem, PaginationLink, PaginationNext, PaginationPrevious } from '@/components/ui/pagination'
import { useNavigate } from 'react-router-dom'
import ProjetoListaCard from '@/pages/movimentos/projeto/components/projeto-lista-card'

function TabelaProjeto({ refresh }) {
    const { showToast } = useToast()
    const [isLoading, setIsLoading] = useState(false)
    const [situacaoProjeto, setSituacaoProjeto] = useState([])
    const [projetosLista, setProjetosLista] = useState([])
    const [pageIndex, setPageIndex] = useState(0)
    const [pageSize] = useState(8) // 8 cards por página
    const navigate = useNavigate()

    const formBuscaProjetos = useForm({
        defaultValues: {
            nomeProjeto: "",
            situacaoProjeto: "EmAndamento",
            dataInicio: "",
            dataFinal: "",
        }
    })

    const buscaProjetos = async (filtro) => {
        setIsLoading(true)
        projetoService.getAll(filtro)
            .then((response) => {
                setProjetosLista(response.data || [])
                setPageIndex(0) // volta para primeira página ao buscar
            })
            .catch(() => {
                showToast('error', 'Erro ao buscar projetos.')
            })
            .finally(() => {
                setIsLoading(false)
            })
    }

    // Recarrega a lista com os filtros atuais (usado após editar)
    const reloadProjetos = useCallback(() => {
        const valores = formBuscaProjetos.getValues()
        buscaProjetos(valores)
    }, [formBuscaProjetos])

    useEffect(() => {
        helperService.getSituacaoProjeto()
            .then((response) => setSituacaoProjeto(response.data || []))
            .catch(() => { })
    }, [])

    useEffect(() => {
        const valores = formBuscaProjetos.getValues()
        buscaProjetos(valores)
    }, [refresh])

    // Handler called by ProjetoListaCard after successful deletion
    const handleProjectDeleted = (deletedProject) => {
        setProjetosLista(prev => {
            const next = (prev || []).filter(p => String(p.id) !== String(deletedProject.id));
            // adjust page index if current page becomes out of range
            const nextPageCount = Math.max(1, Math.ceil(next.length / pageSize));
            setPageIndex(pi => Math.min(pi, Math.max(0, nextPageCount - 1)));
            return next;
        });
        showToast('success', 'Projeto excluído com sucesso.');
    };

    const pageCount = Math.ceil(projetosLista.length / pageSize)
    const projetosPagina = projetosLista.slice(pageIndex * pageSize, (pageIndex + 1) * pageSize)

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
                                    <Button className="cursor-pointer" type="submit" disabled={isLoading}>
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
                    <div className="grid grid-cols-1 sm:grid-cols-2 md:grid-cols-4 gap-6 py-4">
                        {isLoading ? (
                            <div className="col-span-4 text-center py-12">Carregando...</div>
                        ) : projetosPagina.length ? (
                            projetosPagina.map((projeto) => (
                                <ProjetoListaCard
                                    key={projeto.id}
                                    projeto={projeto}
                                    onDelete={handleProjectDeleted}
                                    onEdited={reloadProjetos}
                                />
                            ))
                        ) : (
                            <div className="col-span-4 text-center py-12">Nenhum resultado.</div>
                        )}
                    </div>
                    <div className="flex items-center justify-end space-x-2 py-4">
                        <Pagination>
                            <PaginationContent>
                                <PaginationItem>
                                    <PaginationPrevious
                                        href="#"
                                        onClick={e => {
                                            e.preventDefault()
                                            if (pageIndex > 0) setPageIndex(pageIndex - 1)
                                        }}
                                        aria-disabled={pageIndex === 0}
                                        className={pageIndex === 0 ? 'pointer-events-none opacity-50' : ''}
                                    />
                                </PaginationItem>
                                {Array.from({ length: pageCount }).map((_, idx) => (
                                    <PaginationItem key={idx}>
                                        <PaginationLink
                                            href="#"
                                            isActive={pageIndex === idx}
                                            onClick={e => {
                                                e.preventDefault()
                                                setPageIndex(idx)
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
                                            e.preventDefault()
                                            if (pageIndex < pageCount - 1) setPageIndex(pageIndex + 1)
                                        }}
                                        aria-disabled={pageIndex === pageCount - 1 || pageCount === 0}
                                        className={pageIndex === pageCount - 1 || pageCount === 0 ? 'pointer-events-none opacity-50' : ''}
                                    />
                                </PaginationItem>
                            </PaginationContent>
                        </Pagination>
                    </div>
                </CardContent>
            </Card>
        </div>
    )
}

export default TabelaProjeto