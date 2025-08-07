using OrgaySys.Server.Core.Domain.ValueObject;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrgaSys.Server.Repository.Infra
{
    public interface IAplicacaoService
    {
        string ConnectionStringDefault { get; }
        /// <summary>
        /// Retorna a string de conexão formatada e pronta para utilização
        /// </summary>
        /// <param name="database">Utilize Default para retornar string do banco principal. Tenant para retornar string do banco cliente.</param>
        /// <param name="databaseName">O nome do banco de dados</param>
        /// <param name="serverId">Utilize no caso de ser banco Tenant</param>
        /// <returns></returns>
        string GetConnectionStringFormated(Database database, string databaseName, string serverId = null);
        Database GetTipoDataBase(string dataBaseName);
        void IfNotBusy(string busyKey, Action actionIfNotBusy, Action actionIfBusy);
        void ThrowIfBusy<TException>(string busyKey, string exceptionMessage, Action actionIfNotBusy) where TException : Exception;
    }
}
