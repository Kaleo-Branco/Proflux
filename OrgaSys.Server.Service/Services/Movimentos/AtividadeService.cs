using OrgaSys.Server.Core.Domain.ValueObject;
using OrgaSys.Server.Core.Entidade.Movimentos;
using OrgaSys.Server.Core.Model.Movimentos;
using OrgaSys.Server.Core.Entidade.Sistema;
using OrgaSys.Server.Repository.Repositories.Movimentos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NHibernate;
using OrgaSys.Server.Core.Infra;
using OrgaSys.Server.Service.Services.Sistema;

namespace OrgaSys.Server.Service.Services.Movimentos
{

    public class AtividadeService : IAtividadeService
    {

        private readonly IAtividadeRepository _atividadeRepository;
        private readonly IColunaRepository _colunaRepository;
        private readonly IConfiguracaoService _configuracaoService;
        private readonly IEmailService _emailService;
        private readonly IUsuarioService _usuarioService;

        public AtividadeService(IAtividadeRepository atividadeRepository, IColunaRepository colunaRepository, IConfiguracaoService configuracaoService, IEmailService emailService, IUsuarioService usuarioService)
        {
            _atividadeRepository = atividadeRepository;
            _colunaRepository = colunaRepository;
            _configuracaoService = configuracaoService;
            _emailService = emailService;
            _usuarioService = usuarioService;
        }

        public IList<Atividade>ObterAtividades(int empresaId, int? projetoId = null, int? usuarioResponsavelId = null, SituacaoAtividade? situacaoAtividade = null, DateTime? dataInicio = null, DateTime? dataFinal = null, TipoDataGerencia? tipoDataGerencia = null, bool isMostrarApenasSemUsuario = false)
        {
            return _atividadeRepository.ObterAtividades(empresaId, projetoId, usuarioResponsavelId, situacaoAtividade, dataInicio, dataFinal, tipoDataGerencia, isMostrarApenasSemUsuario);
        }

        public Atividade ObterPorId(int atividadeId)
        {
            return _atividadeRepository.ObterPorId(atividadeId);
        }

        public IList<AtividadeDashboard> ObterResumoAtividadesPorMes(int empresaId, int? usuarioResponsavelId = null, DateTime? dataInicio = null, DateTime? dataFinal = null)
        {
            return _atividadeRepository.ObterResumoAtividadesPorMes(empresaId, usuarioResponsavelId, dataInicio, dataFinal);
        }

        public void Salvar(int usuarioId, Atividade atividade)
        {
            if (atividade == null)
                throw new ArgumentNullException(nameof(atividade));

            if (usuarioId == null)
                throw new ArgumentNullException(nameof(usuarioId));

            atividade.UsuarioCriacaoId = usuarioId;
            atividade.DataCriacao = DateTime.UtcNow;

            using (var transaction = _atividadeRepository.Session.GetCurrentTransaction()?.IsActive == true ? null : _atividadeRepository.Session.BeginTransaction())
            {
                try
                {
                    _atividadeRepository.Salvar(atividade);
                    transaction.Commit();
                }
                catch (Exception)
                {
                    transaction.Rollback();
                    throw;
                }
            }
        }

        public void Salvar(Atividade atividade)
        {
            if (atividade == null)
                throw new ArgumentNullException(nameof(atividade));

            using (var transaction = _atividadeRepository.Session.GetCurrentTransaction()?.IsActive == true ? null : _atividadeRepository.Session.BeginTransaction())
            {
                try
                {
                    _atividadeRepository.Salvar(atividade);
                    transaction.Commit();
                }
                catch (Exception)
                {
                    transaction.Rollback();
                    throw;
                }
            }
        }

        public void Salvar(IList<Atividade> atividades)
        {
            if (atividades == null || atividades.Count == 0)
                throw new ArgumentNullException(nameof(atividades));

            using (var transaction = _atividadeRepository.Session.GetCurrentTransaction()?.IsActive == true ? null : _atividadeRepository.Session.BeginTransaction())
            {
                try
                {
                    foreach (var atividade in atividades)
                    {
                        _atividadeRepository.Salvar(atividade);
                    }
                    transaction.Commit();
                }
                catch (Exception)
                {
                    transaction.Rollback();
                    throw;
                }
            }
        }

        public void MoverAtividade(int usuarioId, int atividadeId, int toColumnId, int newIndex)
        {
            if (usuarioId <= 0) throw new ArgumentException("Usuário inválido.", nameof(usuarioId));

            var atividade = _atividadeRepository.ObterPorId(atividadeId);
            if (atividade == null) throw new InvalidOperationException("Atividade não encontrada.");

            var colunaDestino = _colunaRepository.ObterPorId(toColumnId);

            if (colunaDestino != null) {
                if (!colunaDestino.IsPermiteAFazer && atividade.Situacao == SituacaoAtividade.AFazer)
                    throw new FactoringException("Essa coluna não permite atividades a fazer.");
                else if (!colunaDestino.IsPermiteEmProgresso && atividade.Situacao == SituacaoAtividade.EmProgresso)
                    throw new FactoringException("Essa coluna não permite atividades em progresso.");
                else if (!colunaDestino.IsPermiteBloqueado && atividade.Situacao == SituacaoAtividade.Bloqueado)
                    throw new FactoringException("Essa coluna não permite atividades bloqueadas.");
                else if (!colunaDestino.IsPermiteConcluido && atividade.Situacao == SituacaoAtividade.Concluido)
                    throw new FactoringException("Essa coluna não permite atividades concluídas.");
            }

            if (colunaDestino.AtividadeStatus != null)
            {
                var statusAnterior = atividade.Situacao;
                atividade.Situacao = colunaDestino.AtividadeStatus;

                if (colunaDestino.AtividadeStatus == SituacaoAtividade.Concluido && statusAnterior != SituacaoAtividade.Concluido)
                {
                    atividade.DataConclusao = DateTime.UtcNow;

                    if (_configuracaoService.ObterConfiguracao<bool>(KeyConfiguracao.Chaves.Email.IsNotificarAtividadeConcluida, atividade.EmpresaId))
                    {
                        if (atividade.UsuarioResponsavelId.HasValue)
                        {
                            var usuario = _usuarioService.GetById(atividade.UsuarioResponsavelId.Value);

                            var mensagem = $"A atividade '{atividade.Titulo}' foi marcada como concluída.";

                            _emailService.NotificarAtividadeConcluida(usuario.Email, mensagem, atividade.EmpresaId);
                        }
                    }
                    
                }
                else
                    atividade.DataConclusao = null;
            }


            var fromColumnId = atividade.ColunaId;
            var projetoId = atividade.ProjetoId;
            var empresaId = atividade.EmpresaId;

            // Garantir que ordem da atividade movida não seja nula
            var oldIndex = atividade.Ordem ?? 0;
            var insertAt = Math.Max(0, newIndex);

            using (var tx = _atividadeRepository.Session.GetCurrentTransaction()?.IsActive == true ? null : _atividadeRepository.Session.BeginTransaction())
            {
                try
                {
                    // Caso intra-coluna (mesma coluna)
                    if (fromColumnId == toColumnId)
                    {
                        if (insertAt > oldIndex)
                        {
                            // shift left (decrement) itens entre oldIndex+1 .. insertAt
                            _atividadeRepository.Session.CreateQuery(
                                "UPDATE Atividade a SET a.Ordem = a.Ordem - 1 WHERE a.ColunaId = :colId AND a.Ordem > :oldIndex AND a.Ordem <= :insertAt")
                                .SetParameter("colId", fromColumnId)
                                .SetParameter("oldIndex", oldIndex)
                                .SetParameter("insertAt", insertAt)
                                .ExecuteUpdate();
                        }
                        else if (insertAt < oldIndex)
                        {
                            // shift right (increment) itens entre insertAt .. oldIndex-1
                            _atividadeRepository.Session.CreateQuery(
                                "UPDATE Atividade a SET a.Ordem = a.Ordem + 1 WHERE a.ColunaId = :colId AND a.Ordem >= :insertAt AND a.Ordem < :oldIndex")
                                .SetParameter("colId", fromColumnId)
                                .SetParameter("insertAt", insertAt)
                                .SetParameter("oldIndex", oldIndex)
                                .ExecuteUpdate();
                        }

                        // finalmente atualiza a atividade movida
                        atividade.Ordem = insertAt;
                        _atividadeRepository.Salvar(atividade);
                    }
                    else
                    {
                        // movimento entre colunas
                        // 1) decrementar ordens na coluna origem para fechar gap (itens com ordem maior que oldIndex)
                        _atividadeRepository.Session.CreateQuery(
                            "UPDATE Atividade a SET a.Ordem = a.Ordem - 1 WHERE a.ColunaId = :fromCol AND a.Ordem > :oldIndex")
                            .SetParameter("fromCol", fromColumnId)
                            .SetParameter("oldIndex", oldIndex)
                            .ExecuteUpdate();

                        // 2) incrementar ordens na coluna destino para abrir espaço (itens com ordem >= insertAt)
                        _atividadeRepository.Session.CreateQuery(
                            "UPDATE Atividade a SET a.Ordem = a.Ordem + 1 WHERE a.ColunaId = :toCol AND a.Ordem >= :insertAt")
                            .SetParameter("toCol", toColumnId)
                            .SetParameter("insertAt", insertAt)
                            .ExecuteUpdate();

                        // 3) atualizar atividade movida (coluna + ordem)
                        atividade.ColunaId = toColumnId;
                        atividade.Ordem = insertAt;
                        _atividadeRepository.Salvar(atividade);
                    }

                    tx?.Commit();
                }
                catch
                {
                    tx?.Rollback();
                    throw;
                }
            }
        }

        public IList<Atividade> ObterAtividadesPorColuna(int empresaId, int colunaId)
        {
            return _atividadeRepository.ObterAtividadesPorColuna(empresaId, colunaId);
        }

        // new: excluir atividade e reordenar as atividades restantes na coluna
        public void ExcluirAtividadeReordenada(int usuarioId, int atividadeId)
        {
            if (usuarioId <= 0) throw new ArgumentException("Usuário inválido.", nameof(usuarioId));

            var atividade = _atividadeRepository.ObterPorId(atividadeId);
            if (atividade == null) throw new InvalidOperationException("Atividade não encontrada.");

            var colunaId = atividade.ColunaId;
            var oldIndex = atividade.Ordem ?? 0;

            using (var tx = _atividadeRepository.Session.GetCurrentTransaction()?.IsActive == true ? null : _atividadeRepository.Session.BeginTransaction())
            {
                try
                {
                    // soft delete
                    atividade.IsDeletado = true;
                    atividade.DataDelecao = DateTime.UtcNow;
                    atividade.UsuarioDelecaoId = usuarioId;
                    _atividadeRepository.Salvar(atividade);

                    // decrement orders for items after the removed one
                    _atividadeRepository.Session.CreateQuery(
                        "UPDATE Atividade a SET a.Ordem = a.Ordem - 1 WHERE a.ColunaId = :colId AND a.Ordem > :oldIndex")
                        .SetParameter("colId", colunaId)
                        .SetParameter("oldIndex", oldIndex)
                        .ExecuteUpdate();

                    tx?.Commit();
                }
                catch
                {
                    tx?.Rollback();
                    throw;
                }
            }
        }
    }
}
