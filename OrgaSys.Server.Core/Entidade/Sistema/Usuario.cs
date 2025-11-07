using OrgaSys.Server.Core.Domain.ValueObject;
using OrgaSys.Server.Core.Entidade.Sistema;
using OrgaSys.Server.Core.Entidade.Utility;
using OrgaSys.Server.Core.Infra;

namespace OrgaSys.Server.Core.Entidade.Sistema
{
    public class Usuario : EntidadeBase<int>
    {
        public virtual string Nome { get; set; }
        public virtual string Apelido { get; set; }
        public virtual string Documento { get; set; }
        public virtual string? Funcao { get; set; }
        public virtual string Email { get; set; }
        public virtual IList<Grupo> Grupos { get; set; }
        public virtual DateTime? DataNascimento { get; set; }
        public virtual string? Telefone { get; set; }
        public virtual string? Celular { get; set; }
        public virtual string? Endereco { get; set; }
        public virtual string? Cep { get; set; }
        public virtual string? Numero { get; set; }
        public virtual string? Cidade { get; set; }
        public virtual string? Uf { get; set; }
        public virtual string? Bairro { get; set; }
        public virtual string? Observacao { get; set; }
        public virtual Empresa Empresa { get; set; }
        public virtual DateTime DataCadastro { get; set; }
        public virtual bool IsDeletado { get; set; }
        public virtual string Senha { get; set; }
        public virtual string SaltSenha { get; set; }
        public virtual int Versao { get; set; }
        public virtual bool IsAtivo { get; set; }
        public virtual bool IsSolicitarNovaSenha { get; set; }
        public virtual StatusUsuario Status { get; set; }
        public virtual bool IsAdmin { get; set; }
        public virtual int? CodigoConfirmacaoSenha { get; set; }
        public virtual DateTime? DataExpiracaoCodigoConfirmacaoSenha { get; set; }
        public virtual bool Aceite { get; set; }

        public virtual void ValidarDados()
        {
            if (string.IsNullOrWhiteSpace(Nome))
                throw new FactoringException("Nome do usuário é obrigatório.");
            if (Nome.Length < 3)
                throw new FactoringException("Nome do usuário deve conter no mínimo 3 caracteres.");
            if (Nome.Length > 255)
                throw new FactoringException("Nome do usuário deve conter no máximo 255 caracteres.");

            if (!string.IsNullOrWhiteSpace(Apelido) && Apelido.Length > 50)
                throw new FactoringException("Apelido do usuário deve conter no máximo 50 caracteres.");

            if (!string.IsNullOrWhiteSpace(Documento) && Documento.Length > 20)
                throw new FactoringException("Documento do usuário deve conter no máximo 20 caracteres.");

            if (!string.IsNullOrWhiteSpace(Funcao) && Funcao.Length > 70)
                throw new FactoringException("Função do usuário deve conter no máximo 70 caracteres.");

            if (string.IsNullOrWhiteSpace(Email))
                throw new FactoringException("E-mail do usuário é obrigatório.");
            if (Email.Length > 150)
                throw new FactoringException("E-mail do usuário deve conter no máximo 150 caracteres.");
            if (!Email.ValidaEmail())
                throw new FactoringException("E-mail do usuário inválido.");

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
                if (!Celular.ValidaCelular())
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
        }

        public virtual bool ValidarSenha()
        {
            if (string.IsNullOrWhiteSpace(this.Senha) || this.Senha.Length < 8)
                return false;

            bool temMaiuscula = false;
            bool temMinuscula = false;
            bool temNumero = false;

            foreach (char c in this.Senha)
            {
                if (char.IsUpper(c)) temMaiuscula = true;
                else if (char.IsLower(c)) temMinuscula = true;
                else if (char.IsDigit(c)) temNumero = true;

                if (temMaiuscula && temMinuscula && temNumero)
                    return true;
            }

            return false;
        }

        public virtual string GerarSenhaAleatoria(int tamanho = 12)
        {
            const string valid = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ1234567890!@#$%&*";
            var res = new char[tamanho];
            var uintBuffer = new byte[sizeof(uint)];
            using var rng = System.Security.Cryptography.RandomNumberGenerator.Create();
            for (int i = 0; i < tamanho; i++)
            {
                rng.GetBytes(uintBuffer);
                uint num = BitConverter.ToUInt32(uintBuffer, 0);
                res[i] = valid[(int)(num % (uint)valid.Length)];
            }
            return new string(res);
        }
    }
}
