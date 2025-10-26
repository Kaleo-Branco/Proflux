import { useState } from "react";
import { Card, CardContent, CardHeader, CardTitle } from "@/components/ui/card";
import { Button } from "@/components/ui/button";
import { SquarePlus } from "lucide-react";
import FormCadastroAtividade from "@/pages/movimentos/atividade/components/form-cadastro-atividade";
import CardAtividade from "./card-atividade";

function ProjetoColuna({ coluna = {}, atividades = [] }) {
    const [abrirDialogAtividade, setAbrirDialogAtividade] = useState(false);

    const handleOpenDialog = () => setAbrirDialogAtividade(true);
    const handleCloseDialog = () => setAbrirDialogAtividade(false);

    return (
        <div className="min-w-[250px] max-w-xs flex-shrink-0">
            <Card className="h-screen flex flex-col">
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
                <CardContent className="space-y-2 p-2">
                    {atividades.map(atividade => (
                        <CardAtividade key={atividade.id} atividade={atividade} />
                    ))}
                </CardContent>
            </Card>
            {abrirDialogAtividade && (
                <FormCadastroAtividade
                    open={abrirDialogAtividade}
                    atividadeId={null}
                    onClose={handleCloseDialog}
                    colunaId={coluna.id}
                    projetoId={coluna.projetoId}
                />
            )}
        </div>
    );
}

export default ProjetoColuna;