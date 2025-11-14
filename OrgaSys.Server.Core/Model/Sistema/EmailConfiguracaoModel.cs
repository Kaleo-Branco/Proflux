namespace OrgaSys.Server.Core.Model.Sistema
{
    public class EmailConfiguracaoModel
    {
        public string From { get; set; }
        public string SmtpServer { get; set; }
        public int SmtpPort { get; set; }
        public string SmtpUser { get; set; }
        public string SmtpPass { get; set; }
    }
}
