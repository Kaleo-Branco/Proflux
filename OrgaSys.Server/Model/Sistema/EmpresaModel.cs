using OrgaSys.Server.Core.Entidade.Sistema;
using OrgaSys.Server.Model.Sistema;

namespace OrgaSys.Server.Core.Model.Sistema
{
    public class EmpresaModel
    {
        public string TipoPessoa { get; set; }
        public string TipoPessoaDescription { get; set; }
        public string NaturezaJuridica { get; set; }
        public string NaturezaJuridicaDescription { get; set; }
        public string RazaoSocial { get; set; }
        public string NomeFantasia { get; set; }
        public string Documento { get; set; }
        public string InscricaoEstadual { get; set; }
        public string DataFundacao { get; set; }
        public string EmailEmpresa { get; set; }
        public string Telefone { get; set; }
        public string Celular { get; set; }
        public string Endereco { get; set; }
        public string Cep { get; set; }
        public string Numero { get; set; }
        public string Cidade { get; set; }
        public string Uf { get; set; }
        public string Bairro { get; set; }
        public string Observacao { get; set; }
        public IList<ConfiguracaoModel> Configuracoes { get; set; }
    }
}
