namespace OrgaSys.Server.Core.Model.Movimentos
{
    public class ProjetoRequestModel
    {
        public string Titulo { get; set; }
        public string Descricao { get; set; }
        public string? Situacao { get; set; }
        public DateTime? DataCriacao { get; set; }
        public DateTime? DataConclusao { get; set; }
        public DateTime? DataInicio { get; set; }
        public IList<GerenteProjetoRequestModel>? Gerentes { get; set; }
        public IList<ColunaRequestModel>? Colunas { get; set; }
    }
}
