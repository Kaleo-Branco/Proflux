import { useState } from "react";
import { Card, CardContent, CardHeader, CardTitle } from "@/components/ui/card";
import { Button } from "@/components/ui/button";
import { SquarePlus } from "lucide-react";
import FormCadastroAtividade from "@/pages/movimentos/atividade/components/form-cadastro-atividade";
import CardAtividade from "./card-atividade";

import { SortableContext, verticalListSortingStrategy } from "@dnd-kit/sortable";
import { useDroppable } from "@dnd-kit/core";

function ProjetoColuna({ coluna = {}, atividades = [], participantesProjeto = [], onActivitySaved, canMoveActivities = true, canEditActivity = true }) {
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

    // register droppable only when moves are allowed
    let setDroppableNodeRef = null;
    if (canMoveActivities) {
        const { setNodeRef } = useDroppable({
            id: columnDroppableId
        });
        setDroppableNodeRef = setNodeRef;
    }

    // sortable item ids must match what CardAtividade uses: "atividade-{id}"
    const items = (atividades ?? []).map(a => `atividade-${a.id}`);

    return (
        // add `group` so we can toggle overflow on hover with `group-hover:...`
        <div ref={setDroppableNodeRef ?? undefined} className="min-w-[300px] max-w-xs flex-shrink-0 group">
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
                                    onActivitySaved={onActivitySaved} // propagate project reload callback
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
                    // pass edit permission so form can disable inputs when not allowed
                    canEditActivity={canEditActivity}
                />
            )}
        </div>
    );
}

export default ProjetoColuna;