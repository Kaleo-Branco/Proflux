// Only replaced buildColumnsWithActivities and reloadProject usage (defensive normalization)
import { useEffect, useState } from "react";
import { useLoaderData } from "react-router-dom";
import { useToast } from '@/context/ToastContext';
import { PageHeader } from '@/components/ui/page-header';
import { useForm } from "react-hook-form";
import { Form, FormControl, FormField, FormItem, FormLabel } from '@/components/ui/form';
import { Input } from '@/components/ui/input';
import { Button } from '@/components/ui/button';
import { MultiSelect } from '@/components/ui/multi-select';
import { Card, CardContent } from '@/components/ui/card';
import projetoService from '@/service/movimentos/projetoService';
import helperService from '@/utils/helperService';
import participanteProjetoService from '@/service/movimentos/participanteProjetoService';
import atividadeService from '@/service/movimentos/atividadeService';
import { SearchIcon, ArrowUpDown, Eye, ListFilter } from 'lucide-react';
import ProjetoColuna from "./components/projeto-coluna";
import usuarioService from "@/service/cadastro/usuarioService";
import AdicionarParticipanteProjetoSheet from "./components/adicionar-particitante-projeto-sheet";
import ProjetoAddColuna from "./components/projeto-add-coluna";
import { DragOverlay } from "@dnd-kit/core";

import {
  DndContext,
  closestCenter,
  PointerSensor,
  useSensor,
  useSensors
} from "@dnd-kit/core";
import { arrayMove } from "@dnd-kit/sortable";
import CardAtividadePreview from "./components/card-atividade-preview";

function Projeto() {
    const projetoResolve = useLoaderData()?.data ?? {};
    const { showToast } = useToast();
    const [isLoading, setIsLoading] = useState(false);
    const [filtroAvancado, setFiltroAvancado] = useState(false);

    const [tags, setTags] = useState([]);
    const [participantesProjeto, setParticipantesProjeto] = useState([]);
    const [participantesProjetoDataPicker, setParticipantesProjetoDataPicker] = useState([]);
    const [activeId, setActiveId] = useState(null);

    // Helper: build columns attaching atividades to each coluna.
    // Defensive: accept either camelCase or PascalCase and normalize missing fields.
    const buildColumnsWithActivities = (proj) => {
        if (!proj) return [];

        // normalize property names (support different casing)
        const rawColunas = proj?.colunas ?? proj?.Colunas ?? [];
        const rawAtividades = proj?.atividades ?? proj?.Atividades ?? [];

        // helper to normalize a coluna object
        const normalizeColuna = (c) => ({
            id: c?.id ?? c?.Id ?? c?.colunaId ?? c?.ColunaId ?? null,
            nome: c?.nome ?? c?.Nome ?? 'Sem nome',
            ordem: Number(c?.ordem ?? c?.Ordem ?? 0),
            projetoId: c?.projetoId ?? c?.ProjetoId ?? (c?.projeto?.id ?? c?.Projeto?.Id) ?? proj?.id ?? proj?.Id ?? null,
            original: c
        });

        // helper to normalize atividade
        const normalizeAtividade = (a) => ({
            ...a,
            id: a?.id ?? a?.Id ?? null,
            ordem: (a?.ordem ?? a?.Ordem) != null ? Number(a?.ordem ?? a?.Ordem) : 0,
            colunaId: a?.colunaId ?? a?.ColunaId ?? null,
            projetoId: a?.projetoId ?? a?.ProjetoId ?? (a?.projetoId ?? proj?.id ?? proj?.Id) ?? proj?.id ?? null
        });

        // build columns map preserving order field
        const cols = (rawColunas ?? []).map(normalizeColuna);

        // ensure deterministic ordering
        cols.sort((a, b) => (a.ordem ?? 0) - (b.ordem ?? 0));

        // attach atividades into matching coluna (by coluna id first, then by coluna.ordem)
        (rawAtividades ?? []).map(normalizeAtividade).forEach(a => {
            if (a == null || a.id == null) return;

            // try match by coluna id
            let target = cols.find(c => Number(c.id) === Number(a.colunaId));
            if (!target) {
                // try match by coluna ordem (some payloads use colunaId as ordem)
                target = cols.find(c => Number(c.ordem) === Number(a.colunaId));
            }
            if (target) {
                target.atividades = target.atividades ?? [];
                target.atividades.push(a);
                return;
            }

            // fallback: put in first column
            if (cols.length > 0) {
                cols[0].atividades = cols[0].atividades ?? [];
                cols[0].atividades.push(a);
            } else {
                // create a temporary column if none exist
                cols.push({
                    id: 'sem-coluna',
                    nome: 'Sem Coluna',
                    ordem: 0,
                    projetoId: proj?.id ?? proj?.Id ?? null,
                    atividades: [a]
                });
            }
        });

        // ensure atividades arrays exist and are sorted by ordem then id
        cols.forEach(c => {
            c.atividades = (c.atividades ?? []).sort((x, y) => {
                const ox = Number(x.ordem ?? 0);
                const oy = Number(y.ordem ?? 0);
                if (ox !== oy) return ox - oy;
                return Number(x.id ?? 0) - Number(y.id ?? 0);
            });
        });

        // map back to the shape expected by UI (keep original properties plus normalized fields)
        return cols.map(c => ({
            id: c.id,
            nome: c.nome,
            ordem: c.ordem,
            projetoId: c.projetoId,
            atividades: (c.atividades ?? []).map(a => ({
                ...a,
                id: a.id,
                ordem: a.ordem,
                colunaId: a.colunaId,
                projetoId: a.projetoId
            }))
        }));
    };

    // Local board state for DnD (columns already contain atividades)
    const [colunas, setColunas] = useState(buildColumnsWithActivities(projetoResolve));

    const formProjeto = useForm({
        defaultValues: projetoResolve
    });

    useEffect(() => {
        // When loader/default values change, rebuild columns with atividades
        setColunas(buildColumnsWithActivities(formProjeto.formState.defaultValues ?? projetoResolve));
    }, [formProjeto.formState.defaultValues, projetoResolve]);

    const formBuscaAtividades = useForm({
        defaultValues: {
            NomeAtividade: "",
            usuariosProjeto: [],
            tagId: []
        }
    });

    const buscaAtividades = async (filtro) => {

    };

    const reloadProject = async () => {
        setIsLoading(true);
        try {
            const id = formProjeto.getValues().id ?? formProjeto.formState.defaultValues?.id ?? projetoResolve?.id;
            if (!id) return;

            // fetch fresh project data
            const projetoAtualizado = await projetoService.getById(id);

            if (projetoAtualizado.data) {
                // normalize and reset form values safely
                formProjeto.reset(projetoAtualizado.data);
                // rebuild columns using normalized payload (handles casing / missing arrays)
                setColunas(buildColumnsWithActivities(projetoAtualizado.data));
            }

            try {
                const participantes = await participanteProjetoService.getListByProjeto(id);
                setParticipantesProjeto(participantes);
            } catch {
                showToast('error', 'Erro ao recarregar participantes do projeto.');
            }
        } catch (err) {
            showToast('error', 'Erro ao recarregar o projeto.');
        } finally {
            setIsLoading(false);
        }
    };

    const sensors = useSensors(
      useSensor(PointerSensor)
    );

    const handleDragStart = ({ active }) => {
        setActiveId(String(active.id));
    };

    const handleDragCancel = () => {
        setActiveId(null);
    };

    const handleDragEnd = async (event) => {
        const { active, over } = event;
        if (!over) return;

        const activeRaw = String(active.id);
        const overRaw = String(over.id);

        // parse atividade id as number
        const atividadeIdParsed = parseActivityIdFromSortableId(activeRaw);
        const atividadeId = atividadeIdParsed == null ? null : Number(atividadeIdParsed);
        if (!atividadeId && atividadeId !== 0) return;

        // find source column index by searching activity id
        const sourceColIndex = colunas.findIndex(c => (c.atividades ?? []).some(a => Number(a.id) === Number(atividadeId)));
        if (sourceColIndex === -1) return;

        // Determine target column id:
        let targetColId = null;
        // if over a column droppable
        if (overRaw.startsWith('col-')) {
            targetColId = parseColumnIdFromSortableId(overRaw);
        } else if (overRaw.startsWith('atividade-')) {
            const overActivityId = parseActivityIdFromSortableId(overRaw);
            // find the column that contains the activity we're hovering over
            const found = colunas.find(c => (c.atividades ?? []).some(a => String(a.id) === String(overActivityId)));
            if (found) targetColId = found.id;
        } else {
            // fallback: try to parse as plain number
            targetColId = overRaw;
        }

        if (targetColId === null) return;

        const targetColIndex = colunas.findIndex(c => String(c.id) === String(targetColId));
        if (targetColIndex === -1) return;

        const sourceCol = colunas[sourceColIndex];
        const targetCol = colunas[targetColIndex];

        // Build working copies
        const sourceActivities = [...(sourceCol.atividades ?? [])];
        const targetActivities = sourceColIndex === targetColIndex ? sourceActivities : [...(targetCol.atividades ?? [])];

        const sourceIndex = sourceActivities.findIndex(a => Number(a.id) === Number(atividadeId));

        // Determine targetIndex:
        let targetIndex;
        if (overRaw.startsWith('col-')) {
            // dropping on column container: append at end
            targetIndex = targetActivities.length;
        } else {
            // dropping over an activity: compute its index in target list
            const overActivityId = parseActivityIdFromSortableId(overRaw);
            targetIndex = targetActivities.findIndex(a => String(a.id) === String(overActivityId));
            if (targetIndex === -1) targetIndex = targetActivities.length;
        }

        if (sourceIndex === -1) return;
        // guard
        if (targetIndex < 0) targetIndex = 0;

        const previous = JSON.parse(JSON.stringify(colunas));

        // Optimistic update and reindex within arrays
        const newColunas = JSON.parse(JSON.stringify(colunas));

        if (sourceColIndex === targetColIndex) {
            // reorder inside same column
            newColunas[sourceColIndex].atividades = arrayMove(newColunas[sourceColIndex].atividades, sourceIndex, targetIndex);
            // reindex sequentially
            newColunas[sourceColIndex].atividades.forEach((a, i) => { a.ordem = i; });
        } else {
            // remove from source and reindex source
            const [moved] = newColunas[sourceColIndex].atividades.splice(sourceIndex, 1);
            newColunas[sourceColIndex].atividades.forEach((a, i) => { a.ordem = i; });

            // set moved colunaId to destination column id and insert at targetIndex
            moved.colunaId = targetCol.id;
            newColunas[targetColIndex].atividades.splice(targetIndex, 0, moved);
            // reindex target
            newColunas[targetColIndex].atividades.forEach((a, i) => { a.ordem = i; });
        }

        setColunas(newColunas);

        // Persist change to API (send projetoId so backend can validate column belongs to project)
        try {
            const projetoId = Number(formProjeto.formState.defaultValues?.id ?? projetoResolve?.id);
            await atividadeService.move({
                atividadeId: Number(atividadeId),
                fromColumnId: Number(sourceCol.id),
                toColumnId: Number(targetCol.id),
                newIndex: Number(targetIndex),
                projetoId: projetoId
            });
        } catch (err) {
            showToast('error', 'Erro ao mover atividade. Alterações revertidas.');
            setColunas(previous);
        } finally {
            setActiveId(null);
        }
    };

    // Helper para recuperar atividade pelo sortable id ("atividade-{id}")
    const parseActivityIdFromSortableId = (sortableId) => {
        if (!sortableId) return null;
        const s = String(sortableId);
        if (s.startsWith('atividade-')) return s.replace('atividade-', '');
        return s;
    };

    // Helper para recuperar coluna pelo droppable id ("col-{id}")
    const parseColumnIdFromSortableId = (sortableId) => {
        if (!sortableId) return null;
        const s = String(sortableId);
        if (s.startsWith('col-')) return s.replace('col-', '');
        // if it's a plain number string, return it
        if (!isNaN(Number(s))) return s;
        return null;
    };

    // compute activeItem para o DragOverlay
    const activeItem = (() => {
        if (!activeId) return null;
        const atividadeId = parseActivityIdFromSortableId(activeId);
        if (!atividadeId) return null;
        for (const c of colunas) {
            const found = (c.atividades ?? []).find(a => String(a.id) === String(atividadeId));
            if (found) return found;
        }
        return null;
    })();

    return (
        <div className="h-screen flex flex-col">
            <PageHeader
                title={`${formProjeto.formState.defaultValues?.titulo ?? projetoResolve?.titulo ?? ''}`}
                breadcrumbs={[
                    { label: "Início", to: "/home" },
                    { label: "Movimentos" },
                    { label: "Projetos", active: true }
                ]}
            />
            <div className="flex grid grid-cols-12 gap-4 p-4">
                <Card className="col-span-12" disabled={isLoading}>
                    <Form {...formBuscaAtividades}>
                        <form onSubmit={formBuscaAtividades.handleSubmit(buscaAtividades)}>
                            <CardContent>
                                <div className="grid grid-cols-12 gap-4">
                                    <FormField
                                        control={formBuscaAtividades.control}
                                        name="atividade"
                                        render={({ field }) => (
                                            <FormItem className="col-span-8">
                                                <FormControl>
                                                    <Input type="text" placeholder="Nome da aitivdade" {...field} />
                                                </FormControl>
                                            </FormItem>
                                        )}
                                    />
                                    <div className="grid grid-flow-col col-span-2 justify-items-center gap-2">
                                        <Button variant="secondary" onClick={() => {
                                            if (filtroAvancado)
                                                setFiltroAvancado(false)
                                            else
                                                setFiltroAvancado(true)
                                        }}>
                                            <ListFilter />
                                        </Button>
                                        <AdicionarParticipanteProjetoSheet
                                            projetoId={formProjeto.formState.defaultValues?.id ?? projetoResolve?.id}
                                            gerentesProjeto={formProjeto.formState.defaultValues?.gerenteProjeto}
                                            empresaId={formProjeto.formState.defaultValues?.empresaId}
                                            onSave={reloadProject}
                                        />
                                        {/* Novo botão: abrir dialog para adicionar/editar colunas */}
                                        <ProjetoAddColuna
                                            projetoId={formProjeto.formState.defaultValues?.id ?? projetoResolve?.id}
                                            colunas={colunas}
                                            onSave={reloadProject}
                                        />
                                    </div>
                                    <div className="flex flex-row-reverse col-span-2 place-items-end">
                                        <Button className="cursor-pointer" type="submit" disabled={isLoading}>
                                            <SearchIcon className="mr-2 h-4 w-4" />
                                            {isLoading ? 'Buscando...' : 'Buscar'}
                                        </Button>
                                    </div>
                                    {filtroAvancado && (
                                        <>
                                            <div className="col-span-3">
                                                <FormField
                                                    control={formBuscaAtividades.control}
                                                    name="usuariosProjeto"
                                                    render={({ field }) => (
                                                        <FormItem>
                                                            <FormControl>
                                                                <MultiSelect
                                                                    placeholder="Usuarios"
                                                                    options={participantesProjeto}
                                                                    onValueChange={field.onChange}
                                                                    value={field.value}
                                                                />
                                                            </FormControl>
                                                        </FormItem>
                                                    )}
                                                />
                                            </div>
                                            <div className="col-span-3">
                                                <FormField
                                                    control={formBuscaAtividades.control}
                                                    name="tags"
                                                    render={({ field }) => (
                                                        <FormItem>
                                                            <FormControl>
                                                                <MultiSelect
                                                                    placeholder="Tags"
                                                                    options={tags}
                                                                    onValueChange={field.onChange}
                                                                    value={field.value}
                                                                />
                                                            </FormControl>
                                                        </FormItem>
                                                    )}
                                                />
                                            </div>
                                        </>
                                    )}
                                </div>
                            </CardContent>
                        </form>
                    </Form>
                </Card>
                <div className="col-span-12">
                    <DndContext
                      sensors={sensors}
                      collisionDetection={closestCenter}
                      onDragStart={handleDragStart}
                      onDragEnd={handleDragEnd}
                      onDragCancel={handleDragCancel}
                    >
                        <div className="flex flex-row gap-2 overflow-x-auto">
                            {colunas.map((coluna) => (
                                <ProjetoColuna
                                    key={coluna.id}
                                    coluna={coluna}
                                    atividades={coluna.atividades}
                                    participantesProjeto={participantesProjeto}
                                    onActivitySaved={reloadProject}
                                />
                            ))}
                        </div>

                        <DragOverlay>
                            {activeItem ? (
                                <CardAtividadePreview atividade={activeItem} participantesProjeto={participantesProjeto} />
                            ) : null}
                        </DragOverlay>
                    </DndContext>
                </div>
            </div>
        </div>
    );
};

export default Projeto;