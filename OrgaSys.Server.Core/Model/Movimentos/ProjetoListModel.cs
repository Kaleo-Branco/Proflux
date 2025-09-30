using OrgaSys.Server.Core.Entidade.Utility;

namespace OrgaSys.Server.Core.Model.Movimentos
{
    public class ProjetoListModel : EntidadeBase<int>
    {
        public string NomeProjeto { get; set; }
        public string Descricao { get; set; }
        public IList<GerenteProjetoListModel>? GerentesProjeto { get; set; }
        public string Situacao { get; set; }
        public string SituacaoDescricao { get; set; }
        public int Progresso { get; set; }
    }
}
