using OrgaSys.Server.Core.Domain.ValueObject;
using OrgaSys.Server.Core.Entidade.Sistema;
using OrgaSys.Server.Core.Infra;

namespace OrgaSys.Server.Repository.Repositories.Sistema
{
    public class PermissaoGrupoRepository : IPermissaoGrupoRepository
    {
        private readonly IPermissaoRepository _permissaoRepositorio;
        private readonly IGrupoRepository _grupoRepositorio;

        public PermissaoGrupoRepository(IPermissaoRepository permissaoRepositorio, IGrupoRepository grupoRepositorio)
        {
            _permissaoRepositorio = permissaoRepositorio;
            _grupoRepositorio = grupoRepositorio;
        }

        public void Salvar(IEnumerable<PermissaoGrupo> permissaoGrupos)
        {
            using (var session = SessionFactoryContainer.Current.GetByName("default").OpenSession())
            using (var transaction = session.BeginTransaction())
            {
                try
                {
                    session.SaveOrUpdate(permissaoGrupos);
                    transaction.Commit();
                }
                catch
                {
                    transaction.Rollback();
                    throw new FactoringException(KeyMessages.Permissao.PermissaoErroAoSalvarPermissoes);
                }
            }
        }

        public void Salvar(PermissaoGrupo permissaoGrupos)
        {
            using (var session = SessionFactoryContainer.Current.GetByName("default").OpenSession())
            using (var transaction = session.BeginTransaction())
            {
                try
                {
                    session.SaveOrUpdate(permissaoGrupos);
                    transaction.Commit();
                }
                catch
                {
                    transaction.Rollback();
                    throw new FactoringException(KeyMessages.Permissao.PermissaoErroAoSalvarPermissoes);
                }
            }
        }

        public void Excluir(IEnumerable<PermissaoGrupo> permissaoGrupos)
        {
            using (var session = SessionFactoryContainer.Current.GetByName("default").OpenSession())
            using (var transaction = session.BeginTransaction())
            {
                try
                {
                    session.Delete(permissaoGrupos);
                    transaction.Commit();
                }
                catch
                {
                    transaction.Rollback();
                    throw new FactoringException(KeyMessages.Permissao.PermissaoErroAoExcluirPermissoes);
                }
            }
        }

        public void AdicionarPermissoes(IList<PermissaoGrupo> permissoesGrupo, Dictionary<int, string> permissoesAdding, Empresa empresa, int grupoId)
        {
            using (var session = SessionFactoryContainer.Current.GetByName("default").OpenSession())
            using (var transaction = session.BeginTransaction())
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
                                session.Save(permiTipo);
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

                            session.Save(permiGrupoAdd);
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
