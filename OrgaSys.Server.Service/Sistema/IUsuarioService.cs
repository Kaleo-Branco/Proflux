using OrgaySys.Server.Core.Model.Authorization;

namespace OrgaSys.Server.Service.Sistema
{
    public interface IUsuarioService
    {
        LoginModel Login(string email, string password);
    }
}
