using Microsoft.Extensions.Configuration;
using OrgaSys.Server.Core.Entidade.Sistema;
using OrgaSys.Server.Core.Infra;
using OrgaSys.Server.Core.Model.Authorization;
using OrgaSys.Server.Repository.Repositories.Sistema;
using OrgaSys.Server.Service.Services.Sistema;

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

            Usuario usuario = _usuarioRepository.GetUsuarioByEmail(email);

            if (usuario == null)
                throw new UnauthorizedAccessException(KeyMessages.Usuario.EmailSenhaInvalidos);

            if (!IsSenhaValida(usuario, password))
                throw new UnauthorizedAccessException(KeyMessages.Usuario.EmailSenhaInvalidos);

            if (usuario.Grupos.Any())
            {
                if (usuario.Grupos.Any(g => g.IsDeletado && !g.IsAtivo))
                    throw new UnauthorizedAccessException();
            }
            else
                throw new UnauthorizedAccessException();

            var empresa = _empresaService.GetById(usuario.Empresa.Id);

            if (empresa == null)
                throw new UnauthorizedAccessException(KeyMessages.Empresa.EmpresaNaoEncontrada);

            if (empresa.IsDeletado || !empresa.IsAtivo)
                throw new UnauthorizedAccessException();

            var tenantName = empresa.TenantName;

            if (string.IsNullOrEmpty(tenantName))
                throw new FactoringException("Banco tenant não foi configurado para essa empresa.");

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
                usuario.Senha = senha;

                if (!usuario.ValidarSenha())
                    throw new ArgumentException("A senha deve conter pelo menos 8 caracteres, incluindo uma letra maiúscula, uma minúscula e um número.");

                var (hash, salt) = PasswordHasher.HashPassword(senha);

                usuario.Senha = hash;
                usuario.SaltSenha = salt;
                usuario.ValidarDados();

            } else
            {
                var senhaAleatoria = usuario.GerarSenhaAleatoria();
                var (hash, salt) = PasswordHasher.HashPassword(senhaAleatoria);
                usuario.Senha = hash;
                usuario.SaltSenha = salt;
                usuario.IsSolicitarNovaSenha = true;


                _emailService.EnviarSenhaTemporaria(usuario.Email, senhaAleatoria);
            }

            _usuarioRepository.Salvar(usuario);
        }

        public IList<Usuario> ObterTodosPorGrupoId(int grupoId)
        {
            if (grupoId == 0)
                throw new ArgumentException(KeyMessages.Utils.IdNãoInformado);

            return _usuarioRepository.ObterTodosPorGrupoId(grupoId);
        }

        public IList<Usuario> GetAllUsuarios(int empresaId)
        {
            if (empresaId <= 0)
                throw new ArgumentException(KeyMessages.Utils.IdNãoInformado);

            return _usuarioRepository.GetAllUsuarios(empresaId);
        }

        public IList<Usuario> ObterPorIds(IList<int> ids)
        {
            if (ids == null || !ids.Any())
                throw new ArgumentException(KeyMessages.Utils.IdNãoInformado);

            return _usuarioRepository.ObterPorIds(ids);
        }

        public void Salvar(Usuario usuario)
        {
            if (usuario == null)
                throw new ArgumentException(KeyMessages.Usuario.UsuarioNaoInformado);

            usuario.ValidarDados();

            _usuarioRepository.Salvar(usuario);
        }

        private bool IsSenhaValida(Usuario usuario, string senha)
        {
            if (usuario != null && PasswordHasher.VerifyPassword(senha, usuario.Senha, usuario.SaltSenha))
                return true;

            return false;
        }
    }
}
