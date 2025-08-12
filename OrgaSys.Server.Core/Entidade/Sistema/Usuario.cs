using OrgaSys.Server.Core.Entidade.Sistema;
using OrgaySys.Server.Core.Entidade.Utility;

namespace OrgaySys.Server.Core.Entidade.Sistema
{
    public class Usuario : EntidadeBase<int>
    {
        public virtual string Nome { get; set; }
        public virtual string Apelido { get; set; }
        public virtual string Documento { get; set; }
        public virtual string Funcao { get; set; }
        public virtual string Email { get; set; }
        public virtual string Telefone { get; set; }
        public virtual string Celular { get; set; }
        public virtual string Endereco { get; set; }
        public virtual string Cep { get; set; }
        public virtual string Numero { get; set; }
        public virtual string Cidade { get; set; }
        public virtual string Uf { get; set; }
        public virtual string Bairro { get; set; }
        public virtual string Observacao { get; set; }
        public virtual Empresa Empresa { get; set; }
        public virtual DateTime DataCadastro { get; set; }
        public virtual bool IsDeletado { get; set; }
        public virtual string Senha { get; set; }
        public virtual string SaltSenha { get; set; }
        public virtual int Versao { get; set; }
        public virtual bool IsAtivo { get; set; }
        public virtual bool IsSolicitarNovaSenha { get; set; }
    }
}
