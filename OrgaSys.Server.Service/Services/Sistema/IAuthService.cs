using OrgaSys.Server.Core.Model.Sistema;

namespace OrgaSys.Server.Service.Services.Sistema
{
    public interface IAuthService
    {
        void NovoAcessoSistema(NovoCadastroRequestModel novoCadastroRequestModel);
    }
}
