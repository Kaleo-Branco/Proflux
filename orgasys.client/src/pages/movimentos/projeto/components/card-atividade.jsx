import React, { useState } from 'react';
import { Card, CardContent } from '@/components/ui/card';
import { useSortable } from "@dnd-kit/sortable";
import { CSS } from "@dnd-kit/utilities";
import FormCadastroAtividade from '@/pages/movimentos/atividade/components/form-cadastro-atividade';
import { Badge } from '@/components/ui/badge';

function CardAtividade({ atividade, participantesProjeto = [], onActivitySaved = () => {}, canMoveActivities = true, canEditActivity = true }) {
    // NOTE: id must match the format used by SortableContext/items in ProjetoColuna:
    // use "atividade-{id}" so we can distinguir from column ids.
    const sortableId = `atividade-${atividade.id}`;

    const {
        attributes,
        listeners,
        setNodeRef,
        transform,
        transition,
        isDragging
    } = useSortable({ id: sortableId });

    const style = {
        transform: CSS.Transform.toString(transform),
        transition,
        zIndex: isDragging ? 999 : undefined
    };

    const initials = atividade.usuarioResponsavelNome && atividade.usuarioResponsavelNome !== '—'
        ? atividade.usuarioResponsavelNome.split(' ').map(n => n[0]).slice(0, 2).join('').toUpperCase()
        : '';

    const priority = (atividade.prioridade ?? atividade.prioridadeDescription ?? '').toString();

    const getPriorityColor = (p) => {
        if (!p) return 'bg-gray-300';
        switch (p.toLowerCase()) {
            case 'baixa':
                return 'bg-emerald-400';
            case 'media':
            case 'média':
                return 'bg-sky-400';
            case 'alta':
                return 'bg-amber-400';
            case 'urgente':
                return 'bg-rose-500';
            default:
                return 'bg-gray-300';
        }
    };

    const priorityColorClass = getPriorityColor(priority);

    // map activity situation to badge variant (same mapping used in PaginaPrincipal)
    const getSituacaoVariant = (situacao) => {
        if (!situacao) return 'default';
        switch ((situacao ?? '').toString()) {
            case 'AFazer':
                return 'secondary';
            case 'EmProgresso':
                return 'info';
            case 'Concluido':
                return 'default';
            case 'Bloqueado':
                return 'destructive';
            case 'Atraso':
                return 'warning';
            default:
                return 'default';
        }
    };

    const [openEdit, setOpenEdit] = useState(false);

    const handleCloseEdit = (saved) => {
        setOpenEdit(false);
        if (saved && typeof onActivitySaved === 'function') {
            onActivitySaved();
        }
    };

    return (
        <>
            <div ref={setNodeRef} style={style} {...(canMoveActivities ? attributes : {})} {...(canMoveActivities ? listeners : {})}>
                {/* layout: thin colored bar on the left + card */}
                {/* wrapper gets the rounded corners and clips the stripe so it follows the card curvature */}
                <div className="flex items-stretch rounded-lg overflow-hidden">
                    <div className={`w-1 ${priorityColorClass}`} />
                    <div className="flex-1">
                        {/* remove card's own left-side rounding so the stripe and card connect visually */}
                        <Card className="shadow-sm rounded-none">
                            <CardContent className="p-2">
                                <div className="flex justify-between items-start">
                                    {/* Title is now a focused clickable control (opens edit). 
                                        We stop pointer propagation so clicking the title doesn't start a drag. */}
                                    <button
                                        type="button"
                                        onPointerDown={(e) => { e.stopPropagation(); }} // prevents dnd-kit from starting a drag when pointer down on title
                                        onClick={(e) => { e.stopPropagation(); if (!isDragging) setOpenEdit(true); }}
                                        className="text-sm font-medium text-slate-900 break-words text-left p-0 m-0 bg-transparent border-0 cursor-pointer focus:outline-none"
                                        title={atividade.titulo ?? 'Sem título'}
                                    >
                                        <span
                                            title={atividade.titulo ?? 'Sem título'}
                                            className="font-medium inline-block max-w-[12rem] overflow-hidden text-ellipsis whitespace-nowrap align-middle"
                                        >
                                            {atividade.titulo || 'Sem título'}
                                        </span>
                                    </button>

                                    <div className="ml-2">
                                        <span className="inline-flex items-center justify-center bg-gray-100 text-gray-800 text-xs font-semibold px-2 py-0.5 rounded-full">
                                            {atividade.pontuacao ?? 0}
                                        </span>
                                    </div>
                                </div>

                                <div className="mt-1 flex flex-col gap-0.5 text-xs text-slate-600">
                                    <div className="flex items-center gap-2">
                                        <div className="w-6 h-6 rounded-full bg-slate-200 flex items-center justify-center text-[9px] font-semibold">
                                            {initials || '—'}
                                        </div>
                                        <div className="truncate text-sm">{atividade.usuarioResponsavelNome}</div>
                                    </div>

                                    {/* Badge showing activity situation, placed below usuarioResponsavelNome */}
                                    <div className="mt-1">
                                        <Badge variant={getSituacaoVariant(atividade.situacao)}>
                                            {atividade.situacaoDescription || atividade.situacao || '—'}
                                        </Badge>
                                    </div>
                                    <div className="mt-1 italic">
                                        Prioridade: {atividade.prioridade }
                                    </div>
                                </div>
                            </CardContent>
                        </Card>
                    </div>
                </div>
            </div>

            {/* Edit dialog */}
            <FormCadastroAtividade
                atividadeId={atividade.id}
                open={openEdit}
                onClose={handleCloseEdit}
                colunaId={atividade.colunaId}
                projetoId={atividade.projetoId}
                canEditActivity={canEditActivity}
            />
        </>
    );
}

export default CardAtividade;