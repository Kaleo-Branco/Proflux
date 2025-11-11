import { Button } from "@/components/ui/button";
import { Card, CardContent, CardHeader, CardTitle } from "@/components/ui/card";
import FormCadastroAtividade from "@/pages/movimentos/atividade/components/form-cadastro-atividade";
import { useDroppable } from "@dnd-kit/core";
import { SortableContext, verticalListSortingStrategy } from "@dnd-kit/sortable";
import { SquarePlus } from "lucide-react";
import { useState } from "react";
import PropTypes from 'prop-types';
import CardAtividade from "./card-atividade";

function ProjetoColuna({ coluna = {}, atividades = [], participantesProjeto = [], situacaoAtividade = [], prioridades = [], onActivitySaved, canMoveActivities = true, canEditActivity = true }) {
    const [abrirDialogAtividade, setAbrirDialogAtividade] = useState(false);

    const handleOpenDialog = () => setAbrirDialogAtividade(true);
    const handleCloseDialog = (saved) => {
        setAbrirDialogAtividade(false);
        if (saved && typeof onActivitySaved === 'function') {
            onActivitySaved();
        }
    };

    // droppable id for the column container (used by DnD collision to return a column when dropping on empty space)
    const columnDroppableId = `col-${coluna.id}`;

    // Always call hook; use disabled flag when moves are not allowed
    const { setNodeRef } = useDroppable({ id: columnDroppableId, disabled: !canMoveActivities });

    // sortable item ids must match what CardAtividade uses: "atividade-{id}"
    const items = (atividades ?? []).map(a => `atividade-${a.id}`);

    return (
        // add `group` so we can toggle overflow on hover with `group-hover:...`
        <div ref={setNodeRef} className="min-w-[300px] max-w-xs flex-shrink-0 group">
            <Card className="flex flex-col">
                <CardHeader>
                    <CardTitle className="flex justify-between items-center text-lg font-semibold">
                        {coluna.nome}
                        {coluna.nome === 'BackLog' && (
                            <Button
                                variant="ghost"
                                size="icon"
                                className="p-0 cursor-pointer"
                                onClick={handleOpenDialog}
                            >
                                <SquarePlus size={16} />
                            </Button>
                        )}
                    </CardTitle>
                </CardHeader>

                {/* 
                    Scroll appears only on hover:
                    - default: overflow-y-hidden to hide scrollbar
                    - on parent hover: group-hover:overflow-y-auto to enable scrolling
                    Adjust max-h as needed.
                */}
                <CardContent className="space-y-2 p-2 min-h-[450px] max-h-[70vh] overflow-y-hidden group-hover:overflow-y-auto">
                    <SortableContext items={items} strategy={verticalListSortingStrategy}>
                        {(atividades ?? []).length > 0 ? (
                            (atividades ?? []).map(atividade => (
                                <CardAtividade
                                    key={atividade.id}
                                    atividade={atividade}
                                    participantesProjeto={participantesProjeto}
                                    situacaoAtividade={situacaoAtividade}
                                    prioridades={prioridades}
                                    onActivitySaved={onActivitySaved}
                                    canMoveActivities={canMoveActivities}
                                    canEditActivity={canEditActivity}
                                />
                            ))
                        ) : (
                            <div className="h-full flex items-center justify-center text-sm text-slate-500 border-2 border-dashed rounded-md p-4">
                                Sem atividades
                            </div>
                        )}
                    </SortableContext>
                </CardContent>
            </Card>
            {abrirDialogAtividade && (
                <FormCadastroAtividade
                    open={abrirDialogAtividade}
                    atividadeId={null}
                    onClose={handleCloseDialog}
                    colunaId={coluna.id}
                    projetoId={coluna.projetoId}
                    participantesProjeto={participantesProjeto}
                    situacaoAtividade={situacaoAtividade}
                    prioridades={prioridades}
                    canEditActivity={canEditActivity}
                />
            )}
        </div>
    );
}

ProjetoColuna.propTypes = {
    coluna: PropTypes.object,
    atividades: PropTypes.array,
    participantesProjeto: PropTypes.array,
    situacaoAtividade: PropTypes.array,
    prioridades: PropTypes.array,
    onActivitySaved: PropTypes.func,
    canMoveActivities: PropTypes.bool,
    canEditActivity: PropTypes.bool,
};

export default ProjetoColuna;