import React, { useEffect, useMemo, useRef, useState } from 'react';
import { Button } from '@/components/ui/button';
import { Input } from '@/components/ui/input';
import { Dialog, DialogTrigger, DialogContent, DialogHeader, DialogTitle, DialogDescription, DialogFooter, DialogClose } from '@/components/ui/dialog';
import { Settings, Plus, Trash2, Check } from 'lucide-react';
import colunaService from '@/service/movimentos/colunaService';
import { Checkbox } from "@/components/ui/checkbox"
import { Label } from "@/components/ui/label"
import authorizeService from "@/utils/authorizeService"
import { Select, SelectContent, SelectItem, SelectTrigger, SelectValue } from '@/components/ui/select';

/*
  Props:
   - projetoId: id do projeto atual
   - colunas: lista de colunas (array) — cada item { id, nome, ordem, ... }
   - onSave: callback para executar após salvar (ex: reloadProject)
   - canManageProject: optional prop to control whether user can edit columns/participants
*/
function ProjetoAddColuna({ projetoId, colunas = [], onSave = () => { }, canManageProject: propCanManage, situacaoAtividade = [] }) {
  const [open, setOpen] = useState(false);

  const canManageProject = typeof propCanManage === 'boolean' ? propCanManage : authorizeService.hasPermission("MOV.PROJETO_U");

  // manter cópia local das colunas para edição dentro do dialog
  const initial = useMemo(() => (colunas ?? []).map(c => ({ ...c })), [colunas]);
  const [localCols, setLocalCols] = useState(initial);
  const [selectedIndex, setSelectedIndex] = useState(0);
  const [isSaving, setIsSaving] = useState(false);
  const [error, setError] = useState(null);

  const tabsContainerRef = useRef(null);

  useEffect(() => {
    setLocalCols((colunas ?? []).map(c => ({ ...c })));
    setSelectedIndex(0);
  }, [colunas, open]);

  // determina se o dialog deve crescer (até 10 colunas) ou ficar com largura fixa e rolar
  const shouldExpand = (localCols?.length ?? 0) <= 10;

  // indica se existe alguma coluna nova (sem id) não salva
  const hasUnsavedNew = useMemo(() => (localCols ?? []).some(c => !c?.id), [localCols]);

  // rolar a aba selecionada para o centro quando mudar
  useEffect(() => {
    const container = tabsContainerRef.current;
    if (!container) return;
    const child = container.children[selectedIndex];
    if (child && typeof child.scrollIntoView === 'function') {
      child.scrollIntoView({ behavior: 'smooth', inline: 'center', block: 'nearest' });
    }
  }, [selectedIndex, localCols.length]);

  const addColumn = () => {
    // only allow adding if user has manage permission
    if (!canManageProject) return;

    // trava adicional em código (além do disable no botão)
    if (isSaving || hasUnsavedNew) return;

    const novo = {
      id: null,
      nome: 'Nova coluna',
      ordem: (localCols.length ?? 0),
      isNew: true,
      isPermiteAFazer: true,
      isPermiteEmProgresso: true,
      isPermiteConcluido: true,
      isPermiteBloqueado: true,
      isConcluirAtividade: false,
      atividadeStatus: null
    };

    // determine insertion index: right after currently selected tab
    let insertAt = 0;
    if (typeof selectedIndex === 'number' && selectedIndex >= 0 && selectedIndex < localCols.length) {
      insertAt = selectedIndex + 1;
    } else {
      insertAt = localCols.length;
    }

    if (insertAt < 0) insertAt = 0;
    if (insertAt > (localCols.length ?? 0)) insertAt = localCols.length ?? 0;

    const next = [...localCols.slice(0, insertAt), novo, ...localCols.slice(insertAt)];
    setLocalCols(next);
    setSelectedIndex(insertAt); // select the newly created column
  };

  const removeColumn = (idx) => {
    if (!canManageProject) return;
    const c = localCols[idx];
    // prevent removing backlog if name 'Backlog' (case-insensitive)
    if (String((c?.nome ?? '')).toLowerCase() === 'backlog') return;
    const next = localCols.filter((_, i) => i !== idx);
    setLocalCols(next);
    setSelectedIndex(Math.max(0, Math.min(next.length - 1, idx - 1)));
  };

  // enforce a 50-character limit on column names
  const updateNome = (idx, novoNome) => {
    if (!canManageProject) return;
    const trimmed = typeof novoNome === 'string' ? novoNome.slice(0, 50) : novoNome;
    const next = localCols.map((c, i) => i === idx ? { ...c, nome: trimmed } : c);
    setLocalCols(next);
  };

  // Atualiza os 4 flags de status permitidos na coluna selecionada
  const updatePermissaoStatus = (idx, field, value) => {
    if (!canManageProject) return;
    const next = localCols.map((c, i) => i === idx ? { ...c, [field]: !!value } : c);
    setLocalCols(next);
  };

  const isBacklog = (c) => String((c?.nome ?? '')).toLowerCase() === 'backlog';

  const saveAll = async () => {
    if (!canManageProject) {
      setError('Sem permissão para editar colunas deste projeto.');
      return;
    }

    setIsSaving(true);
    setError(null);
    try {
      // detect deletions: items present in original `colunas` prop but not in current `localCols`
      const removed = (colunas ?? [])
        .filter(c => c && c.id != null)
        .filter(orig => !(localCols ?? []).some(l => l && l.id != null && String(l.id) === String(orig.id)));

      if (removed.length > 0) {
        for (const r of removed) {
          try {
            await colunaService.delete(r.id);
          } catch (err) {
            console.error('Erro ao deletar coluna', r, err);
            throw new Error('Erro ao deletar uma coluna. Verifique a conexão e tente novamente.');
          }
        }
      }

      // iterate and create/update remaining columns in the desired order
      for (let i = 0; i < localCols.length; i++) {
        const c = localCols[i];
        const ordem = i + 1;

        const payload = {
          nome: c.nome,
          ordem: ordem,
          isPermiteAFazer: !!c.isPermiteAFazer,
          isPermiteEmProgresso: !!c.isPermiteEmProgresso,
          isPermiteConcluido: !!c.isPermiteConcluido,
          isPermiteBloqueado: !!c.isPermiteBloqueado,
          isConcluirAtividade: !!c.isConcluirAtividade,
          atividadeStatus: c.atividadeStatus
        };

        if (!c.id) {
          await colunaService.create(projetoId, payload);
        } else {
          await colunaService.update(c.id, payload);
        }
      }

      setOpen(false);
      await new Promise(r => setTimeout(r, 250));
      await onSave();
    } catch (err) {
      console.error(err);
      setError(err?.message ?? 'Erro ao salvar colunas. Verifique a conexão e tente novamente.');
    } finally {
      setIsSaving(false);
    }
  };

  const selected = localCols[selectedIndex] ?? {};

  return (
    <Dialog open={open} onOpenChange={setOpen}>
      <div className="inline-block align-middle">
        <DialogTrigger asChild>
          <Button variant="secondary" className="mr-2">
            <Settings className="mr-2 h-4 w-4" />
            Colunas
          </Button>
        </DialogTrigger>
      </div>

      <DialogContent className={`${shouldExpand ? '!w-auto !max-w-[96vw] !sm:!max-w-none' : '!w-[min(96vw,1200px)] !max-w-[1200px]'} min-w-[100vh] max-h-[90vh]`}>
        <DialogHeader>
          <DialogTitle>Colunas</DialogTitle>
          <DialogDescription>
            Visuliza seu fluxo de colunas do projeto.
          </DialogDescription>
        </DialogHeader>

        {/* Tabs horizontal */}
        <div className="mt-4">
          <div className="flex items-center gap-3">
            <button
              type="button"
              onClick={addColumn}
              disabled={!canManageProject || isSaving || hasUnsavedNew}
              className={`text-sm inline-flex items-center gap-2 ${(!canManageProject || isSaving || hasUnsavedNew) ? 'opacity-50 pointer-events-none text-muted-foreground' : 'text-muted-foreground hover:text-foreground'}`}
            >
              <Plus className="h-4 w-4" /> Adicionar coluna
            </button>
            <div className="flex-1" />
          </div>

          {hasUnsavedNew && (
            <div className="mt-2 text-xs text-muted-foreground">Salve a coluna atual antes de adicionar outra.</div>
          )}

          <div className={`mt-3 ${shouldExpand ? 'overflow-visible' : 'overflow-x-auto'}`}>
            <div ref={tabsContainerRef} className="inline-flex gap-3 whitespace-nowrap">
              {localCols.map((c, idx) => (
                <div
                  key={idx + '-' + (c.id ?? 'new')}
                  onClick={() => setSelectedIndex(idx)}
                  className={`px-3 py-1 cursor-pointer whitespace-nowrap border-b-2 ${selectedIndex === idx ? 'border-blue-500 text-blue-600 font-medium' : 'border-transparent text-muted-foreground'} rounded-sm`}
                >
                  {/* Truncated label with tooltip for full name */}
                  <span
                    title={c.nome ?? 'Sem nome'}
                    className="inline-block max-w-[10rem] overflow-hidden text-ellipsis whitespace-nowrap align-middle"
                  >
                    {c.nome || 'Sem nome'}
                  </span>
                </div>
              ))}
            </div>
          </div>
        </div>

        {/* Nome do coluna */}
        <div className="mt-6">
          <div className="text-sm mb-2">Nome:</div>
          {localCols.length === 0 ? (
            <div className="text-sm text-muted-foreground">Nenhuma coluna. Clique em "Adicionar coluna" para criar.</div>
          ) : (
            <>
              <Input
                value={selected?.nome ?? ''}
                onChange={(e) => updateNome(selectedIndex, e.target.value)}
                disabled={isBacklog(selected) || !canManageProject}
                maxLength={50}
                aria-describedby="coluna-nome-help"
              />
              <div id="coluna-nome-help" className="mt-1 text-xs text-muted-foreground">
                {`${(selected?.nome ?? '').length}/50`}
              </div>
              {/* Select de Situação da Atividade */}
              <div className="mt-4">
                <div className="text-sm mb-2 font-medium">Situação que será atribuídas as atividades dessa coluna:</div>
                    <Select
                        value={selected?.atividadeStatus ?? null}
                        onValueChange={(value) => {
                            setLocalCols(prev =>
                                prev.map((c, i) =>
                                    i === selectedIndex ? { ...c, atividadeStatus: value } : c
                                )
                            );
                        }}
                        disabled={!canManageProject || isBacklog(selected)}
                    >
                        <SelectTrigger className="w-full">
                            <SelectValue placeholder="Selecione a situação padrão..." />
                        </SelectTrigger>
                        <SelectContent>
                            {situacaoAtividade.map((situacao) => (
                                <SelectItem key={`${situacao.value}-${situacao.name}`} value={situacao.name}>
                                    {situacao.description}
                                </SelectItem>
                            ))}
                        </SelectContent>
                    </Select>
              </div>
              {/* Novos checkboxes de status permitidos */}
              <div className="mt-4">
                <div className="text-sm mb-2 font-medium">Permitir atividades com Status:</div>
                <div className="flex flex-wrap items-center gap-4">
                  <label className="inline-flex items-center gap-2">
                    <Checkbox
                      checked={!!selected?.isPermiteAFazer}
                      onCheckedChange={(v) => updatePermissaoStatus(selectedIndex, 'isPermiteAFazer', v)}
                      disabled={!canManageProject || isBacklog(selected)}
                    />
                    <Label className="text-sm select-none">A Fazer</Label>
                  </label>

                  <label className="inline-flex items-center gap-2">
                    <Checkbox
                      checked={!!selected?.isPermiteEmProgresso}
                      onCheckedChange={(v) => updatePermissaoStatus(selectedIndex, 'isPermiteEmProgresso', v)}
                      disabled={!canManageProject || isBacklog(selected)}
                    />
                    <Label className="text-sm select-none">Em Progresso</Label>
                  </label>

                  <label className="inline-flex items-center gap-2">
                    <Checkbox
                      checked={!!selected?.isPermiteConcluido}
                      onCheckedChange={(v) => updatePermissaoStatus(selectedIndex, 'isPermiteConcluido', v)}
                      disabled={!canManageProject || isBacklog(selected)}
                    />
                    <Label className="text-sm select-none">Concluídas</Label>
                  </label>

                  <label className="inline-flex items-center gap-2">
                    <Checkbox
                      checked={!!selected?.isPermiteBloqueado}
                      onCheckedChange={(v) => updatePermissaoStatus(selectedIndex, 'isPermiteBloqueado', v)}
                      disabled={!canManageProject || isBacklog(selected)}
                    />
                    <Label className="text-sm select-none">Bloqueadas</Label>
                  </label>
                </div>
              </div>

              <div className="mt-8 flex items-center gap-2">
                {/* remover coluna (exceto backlog) */}
                <button
                  type="button"
                  onClick={() => removeColumn(selectedIndex)}
                  className={`inline-flex items-center gap-2 text-sm text-rose-600 ${isBacklog(selected) || !canManageProject ? 'opacity-50 pointer-events-none' : 'hover:underline'}`}
                >
                  <Trash2 className="h-4 w-4" /> Remover
                </button>
                {isBacklog(selected) && (
                  <div className="text-xs text-muted-foreground ml-2">A coluna Backlog não pode ser renomeada nem removida.</div>
                )}
              </div>
            </>
          )}
        </div>

        {error && <div className="mt-4 text-sm text-rose-600">{error}</div>}

        <DialogFooter className="mt-6">
          <DialogClose asChild>
            <Button variant="ghost" className="mr-2">Cancelar</Button>
          </DialogClose>
          <Button onClick={saveAll} disabled={!canManageProject || isSaving || localCols.length === 0}>
            <Check className="mr-2 h-4 w-4" /> {isSaving ? 'Salvando...' : 'Salvar'}
          </Button>
        </DialogFooter>
      </DialogContent>
    </Dialog>
  );
}

export default ProjetoAddColuna;