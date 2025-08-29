using OrgaSys.Server.Core.Domain.ValueObject;
using OrgaSys.Server.Core.Entidade.Sistema;
using OrgaSys.Server.Core.Model.Sistema;

namespace OrgaSys.Server.Model.Sistema
{
    public class PermissaoModel
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public string Icone { get; set; }
        public string Tipo { get; set; }
        public string TipoCampo { get; set; }
        public string Valor { get; set; }
        public bool Checked { get; set; }
        public IEnumerable<PermissaoModel> Filhos { get; set; }

        public PermissaoModel(Permissao permissao, IEnumerable<Permissao> permissoes, IEnumerable<PermissaoSelectModel> permissoesSelecionadas)
        {
            var permissaoSelecionada = permissoesSelecionadas.FirstOrDefault(x => x.IdPermissao == permissao.Id);

            Id = permissao.Id;
            Nome = permissao.Descricao;
            Checked = permissaoSelecionada != null;
            Valor = permissao.TipoPermissao == TipoPermissao.Campo ? permissaoSelecionada?.Valor : null;
            Filhos = permissoes
                        .Where(p => p.PaiPermissao != null && p.PaiPermissao.Id == permissao.Id)
                        .Select(perm => new PermissaoModel(perm, permissoes, permissoesSelecionadas));
        }
    }
}
