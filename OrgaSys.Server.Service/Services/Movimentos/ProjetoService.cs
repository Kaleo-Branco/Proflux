using NHibernate;
using OrgaSys.Server.Core.Domain.ValueObject;
using OrgaSys.Server.Core.Entidade.Movimentos;
using OrgaSys.Server.Core.Entidade.Sistema;
using OrgaSys.Server.Core.Infra;
using OrgaSys.Server.Model.Movimentos.Projeto;
using OrgaSys.Server.Repository.Repositories.Movimentos;
using System;
using System.Collections.Generic;
using System.Linq;

namespace OrgaSys.Server.Service.Services.Movimentos
{
    public class ProjetoService : IProjetoService
    {
        private readonly IProjetoRepository _projetoRepository;
        private readonly IColunaRepository _colunaRepository;
        private readonly IGerenteProjetoRepository _gerenteProjetoRepository;

        public ProjetoService(
            IProjetoRepository projetoRepository,
            IColunaRepository colunaRepository,
            IGerenteProjetoRepository gerenteProjetoRepository)
        {
            _projetoRepository = projetoRepository;
            _colunaRepository = colunaRepository;
            _gerenteProjetoRepository = gerenteProjetoRepository;
        }

        public Projeto ObterPorId(int empresaId, int projetoId)
        {
            if (projetoId <= 0)
                throw new FactoringException("ID do projeto inválido.");

            var projeto = _projetoRepository.ObterPorId(projetoId);

            if (projeto == null || projeto.EmpresaId != empresaId)
                throw new FactoringException("Projeto não encontrado.");

            return projeto;
        }

        public IList<Projeto> ObterTodos(int empresaId, Usuario usuario, string? nomeProjeto, SituacaoProjeto situacaoProjeto, DateTime? dataInicio = null, DateTime? dataFinal = null)
        {
            return _projetoRepository.ObterTodos(empresaId, usuario, nomeProjeto, situacaoProjeto, dataInicio, dataFinal);
        }

        public void Salvar(Projeto projeto, ProjetoUpdateModel model)
        {
            if (projeto == null)
                throw new FactoringException("Projeto não pode ser null.");

            using (var transaction = _projetoRepository.Session.GetCurrentTransaction()?.IsActive == true ? null : _projetoRepository.Session.BeginTransaction())
            {
                try
                {
                    // Sincroniza gerentes apenas se o cliente enviou a lista (nulo significa "não alterar")
                    if (model?.Gerentes != null)
                    {
                        // Garante a coleção carregada
                        projeto.Gerentes ??= new List<GerenteProjeto>();

                        // Normaliza lista recebida: (TipoEntidade, EntidadeId)
                        var incoming = model.Gerentes
                            .Where(g => g != null)
                            .Select(g =>
                            {
                                if (!TryParseTipoEntidade(g.EntidadeGerente, out var tipo))
                                    throw new FactoringException($"Tipo de entidade de gerente inválido: '{g.EntidadeGerente}'.");
                                if (g.EntidadeId <= 0)
                                    throw new FactoringException("EntidadeId inválido para gerente do projeto.");
                                return new { Tipo = tipo, g.EntidadeId };
                            })
                            .ToList();

                        var incomingKeys = new HashSet<string>(incoming.Select(x => $"{x.Tipo}:{x.EntidadeId}"));
                        var existing = projeto.Gerentes.ToList();
                        var existingKeys = new HashSet<string>(existing.Select(e => $"{e.EntidadeGerente}:{e.EntidadeId}"));

                        // Remover gerentes que não estão mais na lista
                        foreach (var gerente in existing)
                        {
                            var key = $"{gerente.EntidadeGerente}:{gerente.EntidadeId}";
                            if (!incomingKeys.Contains(key))
                            {
                                _gerenteProjetoRepository.Excluir(gerente);
                                projeto.Gerentes.Remove(gerente);
                            }
                        }

                        // Adicionar novos gerentes que não existiam
                        foreach (var inc in incoming)
                        {
                            var key = $"{inc.Tipo}:{inc.EntidadeId}";
                            if (!existingKeys.Contains(key))
                            {
                                var novo = new GerenteProjeto
                                {
                                    EntidadeGerente = inc.Tipo,
                                    EntidadeId = inc.EntidadeId,
                                    Projeto = projeto
                                };

                                // Se o mapeamento possuir EmpresaId em GerenteProjeto, mantém coerência
                                // (este campo existe no fluxo de criação; manter por consistência)
                                try
                                {
                                    // dynamic para evitar quebra caso a propriedade não exista em algum build
                                    dynamic d = novo;
                                    d.EmpresaId = projeto.EmpresaId;
                                }
                                catch { /* ignora se não houver EmpresaId em GerenteProjeto */ }

                                _gerenteProjetoRepository.Salvar(novo);
                                projeto.Gerentes.Add(novo);
                            }
                        }
                    }

                    // Título/Descrição já mapeados no controller (AutoMapper)
                    _projetoRepository.Salvar(projeto);
                    transaction?.Commit();
                }
                catch (Exception ex)
                {
                    transaction?.Rollback();
                    throw new Exception("Erro ao salvar projeto.", ex);
                }
            }
        }

        private static bool TryParseTipoEntidade(string? valor, out TipoEntidade tipo)
        {
            tipo = default;
            if (string.IsNullOrWhiteSpace(valor))
                return false;

            // Tenta parse direto com ignoreCase
            if (Enum.TryParse(typeof(TipoEntidade), valor, true, out var parsed))
            {
                tipo = (TipoEntidade)parsed!;
                return true;
            }

            // Aliases comuns
            if (valor.Equals("GrupoPermissao", StringComparison.OrdinalIgnoreCase) ||
                valor.Equals("Grupo", StringComparison.OrdinalIgnoreCase))
            {
                tipo = TipoEntidade.GrupoPermissa;
                return true;
            }

            if (valor.Equals("Usuario", StringComparison.OrdinalIgnoreCase) ||
                valor.Equals("User", StringComparison.OrdinalIgnoreCase))
            {
                tipo = TipoEntidade.Usuario;
                return true;
            }

            return false;
        }

        public void Salvar(int empresaId, int usuarioId, Projeto projeto)
        {
            if (projeto == null)
                throw new FactoringException("Projeto não pode ser null");

            projeto.EmpresaId = empresaId;
            projeto.UsuarioCriacaoId = usuarioId;
            projeto.DataCriacao = DateTime.UtcNow;

            Coluna colunaDefault = new Coluna
            {
                Nome = "BackLog",
                IsPermiteAFazer = true,
                IsPermiteEmProgresso = true,
                IsPermiteConcluido = true,
                IsPermiteBloqueado = true,
                Ordem = 1,
                Projeto = projeto,
                EmpresaId = empresaId,
                UsuarioCriacaoId = usuarioId,
                DataCriacao = DateTime.UtcNow
            };

            if (projeto.Colunas != null && projeto.Colunas.Count > 0)
            {
                var nomesNormalizados = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

                foreach (var coluna in projeto.Colunas)
                {
                    if (string.IsNullOrEmpty(coluna.Nome))
                        throw new FactoringException("Nome da coluna não pode ser vazio ou null.");

                    if (!nomesNormalizados.Add(coluna.Nome.Trim()))
                        throw new FactoringException($"Nome da coluna '{coluna.Nome}' é duplicado.");

                    coluna.Ordem = coluna.Ordem + 1;
                    coluna.IsPermiteAFazer = true;
                    coluna.IsPermiteEmProgresso = true;
                    coluna.IsPermiteConcluido = true;
                    coluna.IsPermiteBloqueado = true;
                    coluna.Projeto = projeto;
                    coluna.EmpresaId = empresaId;
                    coluna.UsuarioCriacaoId = usuarioId;
                    coluna.DataCriacao = DateTime.UtcNow;
                }
            }

            projeto.Colunas.Add(colunaDefault);

            if (projeto.Gerentes != null && projeto.Gerentes.Count > 0)
            {
                foreach (var gerente in projeto.Gerentes)
                {
                    gerente.Projeto = projeto;
                    try
                    {
                        dynamic d = gerente;
                        d.EmpresaId = empresaId;
                    }
                    catch { /* ignora se não houver EmpresaId em GerenteProjeto */ }
                }
            }

            using (var transaction = _projetoRepository.Session.GetCurrentTransaction()?.IsActive == true ? null : _projetoRepository.Session.BeginTransaction())
            {
                try
                {
                    _projetoRepository.Salvar(projeto);

                    transaction.Commit();
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    throw new Exception("Erro ao salvar projeto.", ex);
                }
            }
        }

        public IList<Projeto> ObterProjetosDoUsuario(Usuario usuario, string? nomeProjeto, DateTime? dataInicio, DateTime? dataFinal)
        {
            if (usuario == null)
                throw new FactoringException("Usuário não pode ser null.");

            return _projetoRepository.ObterProjetosDoUsuario(usuario, nomeProjeto, dataInicio, dataFinal);
        }

        public IList<Projeto> GetProjetosForGerencia(Usuario usuario, int empresaId, string? buscarPor, DateTime? dataInicio = null, DateTime? dataFim = null, TipoDataProjeto? tipoDataProjeto = null, SituacaoProjeto? situacaoProjeto = null)
        {
            if (empresaId <= 0)
                throw new FactoringException("ID da empresa inválido.");

            var projetos = _projetoRepository.GetProjetosForGerencia(usuario, empresaId, buscarPor, dataInicio, dataFim, tipoDataProjeto, situacaoProjeto);


            return projetos;
        }

        public void Excluir(Projeto projeto, int usuarioId)
        {
            if (projeto == null)
                throw new FactoringException("Projeto não encontrado.");

            projeto.IsDeletado = true;
            projeto.UsuarioCriacaoId = usuarioId;

            using (var transaction = _projetoRepository.Session.GetCurrentTransaction()?.IsActive == true ? null : _projetoRepository.Session.BeginTransaction())
            {
                try
                {
                    _projetoRepository.Salvar(projeto);

                    transaction.Commit();
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    throw new Exception("Erro ao excluir projeto.", ex);
                }
            }
        }
    }
}