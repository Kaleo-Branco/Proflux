using Microsoft.Extensions.Configuration;
using OrgaSys.Server.Core.Domain.ValueObject;
using OrgaSys.Server.Core.Entidade.Sistema;
using OrgaSys.Server.Core.Infra;
using OrgaSys.Server.Core.Model.Sistema;
using OrgaSys.Server.Repository.Repositories.Sistema;

namespace OrgaSys.Server.Service.Services.Sistema
{
    public class AuthService : IAuthService
    {
        private readonly IAuthRepository _authRepository;
        private readonly IEmpresaRepository _empresaRepository;
        private readonly IUsuarioRepository _usuarioRepository;
        private readonly IGrupoService _grupoService;
        private readonly IEmailService _emailService;
        private readonly IConfiguration _configuration;
        private readonly IConfiguracaoService _configuracaoService;
        public AuthService(IAuthRepository authRepository, IEmpresaRepository empresaRepository, IUsuarioRepository usuarioRepository, IGrupoService grupoService, IEmailService emailService, IConfiguration configuration, IConfiguracaoService configuracaoService)
        {
            _authRepository = authRepository;
            _empresaRepository = empresaRepository;
            _usuarioRepository = usuarioRepository;
            _grupoService = grupoService;
            _emailService = emailService;
            _configuration = configuration;
            _configuracaoService = configuracaoService;
        }

        public void NovoAcessoSistema(NovoCadastroRequestModel novoCadastroRequestModel)
        {
            Usuario usuario = new Usuario();
            Empresa empresa = new Empresa();

            // Mapear dados do modelo para a entidade Usuario
            usuario.Nome = novoCadastroRequestModel.Usuario.Nome;
            usuario.Apelido = novoCadastroRequestModel.Usuario.Apelido;
            usuario.Documento = novoCadastroRequestModel.Usuario.Documento;
            usuario.Funcao = novoCadastroRequestModel.Usuario.Funcao ?? string.Empty;
            usuario.Email = novoCadastroRequestModel.Usuario.Email;
            usuario.DataNascimento = DateTime.TryParse(novoCadastroRequestModel.Usuario.DataNascimento, out var dataNascimento) ? dataNascimento : DateTime.MinValue;
            usuario.Telefone = novoCadastroRequestModel.Usuario.Telefone ?? string.Empty;
            usuario.Celular = novoCadastroRequestModel.Usuario.Celular ?? string.Empty;
            usuario.Endereco = novoCadastroRequestModel.Usuario.Endereco ?? string.Empty;
            usuario.Cep = novoCadastroRequestModel.Usuario.Cep ?? string.Empty;
            usuario.Numero = novoCadastroRequestModel.Usuario.Numero ?? string.Empty;
            usuario.Cidade = novoCadastroRequestModel.Usuario.Cidade ?? string.Empty;
            usuario.Uf = novoCadastroRequestModel.Usuario.Uf ?? string.Empty;
            usuario.Bairro = novoCadastroRequestModel.Usuario.Bairro ?? string.Empty;
            usuario.Observacao = novoCadastroRequestModel.Usuario.Observacao ?? string.Empty;
            usuario.DataCadastro = DateTime.UtcNow;
            usuario.IsAtivo = true;
            usuario.IsDeletado = false;
            usuario.Status = StatusUsuario.Ativo;
            usuario.Senha = novoCadastroRequestModel.Usuario.Senha;
            usuario.Aceite = novoCadastroRequestModel.Usuario.Aceite;

            if (!usuario.Aceite)
                throw new ArgumentException("É necessário aceitar os termos de uso para prosseguir com o cadastro.");

            if (!usuario.ValidarSenha())
                throw new ArgumentException("A senha deve conter pelo menos 8 caracteres, incluindo uma letra maiúscula, uma minúscula e um número.");

            var (hash, salt) = PasswordHasher.HashPassword(usuario.Senha);

            usuario.Senha = hash;
            usuario.SaltSenha = salt;

            usuario.ValidarDados();

            if (novoCadastroRequestModel.Empresa != null)
            {
                // Mapear dados do modelo para a entidade Empresa
                empresa.TipoPessoa = Enum.TryParse<TipoPessoa>(novoCadastroRequestModel.Empresa.TipoPessoa, out var tipoPessoa) ? tipoPessoa : TipoPessoa.Fisica;
                empresa.NaturezaJuridica = Enum.TryParse<NaturezaJuridica>(novoCadastroRequestModel.Empresa.NaturezaJuridica, out var naturezaJuridica) ? naturezaJuridica : NaturezaJuridica.MEI;
                empresa.RazaoSocial = novoCadastroRequestModel.Empresa.RazaoSocial;
                empresa.NomeFantasia = novoCadastroRequestModel.Empresa.NomeFantasia ?? novoCadastroRequestModel.Empresa.RazaoSocial;
                empresa.Documento = novoCadastroRequestModel.Empresa.Documento;
                empresa.EmailEmpresa = novoCadastroRequestModel.Empresa.EmailEmpresa;
                empresa.DataFundacao = DateTime.TryParse(novoCadastroRequestModel.Empresa.DataFundacao, out var dataFundacao) ? dataFundacao : DateTime.MinValue;
                empresa.Telefone = novoCadastroRequestModel.Empresa.Telefone ?? string.Empty;
                empresa.Celular = novoCadastroRequestModel.Empresa.Celular ?? string.Empty;
                empresa.Endereco = novoCadastroRequestModel.Empresa.Endereco ?? string.Empty;
                empresa.Cep = novoCadastroRequestModel.Empresa.Cep ?? string.Empty;
                empresa.Numero = novoCadastroRequestModel.Empresa.Numero ?? string.Empty;
                empresa.Cidade = novoCadastroRequestModel.Empresa.Cidade ?? string.Empty;
                empresa.Uf = novoCadastroRequestModel.Empresa.Uf ?? string.Empty;
                empresa.Bairro = novoCadastroRequestModel.Empresa.Bairro ?? string.Empty;
                empresa.Observacao = novoCadastroRequestModel.Empresa.Observacao ?? string.Empty;
                empresa.DataCadastro = DateTime.UtcNow;
                empresa.IsAtivo = true;
                empresa.IsDeletado = false;
            }
            else
            {
                // Mapear dados do modelo para a entidade Empresa
                empresa.TipoPessoa = TipoPessoa.Fisica;
                empresa.NaturezaJuridica = null;
                empresa.RazaoSocial = novoCadastroRequestModel.Usuario.Nome;
                empresa.NomeFantasia = novoCadastroRequestModel.Usuario.Nome;
                empresa.Documento = novoCadastroRequestModel.Usuario.Documento;
                empresa.EmailEmpresa = novoCadastroRequestModel.Usuario.Email;
                empresa.DataFundacao = DateTime.TryParse(novoCadastroRequestModel.Usuario.DataNascimento, out var dataFundacao) ? dataFundacao : DateTime.MinValue;
                empresa.Telefone = novoCadastroRequestModel.Usuario.Telefone ?? string.Empty;
                empresa.Celular = novoCadastroRequestModel.Usuario.Celular ?? string.Empty;
                empresa.Endereco = novoCadastroRequestModel.Usuario.Endereco ?? string.Empty;
                empresa.Cep = novoCadastroRequestModel.Usuario.Cep ?? string.Empty;
                empresa.Numero = novoCadastroRequestModel.Usuario.Numero ?? string.Empty;
                empresa.Cidade = novoCadastroRequestModel.Usuario.Cidade ?? string.Empty;
                empresa.Uf = novoCadastroRequestModel.Usuario.Uf ?? string.Empty;
                empresa.Bairro = novoCadastroRequestModel.Usuario.Bairro ?? string.Empty;
                empresa.Observacao = novoCadastroRequestModel.Usuario.Observacao ?? string.Empty;
                empresa.DataCadastro = DateTime.UtcNow;
                empresa.IsAtivo = true;
                empresa.IsDeletado = false;
            }

            empresa.ValidarDados();

            var empresaIgual = _empresaRepository.GetEmpresaByDocumento(empresa.Documento);

            if (empresaIgual != null)
                throw new ArgumentException("Já existe uma empresa cadastrada com o mesmo documento.");

            var usuarioIgual = _usuarioRepository.GetUsuarioByEmail(usuario.Email);

            if (usuarioIgual != null)
                throw new ArgumentException("Já existe um usuário cadastrado com o mesmo email.");

            _authRepository.SalvarNovoCadastro(usuario, empresa);

            _authRepository.CreateTenantDatabase(empresa.TenantName);

            var tenantTemplate = _configuration.GetConnectionString("TenantConnection");

            if (string.IsNullOrWhiteSpace(tenantTemplate))
            {
                throw new InvalidOperationException("Tenant connection string template não configurada. Adicione ConnectionStrings:TenantTemplate em appsettings.");
            }

            var tenantConnectionString = tenantTemplate.Replace("{TenantDB}", empresa.TenantName);

            try
            {
                SessionFactoryCreator.BuildSessionFactory("tenant", tenantConnectionString);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Erro ao criar SessionFactory do tenant.", ex);
            }

            // Agora podemos usar serviços que consultam o DB do tenant (repositórios que usam SessionFactoryContainer["tenant"])
            // Executa a rotina que popula configurações iniciais no banco do tenant
            try
            {
                _configuracaoService.AdicionarConfigsBancoNovo(empresa.Id);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Erro ao inserir configurações iniciais no banco do tenant.", ex);
            }

            var grupo = new Grupo 
            { 
                Nome = "Administrador",
                IsGrupoSistema = true,
                Empresa = empresa,
            };

            _grupoService.Create(grupo);

            _grupoService.VincularUsuariosAoGrupo(grupo, new List<Usuario> { usuario });
        }

        public void ForgotPassword(string email)
        {
            if (string.IsNullOrEmpty(email))
                throw new FactoringException("O email não pode ser nulo ou vazio.", nameof(email));

            var usuario = _usuarioRepository.GetUsuarioByEmail(email);

            if (usuario == null || !usuario.IsAtivo || usuario.IsDeletado)
                return;

            EnviarCodigoConfirmacaoSenha(usuario);
        }

        public void ResetPassword(string email, string novaSenha, string codigoVerificacao)
        {
            if (string.IsNullOrEmpty(email))
                throw new FactoringException("O email não pode ser nulo ou vazio.", nameof(email));

            if (string.IsNullOrEmpty(novaSenha))
                throw new FactoringException("A nova senha não pode ser nula ou vazia.", nameof(novaSenha));

            if (string.IsNullOrEmpty(codigoVerificacao))
                throw new FactoringException("O código de verificação não pode ser nulo ou vazio.", nameof(codigoVerificacao));

            var usuario = _usuarioRepository.GetUsuarioByEmail(email);

            if (usuario == null || !usuario.IsAtivo || usuario.IsDeletado)
                throw new FactoringException("Usuário não encontrado ou inativo.");

            if (!int.TryParse(codigoVerificacao, out int codigo) || usuario.CodigoConfirmacaoSenha != codigo)
                throw new FactoringException("Código de verificação inválido.");

            if (usuario.DataExpiracaoCodigoConfirmacaoSenha == null || usuario.DataExpiracaoCodigoConfirmacaoSenha < DateTime.UtcNow)
                throw new FactoringException("O código de verificação expirou. Solicite um novo código.");

            if (!usuario.ValidarSenha())
                throw new ArgumentException("A senha deve conter pelo menos 8 caracteres, incluindo uma letra maiúscula, uma minúscula e um número.");

            var (hash, salt) = PasswordHasher.HashPassword(novaSenha);
            usuario.Senha = hash;
            usuario.SaltSenha = salt;

            // Limpar o código de confirmação e a data de expiração após a redefinição da senha
            usuario.CodigoConfirmacaoSenha = null;
            usuario.DataExpiracaoCodigoConfirmacaoSenha = null;

            _usuarioRepository.Salvar(usuario);
        }

        public void ChangePassword(string email, string senhaAtual, string novaSenha)
        {
            if (string.IsNullOrEmpty(email))
                throw new FactoringException("O email não pode ser nulo ou vazio.", nameof(email));

            if (string.IsNullOrEmpty(senhaAtual))
                throw new FactoringException("A senha atual não pode ser nula ou vazia.", nameof(senhaAtual));

            if (string.IsNullOrEmpty(novaSenha))
                throw new FactoringException("A nova senha não pode ser nula ou vazia.", nameof(novaSenha));

            var usuario = _usuarioRepository.GetUsuarioByEmail(email);

            if (usuario == null || !usuario.IsAtivo || usuario.IsDeletado)
                throw new FactoringException("Usuário não encontrado ou inativo.");

            if (!usuario.IsSolicitarNovaSenha)
                throw new FactoringException("O usuário não está autorizado a alterar a senha.");

            if (!PasswordHasher.VerifyPassword(senhaAtual, usuario.Senha, usuario.SaltSenha))
                throw new FactoringException("A senha atual está incorreta.");

            if (!usuario.ValidarSenha())
                throw new ArgumentException("A senha deve conter pelo menos 8 caracteres, incluindo uma letra maiúscula, uma minúscula e um número.");

            var (hash, salt) = PasswordHasher.HashPassword(novaSenha);
            usuario.Senha = hash;
            usuario.SaltSenha = salt;
            usuario.IsSolicitarNovaSenha = false;

            _usuarioRepository.Salvar(usuario);
        }

        private void EnviarCodigoConfirmacaoSenha(Usuario usuario)
        {
            var codigoConfirmacao = GerarCodigo6DigitosConfirmacaoSenha();

            usuario.CodigoConfirmacaoSenha = codigoConfirmacao;
            usuario.DataExpiracaoCodigoConfirmacaoSenha = DateTime.UtcNow.AddMinutes(15); // Código válido por 15 minutos

            _usuarioRepository.Salvar(usuario);

            _emailService.EnviarCodigoConfirmacaoSenha(usuario.Email, codigoConfirmacao);
        }

        private int GerarCodigo6DigitosConfirmacaoSenha()
        {
            // Gera um número aleatório entre 100000 e 999999 (6 dígitos)
            Random random = new Random();
            return random.Next(100000, 1000000);
        }
    }
}
