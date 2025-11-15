namespace OrgaSys.Server.Model.Sistema
{
    public class ConfiguracaoModel
    {
        public int Id { get; set; }
        public string Descricao { get; set; }
        public string TipoCampo { get; set; }
        public object? Valor { get; set; }
        public string TipoConfig { get; set; }
    }
}
