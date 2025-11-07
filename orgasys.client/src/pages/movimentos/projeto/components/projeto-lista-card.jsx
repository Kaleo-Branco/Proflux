import { Card, CardContent } from '@/components/ui/card'
import { Badge } from '@/components/ui/badge'
import { Progress } from '@/components/ui/progress'
import { useNavigate } from 'react-router-dom'
import React, { useState } from 'react'
import { Eye, Trash2, Settings2, Pencil } from 'lucide-react'
import {
    DropdownMenu,
    DropdownMenuTrigger,
    DropdownMenuContent,
    DropdownMenuItem,
    DropdownMenuSeparator
} from '@/components/ui/dropdown-menu'
import { Dialog, DialogContent, DialogHeader, DialogTitle, DialogDescription, DialogFooter, DialogClose } from '@/components/ui/dialog'
import { Button } from '@/components/ui/button'
import authorizeService from "@/utils/authorizeService";
import projetoService from '@/service/movimentos/projetoService';
import FormCadastroProjeto from './form-cadastro-projeto'

function ProjetoListaCard({ projeto, onDelete, onEdited }) {
    const navigate = useNavigate()
    const [confirmOpen, setConfirmOpen] = useState(false)
    const [isDeleting, setIsDeleting] = useState(false)
    const [editOpen, setEditOpen] = useState(false)

    const canDelete = authorizeService.hasPermission("MOV.PROJETO_D");
    const canUpdate = authorizeService.hasPermission("MOV.PROJETO_U");

    let variant = 'default'
    if (projeto.situacao === 'Concluido') variant = 'secondary'
    else if (projeto.situacao === 'Pausado') variant = 'outline'
    else if (projeto.situacao === 'Cancelado') variant = 'destructive'

    const handleConfirmDelete = async () => {
        setIsDeleting(true)
        try {
            const resp = await projetoService.delete(projeto.id);
            if (typeof onDelete === 'function') onDelete(projeto);
            setConfirmOpen(false);
        } catch (err) {
            const message = err?.response?.data?.message ?? err?.response?.data ?? err?.message ?? 'Erro ao excluir projeto.';
            alert(message);
        } finally {
            setIsDeleting(false);
        }
    };

    return (
        <>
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

                                {canUpdate && (
                                    <DropdownMenuItem
                                        onClick={(e) => { e.stopPropagation(); setEditOpen(true); }}
                                    >
                                        <Pencil className="mr-2 h-4 w-4" /> Editar
                                    </DropdownMenuItem>
                                )}

                                {canDelete && (
                                    <>
                                        <DropdownMenuSeparator />
                                        <DropdownMenuItem
                                            variant="destructive"
                                            onClick={(e) => { e.stopPropagation(); setConfirmOpen(true); }}
                                        >
                                            <Trash2 className="mr-2 h-4 w-4" /> Excluir
                                        </DropdownMenuItem>
                                    </>
                                )}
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

            {/* Confirm delete dialog */}
            <Dialog open={confirmOpen} onOpenChange={setConfirmOpen}>
                <DialogContent>
                    <DialogHeader>
                        <DialogTitle>Confirmar exclusão</DialogTitle>
                        <DialogDescription>
                            Tem certeza que deseja excluir este projeto? Esta alteração não poderá ser desfeita.
                        </DialogDescription>
                    </DialogHeader>
                    <DialogFooter>
                        <DialogClose asChild>
                            <Button variant="outline" disabled={isDeleting}>Cancelar</Button>
                        </DialogClose>
                        <Button variant="destructive" onClick={handleConfirmDelete} disabled={isDeleting}>
                            {isDeleting ? 'Excluindo...' : 'Confirmar exclusão'}
                        </Button>
                    </DialogFooter>
                </DialogContent>
            </Dialog>

            {/* Edit dialog (reutiliza o mesmo form) */}
            {editOpen && (
                <FormCadastroProjeto
                    projetoId={projeto.id}
                    onClose={(updated) => {
                        setEditOpen(false);
                        if (updated && typeof onEdited === 'function') onEdited();
                    }}
                />
            )}
        </>
    )
}

export default ProjetoListaCard