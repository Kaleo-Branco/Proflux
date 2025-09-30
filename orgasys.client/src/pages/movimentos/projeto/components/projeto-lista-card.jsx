import { Card, CardContent } from '@/components/ui/card'
import { Badge } from '@/components/ui/badge'
import { Progress } from '@/components/ui/progress'
import { useNavigate } from 'react-router-dom'
import React from 'react'
import { Eye, Trash2, Settings2 } from 'lucide-react'
import {
    DropdownMenu,
    DropdownMenuTrigger,
    DropdownMenuContent,
    DropdownMenuItem,
    DropdownMenuSeparator
} from '@/components/ui/dropdown-menu'

function ProjetoListaCard({ projeto, onDelete }) {
    const navigate = useNavigate()

    let variant = 'default'
    if (projeto.situacao === 'Concluido') variant = 'secondary'
    else if (projeto.situacao === 'Pausado') variant = 'outline'
    else if (projeto.situacao === 'Cancelado') variant = 'destructive'

    return (
        <Card
            className="flex flex-col items-center justify-between p-4 w-full h-56 rounded-lg shadow-md cursor-pointer transition hover:shadow-lg hover:bg-muted"
            onClick={() => navigate(`/projeto/${projeto.id}`)}
            tabIndex={0}
            role="button"
        >
            <CardContent className="flex flex-col items-center w-full h-full justify-between p-0">
                <div className="w-full flex flex-row items-start justify-between leading-tight text-left">
                    <div className="flex flex-col flex-1 min-w-0">
                        <span className="font-semibold text-base truncate">{projeto.nomeProjeto}</span>
                        <span className="text-xs text-muted-foreground mt-0.5 leading-tight">{projeto.descricao}</span>
                    </div>
                    <DropdownMenu>
                        <DropdownMenuTrigger asChild>
                            <button
                                type="button"
                                className="ml-2 p-1 rounded hover:bg-accent focus:outline-none cursor-pointer"
                                onClick={e => e.stopPropagation()}
                            >
                                <Settings2 className="w-5 h-5" />
                            </button>
                        </DropdownMenuTrigger>
                        <DropdownMenuContent align="end" onClick={e => e.stopPropagation()}>
                            <DropdownMenuItem onClick={() => navigate(`/projeto/${projeto.id}`)}>
                                <Eye className="mr-2 h-4 w-4" /> Acessar
                            </DropdownMenuItem>
                            <DropdownMenuSeparator />
                            <DropdownMenuItem
                                variant="destructive"
                                onClick={() => onDelete && onDelete(projeto)}
                            >
                                <Trash2 className="mr-2 h-4 w-4" /> Excluir
                            </DropdownMenuItem>
                        </DropdownMenuContent>
                    </DropdownMenu>
                </div>
                <div className="w-full flex flex-col mt-2">
                    <div className="w-full flex flex-row items-center justify-between">
                        <span className="text-left text-xs text-muted-foreground mt-1">{projeto.progresso}% concluído</span>
                        <Badge variant={variant} className="my-2">{projeto.situacaoDescricao || projeto.situacao}</Badge>
                    </div>
                    <Progress value={projeto.progresso} />
                </div>
            </CardContent>
        </Card>
    )
}

export default ProjetoListaCard