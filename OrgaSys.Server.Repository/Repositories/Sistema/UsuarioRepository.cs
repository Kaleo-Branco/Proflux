using FluentNHibernate.Data;
using NHibernate.Criterion;
using OrgaSys.Server.Core.Entidade.Sistema;
using OrgaSys.Server.Core.Infra;
using OrgaSys.Server.Repository.Repositories.Infra;

namespace OrgaSys.Server.Repository.Repositories.Sistema
{
    public class UsuarioRepository : NHibernateRepositorio<Usuario>, IUsuarioRepository
    {
        public UsuarioRepository(ISessionProvider sessionProvider) : base(sessionProvider) { }

        public Usuario ValidaUsuarioEmailSenha(string email, string senha)
        {
            using (var session = SessionFactoryContainer.Current.GetByName("default").OpenSession())
            {
                try
                {
                    var usuario = session.Query<Usuario>()
                                         .FirstOrDefault(u => u.Email == email && u.Empresa != null && u.Empresa.IsAtivo);

                    if (usuario != null && PasswordHasher.VerifyPassword(senha, usuario.Senha, usuario.SaltSenha))
                        return usuario;

                    return usuario;
                }
                catch (Exception ex)
                {
                    throw new Exception("Erro ao obter usuário", ex);
                }
            }
        }

        public void Salvar(Usuario usuario)
        {
            using (var session = SessionFactoryContainer.Current.GetByName("default").OpenSession())
            using (var transaction = session.BeginTransaction())
            {
                try
                {
                    session.Save(usuario);
                    transaction.Commit();
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    throw new Exception("Erro ao salvar usuário", ex);
                }
            }
        }

        public Usuario GetUsuarioByEmail(string email)
        {
            using (var session = SessionFactoryContainer.Current.GetByName("default").OpenSession())
            {
                try
                {
                    var usuario = session.Query<Usuario>()
                                         .FirstOrDefault(u => u.Email == email);

                    return usuario;
                }
                catch (Exception ex)
                {
                    throw new Exception("Erro ao obter usuário", ex);
                }
            }
        }

        public IList<Usuario> ObterTodosPorGrupoId(int grupoId)
        {
            using (var session = SessionFactoryContainer.Current.GetByName("default").OpenSession())
            {
                try
                {
                    Grupo grupoAlias = null;

                    var query = session.QueryOver<Usuario>()
                        .JoinAlias(x => x.Grupos, () => grupoAlias)
                        .Where(() => grupoAlias.Id == grupoId);

                    return query.List<Usuario>();

                }
                catch (Exception ex)
                {
                    throw new Exception(KeyMessages.Usuario.ErroObterUsuario);
                }
            }
        }

        public DetachedCriteria VerificaUsuarioPermissao(Usuario usuario, int idEmpresa)
        {
            Permissao permissaoAlias = null;
            Grupo grupoAlias = null;
            PermissaoGrupo permissaoGrupoAlias = null;

            using (var session = SessionFactoryContainer.Current.GetByName("default").OpenSession())
            {
                try
                {
                    // Subquery: verifica se o usuário tem permissão via grupo
                    var permissaoGrupoSubquery = QueryOver.Of<Usuario>()
                    .JoinAlias(x => x.Grupos, () => grupoAlias)
                    .JoinAlias(() => grupoAlias.Permissoes, () => permissaoGrupoAlias)
                    .Where(() => permissaoGrupoAlias.Permissao.Id == permissaoAlias.Id)
                    .And(u => u.Id == usuario.Id)
                    .And(u => permissaoGrupoAlias.Empresa.Id == idEmpresa)
                    .SelectList(list => 
                        list.Select(Projections.Property(() => permissaoGrupoAlias.Permissao.Id))
                    )
                    .DetachedCriteria;

                    return permissaoGrupoSubquery;
                }
                catch (Exception ex)
                {
                    throw new Exception("Erro ao verificar permissão do usuário", ex);
                }
            }
        }

        public Usuario GetById(int id, bool isProxy = true)
        {
            using (var session = SessionFactoryContainer.Current.GetByName("default").OpenSession())
            {
                try
                {
                    return isProxy
                        ? session.Load<Usuario>(id)
                        : session.Get<Usuario>(id);
                }
                catch (Exception ex)
                {
                    throw new Exception("Erro ao obter usuário por ID", ex);
                }
            }
        }

        public IList<Usuario> GetAllUsuarios(int empresaId)
        {
            using (var session = SessionFactoryContainer.Current.GetByName("default").OpenSession())
            {
                try
                {
                    return session.Query<Usuario>()
                                  .Where(u => u.Empresa.Id == empresaId && u.IsAtivo)
                                  .ToList();
                }
                catch (Exception ex)
                {
                    throw new Exception("Erro ao obter todos os usuários", ex);
                }
            }
        }

        //public Usuario ValidaUsuarioEmailSenha(string email, string senha)
        //{
        //    // Aqui você pode usar a Session já resolvida pelo provider
        //    return Session.Query<Usuario>()
        //        .FirstOrDefault(u => u.Email == email && u.Senha == senha);
        //}
    }
}
