namespace OrgaSys.Server.Repository.Infra
{
    public class NHibernateOptions
    {
        public string DefaultConnectionString { get; set; }
        public string TenantConnectionStringTemplate { get; set; }
        public string DefaultConfigFile { get; set; } = "App_Data/nhdefault.cfg.xml";
        public string TenantConfigFile { get; set; } = "App_Data/nhtenant.cfg.xml";
        public bool EnableSchemaUpdate { get; set; } = true;
        public bool EnableLogging { get; set; } = false;
    }
}