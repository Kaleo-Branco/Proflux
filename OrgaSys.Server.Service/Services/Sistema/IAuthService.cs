using OrgaSys.Server.Core.Model.Sistema;

namespace OrgaSys.Server.Service.Services.Sistema
{
    public interface IAuthService
    {
        void NovoAcessoSistema(NovoCadastroRequestModel novoCadastroRequestModel);
        void ForgotPassword(string email);
        void ResetPassword(string email, string novaSenha, string codigoVerificacao);
        void ChangePassword(string email, string senhaAtual, string novaSenha);
    }
}
