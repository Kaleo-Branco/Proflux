using OrgaSys.Server.Core.Infra;
using OrgaySys.Server.Core.Domain.ValueObject;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace OrgaSys.Server.Repository.Infra
{
    public class AplicacaoService : IAplicacaoService
    {
        private readonly ICacheManager _memoryCache;
        private readonly IUtils _utils;

        public AplicacaoService(ICacheManager memoryCache, IUtils utils)
        {
            _memoryCache = memoryCache;
            _utils = utils;
        }

        public string GetConnectionStringFormated(Database database, string databaseName, string serverId = null)
        {
            if (database == Database.Tenant && string.IsNullOrEmpty(serverId))
                throw new ArgumentOutOfRangeException(nameof(serverId), "O idServer deve ser passado quando for database Tenant.");

            string connectionStringSchema = null;
            string connStrName = database == Database.Default ? "DefaultConnection" : "TenantConnection";

            // Busca do appsettings.json via IUtils
            var connectionString = _utils.ObterAppSettings($"ConnectionStrings:{connStrName}");

            if (string.IsNullOrEmpty(connectionString))
                throw new NullReferenceException($"Connection String name '{connStrName}' não encontrada");

            connectionStringSchema = connectionString;

            if (database == Database.Tenant && !string.IsNullOrEmpty(serverId))
            {
                connectionStringSchema = connectionStringSchema.Replace("{TenantDB}", databaseName);
            }
            else
            {
                connectionStringSchema = connectionStringSchema.Replace("{databaseName}", databaseName);
            }

            return connectionStringSchema;
        }

        public string ConnectionStringDefault
        {
            get
            {
                return _memoryCache.Get<string>("DefaultConnectionString", 240, () =>
                {
                    var defaultDbName = _utils.ObterAppSettings(KeySistema.AppSettings.DefaultDbName);
                    var connectionString = GetConnectionStringFormated(Database.Default, defaultDbName);

                    return connectionString;
                });
            }
        }

        public Database GetTipoDataBase(string dataBaseName)
        {
            var isDatabaseTenant = Regex.IsMatch(dataBaseName, "[Tenant]+([0-9]{3,5})");

            return isDatabaseTenant ? Database.Tenant : Database.Default;
        }

        private static object _busyKeyListLock = new object();
        private static List<string> _busyList = new List<string>();
        public void IfNotBusy(string busyKey, Action actionIfNotBusy, Action actionIfBusy)
        {
            if (string.IsNullOrWhiteSpace(busyKey))
                throw new ArgumentNullException(nameof(busyKey));

            var isBusy = true;

            lock (_busyKeyListLock)
            {
                if (_busyList.SingleOrDefault(p => p == busyKey) == null)
                {
                    isBusy = false;

                    _busyList.Add(busyKey);
                }
            }

            if (isBusy)
            {
                actionIfBusy.Invoke();
            }
            else
            {
                try
                {
                    actionIfNotBusy.Invoke();
                }
                finally
                {
                    lock (_busyKeyListLock)
                    {
                        _busyList.RemoveAll(p => p == busyKey);
                    }
                }
            }
        }

        public void ThrowIfBusy<TException>(string busyKey, string exceptionMessage, Action actionIfNotBusy) where TException : Exception
        {
            IfNotBusy(busyKey, actionIfNotBusy, () => {
                throw (TException)Activator.CreateInstance(typeof(TException), exceptionMessage);
            });
        }
    }
}
