using OrgaSys.Server.Core.Domain.ValueObject;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrgaSys.Server.Core.Model.Sistema
{
    public class EmpresaRequestModel
    {
        public TipoPessoa TipoPessoa { get; set; }
        public TipoNaturezaJuricia? NaturezaJuridica { get; set; }
        public string RazaoSocial { get; set; }
        public string NomeFantasia { get; set; }
        public string Documento { get; set; }
        public string InscricaoEstadual { get; set; }
        public DateTime? DataFundacao { get; set; }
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
    }
}
