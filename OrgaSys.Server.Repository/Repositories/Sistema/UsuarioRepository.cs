using OrgaySys.Server.Core.Entidade.Sistema;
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
                                            .Where(u => u.Email == email && u.Senha == senha)
                                            .FirstOrDefault();

                    return usuario;
                }
                catch (Exception ex)
                {
                    throw new Exception("Erro ao obter usuário", ex);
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
