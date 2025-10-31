using NHibernate;
using OrgaSys.Server.Core.Entidade.Movimentos;
using OrgaSys.Server.Core.Infra;
using OrgaSys.Server.Repository.Repositories.Movimentos;
using System;
using System.Collections.Generic;
using System.Linq;

namespace OrgaSys.Server.Service.Services.Movimentos
{
    public class ColunaService : IColunaService
    {
        private readonly IColunaRepository _colunaRepository;
        private readonly IAtividadeService _atividadeService;

        public ColunaService(IColunaRepository colunaRepository, IAtividadeService atividadeService)
        {
            _colunaRepository = colunaRepository;
            _atividadeService = atividadeService;
        }

        public void Salvar(int empresaId, int usuarioId, Coluna coluna)
        {
            if (coluna == null)
                throw new FactoringException("Coluna não pode ser null");

            coluna.EmpresaId = empresaId;
            coluna.UsuarioCriacaoId = usuarioId;

            using (var transaction = _colunaRepository.Session.GetCurrentTransaction()?.IsActive == true ? null : _colunaRepository.Session.BeginTransaction())
            {
                try
                {
                    _colunaRepository.Salvar(coluna);
                    transaction.Commit();
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    throw new Exception("Erro ao salvar coluna.", ex);
                }
            }
        }

        public IList<Coluna> ObterPorProjeto(int projetoId)
        {
            return _colunaRepository.Session.QueryOver<Coluna>()
                .Where(c => c.Projeto.Id == projetoId)
                .OrderBy(c => c.Ordem).Asc
                .List();
        }

        public int ObterTotalDeColunas(int projetoId)
        {
            return _colunaRepository.ObterTotalDeColunas(projetoId);
        }

        public void SalvarColunaReordenada(int empresaId, int usuarioId, int projetoId, int ordem, string nome, bool isPermiteAFazer, bool isPermiteEmProgresso, bool isPermiteConcluido, bool isPermiteBloqueado)
        {
            using (var transaction = _colunaRepository.Session.GetCurrentTransaction()?.IsActive == true ? null : _colunaRepository.Session.BeginTransaction())
            {
                try
                {
                    var colunas = _colunaRepository.Session.QueryOver<Coluna>()
                        .Where(c => c.Projeto.Id == projetoId)
                        .And(c => c.Ordem >= ordem)
                        .List();

                    foreach (var c in colunas)
                    {
                        c.Ordem++;
                    }

                    _colunaRepository.Salvar(colunas);

                    var nova = new Coluna
                    {
                        Nome = nome,
                        Ordem = ordem,
                        IsPermiteAFazer = isPermiteAFazer,
                        IsPermiteEmProgresso = isPermiteEmProgresso,
                        IsPermiteConcluido = isPermiteConcluido,
                        IsPermiteBloqueado = isPermiteBloqueado,
                        Projeto = new Projeto { Id = projetoId },
                        EmpresaId = empresaId,
                        UsuarioCriacaoId = usuarioId,
                        DataCriacao = DateTime.UtcNow
                    };

                    _colunaRepository.Salvar(nova);
                    transaction?.Commit();
                }
                catch (Exception ex)
                {
                    transaction?.Rollback();
                    throw new FactoringException($"Erro ao criar coluna: {ex.Message}");
                }
            }
        }

        public void ExcluirColunaReordenada(int usuarioId, Coluna coluna)
        {
            var atividadesDaColuna = _atividadeService.ObterAtividadesPorColuna(coluna.EmpresaId, coluna.Id);

            if (atividadesDaColuna.Any())
            {
                var primeiraColuna = _colunaRepository.Session.QueryOver<Coluna>()
                    .Where(c => c.Projeto.Id == coluna.Projeto.Id)
                    .OrderBy(c => c.Ordem).Asc
                    .Take(1)
                    .SingleOrDefault();

                if (primeiraColuna != null && primeiraColuna.Id != coluna.Id)
                {
                    foreach (var atividade in atividadesDaColuna)
                    {
                        atividade.ColunaId = primeiraColuna.Id;
                    }
                    _atividadeService.Salvar(atividadesDaColuna);
                }
                else
                {
                    throw new FactoringException("Não é possível excluir a única coluna com atividades.");
                }
            }

            using (var transaction = _colunaRepository.Session.GetCurrentTransaction()?.IsActive == true ? null : _colunaRepository.Session.BeginTransaction())
            {
                try
                {
                    coluna.IsDeletado = true;
                    coluna.DataDelecao = DateTime.UtcNow;
                    coluna.UsuarioDelecaoId = usuarioId;
                    _colunaRepository.Salvar(coluna);

                    var projetoId = coluna.Projeto?.Id ?? 0;
                    var posteriores = _colunaRepository.Session.QueryOver<Coluna>()
                        .Where(c => c.Projeto.Id == projetoId)
                        .And(c => c.Ordem > coluna.Ordem)
                        .List();

                    foreach (var c in posteriores)
                    {
                        c.Ordem--;
                    }

                    if (posteriores.Any())
                    {
                        _colunaRepository.Salvar(posteriores);
                    }

                    transaction?.Commit();
                }
                catch (Exception ex)
                {
                    transaction?.Rollback();
                    throw new FactoringException($"Erro ao remover coluna: {ex.Message}");
                }
            }
        }
    }
}
