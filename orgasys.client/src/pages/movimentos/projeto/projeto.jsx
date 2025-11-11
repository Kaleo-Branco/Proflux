import { useEffect, useMemo, useState, useCallback } from "react";
import { useLoaderData } from "react-router-dom";
import { useToast } from '@/context/ToastContext';
import { PageHeader } from '@/components/ui/page-header';
import { useForm } from "react-hook-form";
import { Form, FormControl, FormField, FormItem } from '@/components/ui/form';
import { Input } from '@/components/ui/input';
import { Button } from '@/components/ui/button';
import { Card, CardContent } from '@/components/ui/card';
import { Select, SelectContent, SelectItem, SelectTrigger, SelectValue } from '@/components/ui/select';
import usuarioService from "@/service/cadastro/usuarioService";
import atividadeService from '@/service/movimentos/atividadeService';
import projetoService from '@/service/movimentos/projetoService';
import authorizeService from "@/utils/authorizeService";
import { DragOverlay } from "@dnd-kit/core";
import { SearchIcon, X } from 'lucide-react';
import AdicionarParticipanteProjetoSheet from "./components/adicionar-particitante-projeto-sheet";
import ProjetoAddColuna from "./components/projeto-add-coluna";
import ProjetoColuna from "./components/projeto-coluna";

import {
    DndContext,
    PointerSensor,
    closestCenter,
    useSensor,
    useSensors
} from "@dnd-kit/core";
import { arrayMove } from "@dnd-kit/sortable";
import CardAtividadePreview from "./components/card-atividade-preview";
import helperService from '@/utils/helperService';

// ---------- Helpers puros ----------
const normalizeColuna = (c, proj) => ({
  id: c?.id ?? null,
  nome: c?.nome ?? 'Sem nome',
  ordem: Number(c?.ordem ?? 0),
  projetoId: c?.projetoId ?? proj?.id ?? null,
  isConcluirAtividade: c?.isConcluirAtividade,
  isPermiteAFazer: c?.isPermiteAFazer,
  isPermiteEmProgresso: c?.isPermiteEmProgresso,
  isPermiteConcluido: c?.isPermiteConcluido,
  isPermiteBloqueado: c?.isPermiteBloqueado,
  atividadeStatus: c?.atividadeStatus ?? null
});

const normalizeAtividade = (a, proj) => ({
  ...a,
  id: a?.id ?? null,
  ordem: (a?.ordem) != null ? Number(a?.ordem) : 0,
  colunaId: a?.colunaId ?? null,
  projetoId: a?.projetoId ?? proj?.id ?? null,
  usuarioResponsavelId: a?.usuarioResponsavelId,
  usuarioResponsavelNome: a?.usuarioResponsavelNome ?? '—'
});

const buildColumnsWithActivities = (proj) => {
  if (!proj) return [];
  const rawColunas = proj?.colunas ?? proj?.Colunas ?? [];
  const rawAtividades = proj?.atividades ?? proj?.Atividades ?? [];

  const cols = (rawColunas ?? []).map(c => normalizeColuna(c, proj)).sort((a, b) => (a.ordem ?? 0) - (b.ordem ?? 0));

  (rawAtividades ?? []).map(a => normalizeAtividade(a, proj)).forEach(a => {
    if (!a || a.id == null) return;
    let target = cols.find(c => Number(c.id) === Number(a.colunaId)) ?? cols.find(c => Number(c.ordem) === Number(a.colunaId));
    if (!target) {
      if (cols.length === 0) {
        cols.push({
          id: 'sem-coluna',
          nome: 'Sem Coluna',
          ordem: 0,
          projetoId: proj?.id ?? proj?.Id ?? null,
          atividades: [a]
        });
      } else {
        cols[0].atividades = cols[0].atividades ?? [];
        cols[0].atividades.push(a);
      }
      return;
    }
    target.atividades = target.atividades ?? [];
    target.atividades.push(a);
  });

  cols.forEach(c => {
    c.atividades = (c.atividades ?? []).sort((x, y) => {
      const ox = Number(x.ordem ?? 0);
      const oy = Number(y.ordem ?? 0);
      if (ox !== oy) return ox - oy;
      return Number(x.id ?? 0) - Number(y.id ?? 0);
    });
  });

  return cols.map(c => ({
    id: c.id,
    nome: c.nome,
    ordem: c.ordem,
    projetoId: c.projetoId,
    isConcluirAtividade: !!c.isConcluirAtividade,
    isPermiteAFazer: !!c.isPermiteAFazer,
    isPermiteEmProgresso: !!c.isPermiteEmProgresso,
    isPermiteConcluido: !!c.isPermiteConcluido,
    isPermiteBloqueado: !!c.isPermiteBloqueado,
    atividadeStatus: c.atividadeStatus ?? null,
    atividades: (c.atividades ?? []).map(a => ({
      ...a,
      id: a.id,
      ordem: a.ordem,
      colunaId: a.colunaId,
      projetoId: a.projetoId,
      usuarioResponsavelId: a.usuarioResponsavelId,
      usuarioResponsavelNome: a.usuarioResponsavelNome
    }))
  }));
};

const permKeyFromSituacao = (situacaoRaw) => {
  const s = String(situacaoRaw ?? '').toLowerCase().normalize('NFD').replace(/\p{Diacritic}/gu, '');
  if (s === 'afazer' || s === 'a fazer') return 'isPermiteAFazer';
  if (s === 'emprogresso' || s === 'em progresso') return 'isPermiteEmProgresso';
  if (s === 'concluido' || s === 'concluida' || s === 'concluidas' || s === 'concluídas') return 'isPermiteConcluido';
  if (s === 'bloqueado' || s === 'bloqueada') return 'isPermiteBloqueado';
  return null;
};

const parseActivityIdFromSortableId = (id) => {
  if (!id) return null;
  const s = String(id);
  return s.startsWith('atividade-') ? s.replace('atividade-', '') : s;
};

const parseColumnIdFromSortableId = (id) => {
  if (!id) return null;
  const s = String(id);
  if (s.startsWith('col-')) return s.replace('col-', '');
  if (!isNaN(Number(s))) return s;
  return null;
};

const reindex = (arr) => arr.map((a, i) => ({ ...a, ordem: i }));

function Projeto() {
  const projetoResolve = useLoaderData()?.data ?? {};
  const { showToast } = useToast();
  const [isLoading, setIsLoading] = useState(false);

  const [participantesProjeto, setParticipantesProjeto] = useState([]);
  const [situacaoAtividade, setSituacaoAtividade] = useState([]);
  const [prioridades, setPrioridades] = useState([]);
  const [activeId, setActiveId] = useState(null);

  // permissions
  const canMoveActivities = authorizeService.hasPermission("MOV.PROJETO_MOVER_ATIVIDADE");
  const canEditActivity = authorizeService.hasPermission("MOV.PROJETO_EDITAR_ATIVIDADE");
  const canEditColumns = authorizeService.hasPermission("MOV.PROJETO_EDITAR_COLUNA");
  const canManageProject = authorizeService.hasPermission("MOV.PROJETO_U");

  // baseColumns mantém os dados originais do projeto (sem filtros aplicados)
  const [baseColunas, setBaseColunas] = useState(buildColumnsWithActivities(projetoResolve));
  // colunas é o estado usado pela UI — pode ser filtrado localmente
  const [colunas, setColunas] = useState(buildColumnsWithActivities(projetoResolve));

  const formProjeto = useForm({
    defaultValues: projetoResolve
  });

  useEffect(() => {
    const built = buildColumnsWithActivities(formProjeto.formState.defaultValues ?? projetoResolve);
    setBaseColunas(built);
    setColunas(built);
  }, [formProjeto.formState.defaultValues, projetoResolve]);

  // Carrega participantes quando houver id do projeto
  useEffect(() => {
    const id = formProjeto.formState.defaultValues?.id ?? projetoResolve?.id;
    let ignore = false;

    const load = async () => {
      if (!id) {
        if (!ignore) setParticipantesProjeto([]);
        return;
      }
      try {
        const response = await usuarioService.getParticipantesDoProjeto(id);
        if (!ignore) setParticipantesProjeto(response.data ?? []);
      } catch {
        if (!ignore) setParticipantesProjeto([]);
      }
    };

    load();
    return () => { ignore = true; };
  }, [projetoResolve?.id, formProjeto.formState.defaultValues?.id]);

  // Carrega enums (situação/prioridade) apenas uma vez
  useEffect(() => {
    let ignore = false;
    const loadEnums = async () => {
      try {
        const [sitResp, priResp] = await Promise.all([
          helperService.getSituacaoAtividade(),
          helperService.getPriotidadeTarefa()
        ]);
        if (!ignore) {
          setSituacaoAtividade(sitResp?.data ?? []);
          setPrioridades(priResp?.data ?? []);
        }
      } catch (e) {
        // opcional: exibir toast no futuro
      }
    };
    loadEnums();
    return () => { ignore = true; };
  }, []);

  const formBuscaAtividades = useForm({
    defaultValues: {
      atividade: "",
      usuariosProjeto: null,
      tagId: []
    }
  });

    // Build an unfiltered, up-to-date snapshot applying current UI positions over the full dataset
    const getLatestSourceForFilter = useCallback(() => {
        // Map atividadeId -> { colunaId, ordem } from current UI state
        const pos = new Map();
        for (const c of colunas) {
            (c.atividades ?? []).forEach((a, index) => {
                pos.set(String(a.id), { colunaId: c.id, ordem: index });
            });
        }

        // Start with base columns (full dataset)
        const colsById = new Map();
        const result = (baseColunas ?? []).map(c => {
            const clone = { ...c, atividades: [] };
            colsById.set(String(clone.id), clone);
            return clone;
        });

        // Ensure columns existing only in the current UI also exist in the snapshot
        for (const c of colunas) {
            const key = String(c.id);
            if (!colsById.has(key)) {
                const clone = { ...c, atividades: [] };
                colsById.set(key, clone);
                result.push(clone);
            }
        }

        const ensureCol = (id) => {
            const key = String(id);
            return colsById.get(key) ?? result[0] ?? null;
        };

        // Place all activities using latest position (if known), otherwise original
        const allActs = (baseColunas ?? []).flatMap(c => c.atividades ?? []);
        allActs.forEach(a => {
            const p = pos.get(String(a.id));
            const targetColId = p?.colunaId ?? a.colunaId;
            const target = ensureCol(targetColId);
            if (!target) return;
            target.atividades.push({
                ...a,
                colunaId: target.id,
                ordem: p?.ordem ?? a.ordem ?? 0
            });
        });

        // Sort each column
        result.forEach(c => {
            c.atividades = (c.atividades ?? []).slice().sort((x, y) => {
                const ox = Number(x.ordem ?? 0);
                const oy = Number(y.ordem ?? 0);
                if (ox !== oy) return ox - oy;
                return Number(x.id ?? 0) - Number(y.id ?? 0);
            });
        });

        return result;
    }, [baseColunas, colunas]);

  // Busca/filtra atividades localmente
    const buscaAtividades = useCallback(() => {
        const values = formBuscaAtividades.getValues();
        const texto = (values.atividade ?? '').toString().trim().toLowerCase();
        const usuariosSelecionados = values.usuariosProjeto ?? [];

        const usuariosSet = new Set(
            (Array.isArray(usuariosSelecionados) ? usuariosSelecionados : [usuariosSelecionados])
                .filter(v => v !== undefined && v !== null && v !== '')
                .map(v => {
                    if (typeof v === 'object' && v !== null) {
                        if ('id' in v) return String(v.id);
                        if ('value' in v) return String(v.value);
                        if ('text' in v) return String(v.text);
                    }
                    return String(v);
                })
        );

        const hasTextFilter = texto.length > 0;
        const hasUserFilter = usuariosSet.size > 0;

        // Use the latest snapshot (base + current positions)
        const source = getLatestSourceForFilter();

        if (!hasTextFilter && !hasUserFilter) {
            setColunas(source);
            return;
        }

        const filtered = source.map(col => {
            const atividades = (col.atividades ?? []).filter(a => {
                const title = (a.titulo ?? a.Titulo ?? a.usuarioResponsavelNome ?? '').toString().toLowerCase();
                const responsavelId =
                    a.usuarioResponsavelId ??
                    a.UsuarioResponsavelId ??
                    (a.usuarioResponsavel && (a.usuarioResponsavel.id ?? a.usuarioResponsavel.Id)) ?? '';
                const responsavelIdStr = responsavelId != null ? String(responsavelId) : '';

                if (hasTextFilter && !title.includes(texto)) return false;
                if (hasUserFilter && !usuariosSet.has(responsavelIdStr)) return false;

                return true;
            });
            return { ...col, atividades };
        });

        setColunas(filtered);
    }, [formBuscaAtividades, getLatestSourceForFilter]);

  const reloadProject = useCallback(async () => {
    setIsLoading(true);
    try {
      const id = formProjeto.getValues().id ?? formProjeto.formState.defaultValues?.id ?? projetoResolve?.id;
      if (!id) return;

      const projetoAtualizado = await projetoService.getById(id);

      if (projetoAtualizado?.data) {
        formProjeto.reset(projetoAtualizado.data);
        const built = buildColumnsWithActivities(projetoAtualizado.data);
        setBaseColunas(built);
        setColunas(built);
      }

      try {
        const participantes = await usuarioService.getParticipantesDoProjeto(id);
        setParticipantesProjeto(participantes.data ?? []);
      } catch {
        showToast('error', 'Erro ao recarregar participantes do projeto.');
      }
    } catch {
      showToast('error', 'Erro ao recarregar o projeto.');
    } finally {
      setIsLoading(false);
    }
  }, [formProjeto, projetoResolve?.id, showToast]);

  // Corrige regras de Hooks: sempre invocar hooks na mesma ordem
  const pointerSensor = useSensor(PointerSensor);
  const sensors = useSensors(pointerSensor);

  const isMoveAllowed = useCallback((atividadeObj, targetCol) => {
    if (!atividadeObj || !targetCol) return true;
    const key = permKeyFromSituacao(atividadeObj.situacao ?? atividadeObj.situacaoDescription);
    if (!key) return true;
    return !!targetCol[key];
  }, []);

  const handleDragStart = useCallback(({ active }) => {
    if (!canMoveActivities) return;
    setActiveId(String(active.id));
  }, [canMoveActivities]);

  const handleDragCancel = useCallback(() => {
    setActiveId(null);
  }, []);

  const handleDragEnd = useCallback(async (event) => {
    if (!canMoveActivities) return;
    const { active, over } = event;
    if (!over) {
      setActiveId(null);
      return;
    }

    const activeRaw = String(active.id);
    const overRaw = String(over.id);

    const atividadeIdParsed = parseActivityIdFromSortableId(activeRaw);
    const atividadeId = atividadeIdParsed == null ? null : Number(atividadeIdParsed);
    if (atividadeId == null || Number.isNaN(atividadeId)) {
      setActiveId(null);
      return;
    }

    const sourceColIndex = colunas.findIndex(c => (c.atividades ?? []).some(a => Number(a.id) === Number(atividadeId)));
    if (sourceColIndex === -1) {
      setActiveId(null);
      return;
    }

    let targetColId = null;
    if (overRaw.startsWith('col-')) {
      targetColId = parseColumnIdFromSortableId(overRaw);
    } else if (overRaw.startsWith('atividade-')) {
      const overActivityId = parseActivityIdFromSortableId(overRaw);
      const found = colunas.find(c => (c.atividades ?? []).some(a => String(a.id) === String(overActivityId)));
      if (found) targetColId = found.id;
    } else {
      targetColId = overRaw;
    }

    if (targetColId == null) {
      setActiveId(null);
      return;
    }

    const targetColIndex = colunas.findIndex(c => String(c.id) === String(targetColId));
    if (targetColIndex === -1) {
      setActiveId(null);
      return;
    }

    const sourceCol = colunas[sourceColIndex];
    const targetCol = colunas[targetColIndex];

    const movingActivity = (sourceCol.atividades ?? []).find(a => Number(a.id) === Number(atividadeId));

    if (!isMoveAllowed(movingActivity, targetCol)) {
      const statusText = movingActivity?.situacaoDescription ?? movingActivity?.situacao ?? 'este status';
      showToast('warning', `A coluna "${targetCol.nome}" não permite atividades com status ${statusText}.`);
      setActiveId(null);
      return;
    }

    // Calcular targetIndex
    const sourceActivities = sourceCol.atividades ?? [];
    const targetActivities = targetCol.atividades ?? [];
    let targetIndex;

    if (overRaw.startsWith('col-')) {
      targetIndex = targetActivities.length;
    } else {
      const overActivityId = parseActivityIdFromSortableId(overRaw);
      const foundIndex = (sourceColIndex === targetColIndex ? sourceActivities : targetActivities)
        .findIndex(a => String(a.id) === String(overActivityId));
      targetIndex = foundIndex === -1 ? targetActivities.length : foundIndex;
    }

    const sourceIndex = sourceActivities.findIndex(a => Number(a.id) === Number(atividadeId));
    if (sourceIndex === -1) {
      setActiveId(null);
      return;
    }
    if (targetIndex < 0) targetIndex = 0;

    const previous = colunas;

    let newColunas;
    if (sourceColIndex === targetColIndex) {
      const reordered = arrayMove(sourceActivities, sourceIndex, targetIndex);
      newColunas = colunas.map((c, idx) =>
        idx === sourceColIndex ? { ...c, atividades: reindex(reordered) } : c
      );
    } else {
      const moved = { ...sourceActivities[sourceIndex], colunaId: targetCol.id };
      const newSource = reindex(sourceActivities.filter((_, i) => i !== sourceIndex));
      const newTarget = reindex([
        ...targetActivities.slice(0, targetIndex),
        moved,
        ...targetActivities.slice(targetIndex)
      ]);

      newColunas = colunas.map((c, idx) => {
        if (idx === sourceColIndex) return { ...c, atividades: newSource };
        if (idx === targetColIndex) return { ...c, atividades: newTarget };
        return c;
      });
    }

    setColunas(newColunas);

    try {
      const projetoId = Number(formProjeto.formState.defaultValues?.id ?? projetoResolve?.id);
      await atividadeService.move({
        atividadeId: Number(atividadeId),
        fromColumnId: Number(sourceCol.id),
        toColumnId: Number(targetCol.id),
        newIndex: Number(targetIndex),
        projetoId
      });
    } catch {
      showToast('error', 'Erro ao mover atividade. Alterações revertidas.');
      setColunas(previous);
    } finally {
        setActiveId(null);
        reloadProject();
    }
  }, [canMoveActivities, colunas, formProjeto.formState.defaultValues?.id, isMoveAllowed, projetoResolve?.id, showToast]);

  // compute activeItem para o DragOverlay
  const activeItem = useMemo(() => {
    if (!activeId) return null;
    const atividadeId = parseActivityIdFromSortableId(activeId);
    if (!atividadeId) return null;
    for (const c of colunas) {
      const found = (c.atividades ?? []).find(a => String(a.id) === String(atividadeId));
      if (found) return found;
    }
    return null;
  }, [activeId, colunas]);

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
        <Card className="col-span-12">
          <Form {...formBuscaAtividades}>
            <form onSubmit={formBuscaAtividades.handleSubmit(buscaAtividades)}>
              <CardContent>
                <div className="grid grid-cols-12 gap-4">
                  <FormField
                    control={formBuscaAtividades.control}
                    name="atividade"
                    render={({ field }) => (
                      <FormItem className="col-span-4">
                        <FormControl>
                          <Input type="text" placeholder="Nome da atividade" {...field} />
                        </FormControl>
                      </FormItem>
                    )}
                  />
                  <FormField
                    control={formBuscaAtividades.control}
                    name="usuariosProjeto"
                    render={({ field }) => (
                      <FormItem className="col-span-4">
                        <FormControl>
                          <div className="flex items-center gap-2">
                            <Select onValueChange={field.onChange} value={field.value ?? undefined}>
                              <SelectTrigger className="w-full">
                                <SelectValue placeholder="Selecione um usuário participante..." />
                              </SelectTrigger>
                              <SelectContent>
                                {participantesProjeto.map((participante) => (
                                  <SelectItem key={`${participante.id}-${participante.text}`} value={String(participante.id)}>
                                    {participante.text}
                                  </SelectItem>
                                ))}
                              </SelectContent>
                            </Select>

                            <button
                              type="button"
                              onClick={(e) => {
                                e.stopPropagation();
                                e.preventDefault();
                                formBuscaAtividades.setValue('usuariosProjeto', [], { shouldDirty: true });
                              }}
                              title="Remover usuário do filtro"
                              aria-label="Remover usuário do filtro"
                              className="inline-flex items-center justify-center h-8 w-8 rounded-md text-rose-600 hover:bg-rose-50"
                            >
                              <X className="h-4 w-4" />
                            </button>
                          </div>
                        </FormControl>
                      </FormItem>
                    )}
                  />
                  <div className="grid grid-flow-col col-span-2 justify-items-center gap-2">
                    {canManageProject && (
                      <AdicionarParticipanteProjetoSheet
                        projetoId={formProjeto.formState.defaultValues?.id ?? projetoResolve?.id}
                        gerentesProjeto={formProjeto.formState.defaultValues?.gerenteProjeto}
                        empresaId={formProjeto.formState.defaultValues?.empresaId}
                        onSave={reloadProject}
                      />
                    )}
                    <ProjetoAddColuna
                      projetoId={formProjeto.formState.defaultValues?.id ?? projetoResolve?.id}
                      colunas={colunas}
                      onSave={reloadProject}
                      canManageProject={canEditColumns}
                      situacaoAtividade={situacaoAtividade}
                    />
                  </div>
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
                  situacaoAtividade={situacaoAtividade}
                  prioridades={prioridades}
                  onActivitySaved={reloadProject}
                  canMoveActivities={canMoveActivities}
                  canEditActivity={canEditActivity}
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
}

export default Projeto;