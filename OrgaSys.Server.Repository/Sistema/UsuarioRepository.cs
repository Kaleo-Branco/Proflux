using OrgaySys.Server.Core.Entidade.Sistema;
using System;
using System.Linq;
using OrgaSys.Server.Repository.Infra;

namespace OrgaSys.Server.Repository.Sistema
{
    public class UsuarioRepository : IUsuarioRepository
    {
        private readonly ISessionFactoryProvider _sessionFactoryProvider;

        public UsuarioRepository(ISessionFactoryProvider sessionFactoryProvider)
        {
            _sessionFactoryProvider = sessionFactoryProvider;
        }

        public Usuario ValidaUsuarioEmailSenha(string email, string password)
        {
            using (var session = _sessionFactoryProvider.OpenSession("default"))
            {
                try
                {
                    var usuario = session.Query<Usuario>()
                                            .Where(u => u.Email == email && u.Senha == password)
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
