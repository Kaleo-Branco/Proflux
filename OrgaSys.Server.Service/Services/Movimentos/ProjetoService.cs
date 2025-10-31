using NHibernate;
using OrgaSys.Server.Core.Domain.ValueObject;
using OrgaSys.Server.Core.Entidade.Movimentos;
using OrgaSys.Server.Core.Entidade.Sistema;
using OrgaSys.Server.Core.Infra;
using OrgaSys.Server.Repository.Repositories.Movimentos;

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
                    gerente.EmpresaId = empresaId;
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