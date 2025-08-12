using OrgaySys.Server.Core.Entidade.Sistema;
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
    }
}
