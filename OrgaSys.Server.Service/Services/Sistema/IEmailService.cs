using OrgaSys.Server.Core.Entidade.Sistema;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrgaSys.Server.Service.Services.Sistema
{
    public interface IEmailService
    {
        Task EnviarSenhaTemporaria(string email, string senhaAleatoria);
        Task EnviarEmail(string destinatario, string assunto, string corpo, bool isHtml = false);
        Task EnviarCodigoConfirmacaoSenha(string email, int codigo);
        Task NotificarAtividadeConcluida(string email, string mensagem, int empresaId);
    }
}
