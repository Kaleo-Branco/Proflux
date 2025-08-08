using OrgaySys.Server.Core.Entidade.Sistema;
using System;
using System.Linq;
using OrgaSys.Server.Core.Infra;

namespace OrgaSys.Server.Repository.Repositories.Sistema
{
    public class UsuarioRepository : IUsuarioRepository
    {
        public UsuarioRepository() { }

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
    }
}
