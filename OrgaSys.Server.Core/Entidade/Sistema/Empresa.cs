using OrgaySys.Server.Core.Entidade.Utility;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrgaySys.Server.Core.Entidade.Sistema
{
    public class Empresa : EntidadeBase<int>
    {
        public virtual string TipoPessoa { get; set; }
        public virtual string RazaoSocial { get; set; }
        public virtual string NomeFantasia { get; set; }
        public virtual string Documento { get; set; }
        public virtual string InscricaoEstadual { get; set; }
        public virtual DateTime? DataFundacao { get; set; }
        public virtual string EmailEmpresa { get; set; }
        public virtual string Telefone { get; set; }
        public virtual string Celular { get; set; }
        public virtual string Endereco { get; set; }
        public virtual string Cep { get; set; }
        public virtual string Numero { get; set; }
        public virtual string Cidade { get; set; }
        public virtual string Uf { get; set; }
        public virtual string Bairro { get; set; }
        public virtual string Observacao { get; set; }
        public virtual string TenantName { get; set; }
        public virtual int Versao { get; set; }
        public virtual bool IsAtivo { get; set; }
        public virtual DateTime DataCadastro { get; set; }
    }
}
