using NHibernate;
using NHibernate.Transform;
using OrgaSys.Server.Core.Domain.ValueObject;
using OrgaSys.Server.Core.Entidade.Sistema;
using OrgaSys.Server.Core.Infra;
using OrgaSys.Server.Core.Model.Sistema;
using OrgaSys.Server.Repository.Repositories.Sistema;

namespace OrgaSys.Server.Service.Services.Sistema
{
    public class PermissaoService : IPermissaoService
    {
        private readonly IPermissaoRepository _permissaoRepositorio;
        private readonly IUsuarioRepository _usuarioRepositorio;
        private readonly IPermissaoGrupoRepository _permissaoGrupoRepositorio;
        private readonly IEmpresaRepository _empresaRepositorio;
        private readonly IGrupoRepository _grupoRepositorio;

        public PermissaoService(IPermissaoRepository permissaoRepositorio, IUsuarioRepository usuarioRepositorio, IPermissaoGrupoRepository permissaoGrupoRepositorio, IEmpresaRepository empresaRepositorio, IGrupoRepository grupoRepository)
        {
            _permissaoRepositorio = permissaoRepositorio;
            _usuarioRepositorio = usuarioRepositorio;
            _permissaoGrupoRepositorio = permissaoGrupoRepositorio;
            _empresaRepositorio = empresaRepositorio;
            _grupoRepositorio = grupoRepository;
        }

        public IList<Permissao> ObterMenuNavegacao(Usuario usuario, int idEmpresa)
        {
            var permissaoGrupoSubquery = _usuarioRepositorio.VerificaUsuarioPermissao(usuario, idEmpresa);

            var permissoes = _permissaoRepositorio.BuscaPermissaoMenu(permissaoGrupoSubquery, idEmpresa);

            // Exemplo: filtrar por códigos de permissão não acessíveis (se necessário) AINDA NAO IMPLEMENTADO
            // var codigosNaoAcessiveis = ObterCodigosPermissoesNaoAcessiveis(...);
            // foreach (var codigo in codigosNaoAcessiveis)
            //     query.And(Restrictions.Not(Restrictions.Like(Projections.Property<Permissao>(p => p.Codigo), codigo, MatchMode.Anywhere)));

            return permissoes;
        }

        public IList<Permissao> BuscaPermissaoDistinctPorUsuario(Usuario usuario, int idEmpresa)
        {
            var permissoes = _permissaoRepositorio.BuscaPermissaoDistinctPorUsuario(
                usuario.Id,
                idEmpresa,
                usuario.IsAdmin
            );

            return permissoes;
        }

        public void SalvarPermissoes(int idEmpresa, int grupoId, Dictionary<int, string> permissoesAdding)
        {
            using (var transaction = _permissaoGrupoRepositorio.Session.GetCurrentTransaction()?.IsActive ?? false ? null : _permissaoGrupoRepositorio.Session.BeginTransaction())
            {
                try
                {
                    var permissoesGrupo = _permissaoGrupoRepositorio.Session.QueryOver<PermissaoGrupo>()
                                                    .Fetch(SelectMode.Fetch, x => x.Permissao)
                                                    .Where(x => x.Empresa.Id == idEmpresa && x.Grupo.Id == grupoId)
                                                    .TransformUsing(Transformers.DistinctRootEntity)
                                                    .List();

                    //Faz processo de remoção das permissões
                    RemoverPermissoesExceto(permissoesGrupo, permissoesAdding);

                    //Faz processo de adição/alteração das permissões
                    AdicionaPermissoes(permissoesGrupo, permissoesAdding, idEmpresa, grupoId);

                    transaction?.Commit();
                }
                catch (Exception ex)
                {
                    transaction?.Rollback();
                    throw new FactoringException("Erro ao salvar permissões do grupo", ex);
                }
            }
        }

        public void AtribuiPermissoesAoGrupo(Grupo grupo, Empresa empresa)
        {
            var permissoes = _permissaoRepositorio.GetAllPermissoes();

            foreach (var permissao in permissoes)
            {
                var permissaoGrupo = new PermissaoGrupo()
                {
                    Permissao = permissao,
                    Empresa = empresa,
                    Grupo = grupo
                };

                _permissaoGrupoRepositorio.Salvar(permissaoGrupo);
            }
        }

        public IEnumerable<PermissaoSelectModel> ObterPermissoesPorGrupo(int empresaId, int grupoId)
        {
            if (empresaId <= 0 || grupoId <= 0)
                throw new FactoringException("Informe um Id válido.");

            return _permissaoRepositorio.ObterPermissoesPorGrupo(empresaId, grupoId);
        }

        public IEnumerable<Permissao> ObterTodasPermissoesPorEmpresa(int empresaId)
        {
            if (empresaId <= 0)
                throw new FactoringException("Informe um Id válido.");

            return _permissaoRepositorio.ObterTodasPermissoesPorEmpresa(empresaId);
        }

        private void RemoverPermissoesExceto(IList<PermissaoGrupo> permissoesGrupo, Dictionary<int, string> permissoesRemovingExceto)
        {
            if (permissoesGrupo.Any())
            {
                var idPermissoesUsuarioRemoving = permissoesGrupo.Select(x => x.Permissao.Id).Except(permissoesRemovingExceto.Select(x => x.Key)).ToList();

                if (idPermissoesUsuarioRemoving.Any())
                    _permissaoGrupoRepositorio.Excluir(permissoesGrupo.Where(pt => idPermissoesUsuarioRemoving.Contains(pt.Permissao.Id)));
            }
        }

        private void AdicionaPermissoes(IList<PermissaoGrupo> permissoesGrupo, Dictionary<int, string> permissoesAdding, int idEmpresa, int grupoId)
        {
            if (permissoesAdding.Any())
            {
                var empresa = _empresaRepositorio.ObterPorId(idEmpresa);

                using (var transaction = _permissaoGrupoRepositorio.Session.GetCurrentTransaction()?.IsActive == true ? null : _permissaoGrupoRepositorio.Session.BeginTransaction())
                {
                    try
                    {
                        foreach (var permiAdd in permissoesAdding)
                        {
                            var permiTipo = permissoesGrupo.FirstOrDefault(pt => pt.Permissao.Id == permiAdd.Key);

                            if (permiTipo != null)
                            {
                                //Se é uma permi de campo e se o valor foi alterado
                                if (permiTipo.Permissao.TipoPermissao == TipoPermissao.Campo && permiTipo.Valor != permiAdd.Value)
                                {
                                    permiTipo.Valor = permiAdd.Value;
                                    _permissaoGrupoRepositorio.Salvar(permiTipo);
                                }
                            }
                            else
                            {
                                //Adiciona nova permissão
                                var permissao = _permissaoRepositorio.ObterPorId(permiAdd.Key);
                                var permiGrupoAdd = new PermissaoGrupo
                                {
                                    Empresa = empresa,
                                    Grupo = _grupoRepositorio.ObterPorId(grupoId),
                                    Permissao = permissao,
                                    Valor = permiAdd.Value
                                };
                                _permissaoGrupoRepositorio.Salvar(permiGrupoAdd);
                            }
                        }
                        transaction?.Commit();
                    }
                    catch (Exception)
                    {
                        transaction?.Rollback();
                        throw;
                    }

                }
            }
        }
    }
}
