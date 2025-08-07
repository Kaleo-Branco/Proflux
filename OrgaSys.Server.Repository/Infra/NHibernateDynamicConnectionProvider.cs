using NHibernate.Connection;
using OrgaSys.Server.Core.Infra;
using System;
using System.Collections.Generic;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Configuration.Json;

namespace OrgaSys.Server.Repository.Infra
{
    public class NHibernateDynamicConnectionProvider : DriverConnectionProvider
    {
        private string? _sessionFactoryName;
        private readonly IConnectionStringResolver _connectionStringResolver;

        public NHibernateDynamicConnectionProvider(IConnectionStringResolver connectionStringResolver)
        {
            _connectionStringResolver = connectionStringResolver;
        }

        public override void Configure(IDictionary<string, string> settings)
        {
            _sessionFactoryName = settings[NHibernate.Cfg.Environment.SessionFactoryName];
            ConfigureDriver(settings);
        }

        protected override string ConnectionString
        {
            get
            {
                // Usa o resolver para obter a connection string correta
                return _connectionStringResolver.GetConnectionString(_sessionFactoryName ?? "default");
            }
        }
    }
}
