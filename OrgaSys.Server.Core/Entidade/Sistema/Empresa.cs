using OrgaSys.Server.Core.Domain.ValueObject;
using OrgaSys.Server.Core.Entidade.Utility;
using OrgaSys.Server.Core.Infra;

namespace OrgaSys.Server.Core.Entidade.Sistema
{
    public class Empresa : EntidadeBase<int>
    {
        public virtual TipoPessoa TipoPessoa { get; set; }
        public virtual TipoNaturezaJuricia? NaturezaJuridica { get; set; }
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
        public virtual bool IsDeletado { get; set; }
        public virtual bool IsAtivo { get; set; }
        public virtual DateTime DataCadastro { get; set; }

        public virtual void ValidarDados()
        {
            if (string.IsNullOrWhiteSpace(RazaoSocial))
                throw new FactoringException("Razão Social é obrigatória.");

            if (RazaoSocial.Length > 255)
                throw new FactoringException("Razão Social deve conter no máximo 255 caracteres.");

            if (string.IsNullOrWhiteSpace(NomeFantasia))
                throw new FactoringException("Nome Fantasia é obrigatório.");

            if (NomeFantasia.Length > 255)
                throw new FactoringException("Nome Fantasia deve conter no máximo 255 caracteres.");

            if (string.IsNullOrWhiteSpace(Documento))
                throw new FactoringException("Documento é obrigatório.");

            if (Documento.Length > 20)
                throw new FactoringException("Documento deve conter no máximo 20 caracteres.");

            if (!string.IsNullOrWhiteSpace(EmailEmpresa))
            {
                if (!EmailEmpresa.ValidaEmail())
                    throw new FactoringException("E-mail da empresa inválido.");
            }

            if (!string.IsNullOrWhiteSpace(Telefone))
            {
                if (Telefone.Length > 20)
                    throw new FactoringException("Telefone deve conter no máximo 20 caracteres.");

                if (!Telefone.ValidaTelefone())
                    throw new FactoringException("Telefone inválido.");
            }

            if (!string.IsNullOrWhiteSpace(Celular))
            {
                if (Celular.Length > 20)
                    throw new FactoringException("Celular deve conter no máximo 20 caracteres.");

                if (!Celular.ValidaTelefone())
                    throw new FactoringException("Celular inválido.");
            }

            if (!string.IsNullOrWhiteSpace(Endereco) && Endereco.Length > 255)
                throw new FactoringException("Endereço deve conter no máximo 255 caracteres.");

            if (!string.IsNullOrWhiteSpace(Cep) && Cep.Length > 10)
                throw new FactoringException("CEP deve conter no máximo 10 caracteres.");

            if (!string.IsNullOrWhiteSpace(Numero) && Numero.Length > 10)
                throw new FactoringException("Número deve conter no máximo 10 caracteres.");

            if (!string.IsNullOrWhiteSpace(Cidade) && Cidade.Length > 50)
                throw new FactoringException("Cidade deve conter no máximo 50 caracteres.");

            if (!string.IsNullOrWhiteSpace(Uf) && Uf.Length > 50)
                throw new FactoringException("UF deve conter no máximo 50 caracteres.");

            if (!string.IsNullOrWhiteSpace(Bairro) && Bairro.Length > 255)
                throw new FactoringException("Bairro deve conter no máximo 255 caracteres.");

            if (!string.IsNullOrWhiteSpace(TenantName) && TenantName.Length > 255)
                throw new FactoringException("TenantName deve conter no máximo 255 caracteres.");
        }

        public virtual void SetTenantName()
        {
            this.TenantName = $"tenant{this.Id:D4}";
        }
    }
}
