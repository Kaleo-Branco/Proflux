using OrgaSys.Server.Core.Model.Sistema;

namespace OrgaSys.Server.Core.Model.Gerencia
{
    public class UsuarioGerenciaModel
    {
        public UsuarioModel Usuario { get; set; }
        public int TotalProjetos { get; set; }
        public int TotalAtividades { get; set; }
        public int TotalAtividadesConcluidas { get; set; }
        public int TotalAtividadesAbertas { get; set; }
        public int TotalAtividadesEmAtraso { get; set; }
        public int TotalPontos { get; set; }
        public decimal MediaPontos { get; set; }
        public List<GraficoGerenciaModel> DistribuicaoStatusAtividades { get; set; }
    }
}
