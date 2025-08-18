using OrgaSys.Server.Core.Domain.ValueObject;
using OrgaSys.Server.Core.Entidade.Sistema;
using OrgaSys.Server.Core.Infra;
using OrgaSys.Server.Repository.Repositories.Infra;
using static NHibernate.Engine.Query.CallableParser;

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

        //public Usuario ValidaUsuarioEmailSenha(string email, string senha)
        //{
        //    // Aqui você pode usar a Session já resolvida pelo provider
        //    return Session.Query<Usuario>()
        //        .FirstOrDefault(u => u.Email == email && u.Senha == senha);
        //}
    }
}
