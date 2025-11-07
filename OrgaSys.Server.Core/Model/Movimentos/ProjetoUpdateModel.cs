using OrgaSys.Server.Core.Model.Movimentos;

namespace OrgaSys.Server.Model.Movimentos.Projeto
{
    public class ProjetoUpdateModel
    {
        public string Titulo { get; set; }
        public string Descricao { get; set; }
        public IList<GerenteProjetoUpdateModel>? Gerentes { get; set; }
    }
}
