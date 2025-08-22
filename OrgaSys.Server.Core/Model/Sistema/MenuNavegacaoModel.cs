using OrgaSys.Server.Core.Domain.ValueObject;
using OrgaSys.Server.Core.Entidade.Sistema;
using OrgaSys.Server.Core.Infra;

namespace OrgaSys.Server.Core.Model.Sistema
{
    public class MenuNavegacaoModel
    {
        public int Id { get; set; }
        public string Codigo { get; set; }
        public string Descricao { get; set; }
        //public string ViewUrl { get; set; }
        //public string ViewUrlPai { get; set; }
        public string Icone { get; set; }
        public bool IsMenuRelatorio { get; set; }
        public int Ordem { get; set; }
        public IList<MenuNavegacaoModel> FilhosPermissao { get; set; }
        public TipoPermissao TipoPermissao { get; set; }
        public string TipoPermissaoDescription { get; set; }

        public MenuNavegacaoModel()
        {
        }

        public MenuNavegacaoModel(Permissao permissao, IEnumerable<Permissao> permissoes)
        {
            Id = permissao.Id;
            Codigo = permissao.Codigo;
            Descricao = permissao.Descricao;
            //ViewUrl = permissao.ViewUrl;
            //ViewUrlPai = permissao.PaiPermissao == null
            //    ? string.Empty
            //    : permissoes.FirstOrDefault(x => x.Id == permissao.PaiPermissao.Id)?.ViewUrl ?? string.Empty;
            //Icone = permissao.Icone;
            Ordem = permissao.Ordem;
            IsMenuRelatorio = permissao.TipoPermissao == TipoPermissao.Relatorio;
            FilhosPermissao = permissoes
                .Where(p => p.PaiPermissao != null && p.PaiPermissao.Id == permissao.Id)
                .Select(pf => new MenuNavegacaoModel(pf, permissoes))
                .ToList();
            TipoPermissaoDescription = permissao.TipoPermissao.GetDescription();
        }
    }
}
