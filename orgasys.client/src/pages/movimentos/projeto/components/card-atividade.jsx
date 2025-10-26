import React from 'react';
import { Card, CardContent } from '@/components/ui/card';

function CardAtividade({ atividade, participantesProjeto = [] }) {
    const responsavel = participantesProjeto.find(p => Number(p.id) === Number(atividade.usuarioResponsavelId));
    const nomeResponsavel = responsavel ? responsavel.text : '—';

    const initials = nomeResponsavel && nomeResponsavel !== '—'
        ? nomeResponsavel.split(' ').map(n => n[0]).slice(0, 2).join('').toUpperCase()
        : '';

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

                <div className="mt-2 flex items-center gap-3 text-xs text-slate-600">
                    <div className="w-7 h-7 rounded-full bg-slate-200 flex items-center justify-center text-[10px] font-semibold">
                        {initials || '—'}
                    </div>
                    <div className="truncate">{nomeResponsavel}</div>
                </div>
            </CardContent>
        </Card>
    );
}

export default CardAtividade;