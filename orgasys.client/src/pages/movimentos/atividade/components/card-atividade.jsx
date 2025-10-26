import { useEffect, useState } from "react";
import { Card, CardContent, CardHeader, CardTitle } from "@/components/ui/card";

function CardAtividade({ atividade }) {
    return (
        <Card className="shadow-sm">
            <CardContent className="p-3">
                <div className="flex justify-between items-start">
                    <div className="text-sm font-medium text-slate-900 break-words">
                        {atividade.titulo || 'Sem título'}
                    </div>
                    <div className="ml-2">
                        <span className="inline-flex items-center justify-center bg-gray-100 text-gray-800 text-xs font-semibold px-2 py-1 rounded-full">
                            {atividade.pontuacao ?? 0}
                        </span>
                    </div>
                </div>
            </CardContent>
        </Card>
    );
};

export default CardAtividade;