using Microsoft.Extensions.Configuration;
using OrgaSys.Server.Core.Infra;
using OrgaSys.Server.Repository.Repositories.Sistema;
using OrgaSys.Server.Service.Services.Sistema;
using OrgaySys.Server.Core.Entidade.Sistema;
using OrgaySys.Server.Core.Infra;
using OrgaySys.Server.Core.Model.Authorization;

namespace OrgaSys.Server.Service.Sistema
{
    public class UsuarioService : IUsuarioService
    {
        private readonly IUsuarioRepository _usuarioRepository;
        private readonly IEmpresaService _empresaService;
        private readonly IConfiguration _configuration;
        private readonly IEmailService _emailService;
        public UsuarioService(IUsuarioRepository usuarioRepository, IEmpresaService empresaService, IConfiguration configuration, IEmailService emailService)
        {
            _usuarioRepository = usuarioRepository;
            _empresaService = empresaService;
            _configuration = configuration;
            _emailService = emailService;
        }

        public Usuario GetById(int usuarioId)
        {
            return _usuarioRepository.ObterPorId(usuarioId);
        }

        public LoginModel Login(string email, string password)
        {
            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
                throw new ArgumentException("Email e senha devem ser informados.");

            Usuario usuario = _usuarioRepository.ValidaUsuarioEmailSenha(email, password);

            if (usuario == null)
                throw new UnauthorizedAccessException("Usuário ou senha inválidos.");

            var empresa = _empresaService.GetById(usuario.Empresa.Id);

            if (empresa == null)
                throw new UnauthorizedAccessException("Organização não encontrada.");

            var tenantName = empresa.TenantName;

            if (string.IsNullOrEmpty(tenantName))
                throw new FactoringException("Banco tenant não foi configurado para essa organização.");

            var tenantConnectionString = _configuration.GetConnectionString("TenantConnection")
                                                        .Replace("{TenantDB}", tenantName);

            if (string.IsNullOrEmpty(tenantConnectionString))
                throw new FactoringException("String de conexão do banco tenant não foi configurada.");

            return new LoginModel
            {
                Usuario = usuario,
                Empresa = empresa,
                ConnectionString = tenantConnectionString,
                TenantName = tenantName
            };
        }

        public void CadastrarUsuario(int empredaId, string nome, string apelido, string documento, string funcao, string email, string telefone, string celular,
            string endereco, string cep, string numero, string cidade, string uf, string bairro, string observacao, string senha, bool isNovoUsuarioDoSistema = false)
        {
            var empresa = _empresaService.GetById(empredaId);

            if (empresa == null || !empresa.IsAtivo)
                throw new ArgumentException("Empresa não encontrada.");

            Usuario usuario = new Usuario
            {
                Empresa = empresa,
                Nome = nome,
                Apelido = apelido,
                Documento = documento,
                Funcao = funcao,
                Email = email,
                Telefone = telefone,
                Celular = celular,
                Endereco = endereco,
                Cep = cep,
                Numero = numero,
                Cidade = cidade,
                Uf = uf,
                Bairro = bairro,
                Observacao = observacao,
                DataCadastro = DateTime.UtcNow
            };

            if (isNovoUsuarioDoSistema)
            {
                ValidarUsuario(usuario);

                if (!ValidarSenha(senha))
                    throw new ArgumentException("A senha deve conter pelo menos 8 caracteres, incluindo uma letra maiúscula, uma minúscula e um número.");

                var (hash, salt) = PasswordHasher.HashPassword(senha);

                usuario.Senha = hash;
                usuario.SaltSenha = salt;
                
            } else
            {
                var senhaAleatoria = GerarSenhaAleatoria();
                var (hash, salt) = PasswordHasher.HashPassword(senhaAleatoria);
                usuario.Senha = hash;
                usuario.SaltSenha = salt;
                usuario.IsSolicitarNovaSenha = true;


                _emailService.EnviarSenhaTemporaria(usuario.Email, senhaAleatoria);
            }

            _usuarioRepository.Salvar(usuario);
        }

        private bool ValidarSenha(string senha)
        {
            if (string.IsNullOrWhiteSpace(senha) || senha.Length < 8)
                return false;

            bool temMaiuscula = false;
            bool temMinuscula = false;
            bool temNumero = false;

            foreach (char c in senha)
            {
                if (char.IsUpper(c)) temMaiuscula = true;
                else if (char.IsLower(c)) temMinuscula = true;
                else if (char.IsDigit(c)) temNumero = true;

                if (temMaiuscula && temMinuscula && temNumero)
                    return true;
            }

            return false;
        }

        private void ValidarUsuario(Usuario usuario)
        {
            if (string.IsNullOrWhiteSpace(usuario.Nome))
                throw new ArgumentException("Nome do usuário é obrigatório.");

            if (string.IsNullOrWhiteSpace(usuario.Email))
                throw new ArgumentException("Email do usuário é obrigatório.");

            if (!string.IsNullOrWhiteSpace(usuario.Email))
                if (!usuario.Email.ValidaEmail())
                    throw new ArgumentException("E-mail inválido.");

            if (!string.IsNullOrWhiteSpace(usuario.Telefone))
                if (!usuario.Telefone.ValidaTelefone())
                    throw new ArgumentException("Telefone inválido.");

            if (!string.IsNullOrWhiteSpace(usuario.Celular))
                if (!usuario.Celular.ValidaCelular())
                    throw new ArgumentException("Celular inválido.");
        }

        private string GerarSenhaAleatoria(int tamanho = 12)
        {
            const string valid = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ1234567890!@#$%&*";
            var res = new char[tamanho];
            using (var rng = new System.Security.Cryptography.RNGCryptoServiceProvider())
            {
                var uintBuffer = new byte[sizeof(uint)];
                for (int i = 0; i < tamanho; i++)
                {
                    rng.GetBytes(uintBuffer);
                    uint num = BitConverter.ToUInt32(uintBuffer, 0);
                    res[i] = valid[(int)(num % (uint)valid.Length)];
                }
            }
            return new string(res);
        }
    }
}
