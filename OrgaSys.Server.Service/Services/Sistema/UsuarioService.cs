using Microsoft.Extensions.Configuration;
using NHibernate;
using OrgaSys.Server.Core.Domain.ValueObject;
using OrgaSys.Server.Core.Entidade.Movimentos;
using OrgaSys.Server.Core.Entidade.Sistema;
using OrgaSys.Server.Core.Infra;
using OrgaSys.Server.Core.Model.Authorization;
using OrgaSys.Server.Core.Model.Gerencia;
using OrgaSys.Server.Repository.Repositories.Movimentos;
using OrgaSys.Server.Repository.Repositories.Sistema;
using OrgaSys.Server.Service.Services.Movimentos;
using OrgaSys.Server.Service.Services.Sistema;
using System.Linq;
using OrgaSys.Server.Core.Model.Sistema;

namespace OrgaSys.Server.Service.Sistema
{
    public class UsuarioService : IUsuarioService
    {
        private readonly IUsuarioRepository _usuarioRepository;
        private readonly IEmpresaService _empresaService;
        private readonly IConfiguration _configuration;
        private readonly IEmailService _emailService;
        private readonly IGrupoRepository _grupoRepository;
        private readonly IGerenteProjetoRepository _gerenteProjetoRepository;
        private readonly IAtividadeRepository _atividadeRepository;
        private readonly IProjetoService _projetoService;
        private readonly IParticipanteProjetoService _participanteProjetoService;
        private readonly IAutoMapperToMapperMethods _mapper;

        public UsuarioService(IUsuarioRepository usuarioRepository, IEmpresaService empresaService, IConfiguration configuration, IEmailService emailService, IGrupoRepository grupoRepository, IGerenteProjetoRepository gerenteProjetoRepository, IAtividadeRepository atividadeRepository, IProjetoService projetoService, IParticipanteProjetoService participanteProjetoService, IAutoMapperToMapperMethods mapper)
        {
            _usuarioRepository = usuarioRepository;
            _empresaService = empresaService;
            _configuration = configuration;
            _emailService = emailService;
            _grupoRepository = grupoRepository;
            _gerenteProjetoRepository = gerenteProjetoRepository;
            _atividadeRepository = atividadeRepository;
            _projetoService = projetoService;
            _participanteProjetoService = participanteProjetoService;
            _mapper = mapper;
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
            string endereco, string cep, string numero, string cidade, string uf, string bairro, string observacao, DateTime? dataAniversario, IList<int> gruposIds)
        {
            var empresa = _empresaService.GetById(empredaId);

            if (empresa == null || !empresa.IsAtivo)
                throw new FactoringException("Empresa não encontrada.");

            if (gruposIds == null || !gruposIds.Any())
                throw new FactoringException("É necessário informar ao menos um grupo para o usuário.");

            var usuariosExistente = _usuarioRepository.GetUsuarioByEmail(email);

            if (usuariosExistente != null)
                throw new FactoringException("Já existe um usuário cadastrado com o email informado.");

            IList<Grupo> grupos = _grupoRepository.ObterGruposPorIds(gruposIds);

            if (grupos.Count != gruposIds.Count)
                throw new FactoringException("Um ou mais grupos informados não foram encontrados.");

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
                DataCadastro = DateTime.UtcNow,
                DataNascimento = dataAniversario.Value,
                Grupos = grupos
            };

            var senhaAleatoria = usuario.GerarSenhaAleatoria();
            var (hash, salt) = PasswordHasher.HashPassword(senhaAleatoria);
            usuario.Senha = hash;
            usuario.SaltSenha = salt;
            usuario.IsSolicitarNovaSenha = true;
            usuario.Status = StatusUsuario.Ativo;
            usuario.IsAtivo = true;

            _usuarioRepository.Salvar(usuario);

            _emailService.EnviarSenhaTemporaria(usuario.Email, senhaAleatoria);
        }

        public IList<Usuario> ObterTodosPorGrupoId(int grupoId, string? buscarPor = null)
        {
            if (grupoId == 0)
                throw new ArgumentException(KeyMessages.Utils.IdNãoInformado);

            return _usuarioRepository.ObterTodosPorGrupoId(grupoId, buscarPor);
        }

        public IList<Usuario> GetAllUsuarios(string? buscarPor, StatusUsuario? status, int empresaId)
        {
            if (empresaId <= 0)
                throw new ArgumentException(KeyMessages.Utils.IdNãoInformado);

            return _usuarioRepository.GetAllUsuarios(buscarPor, status, empresaId);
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

        public void Deletar(Usuario usuario)
        {
            if (usuario == null)
                throw new ArgumentException(KeyMessages.Usuario.UsuarioNaoInformado);

            using (var transaction = _usuarioRepository.Session.GetCurrentTransaction()?.IsActive == true ? null : _usuarioRepository.Session.BeginTransaction())
            {
                try
                {
                    usuario.IsDeletado = true;
                    usuario.IsAtivo = false;

                    _usuarioRepository.Session.Update(usuario);

                    transaction?.Commit();
                }catch (Exception ex)
                {
                    transaction?.Rollback();
                    throw new FactoringException(KeyMessages.Usuario.ErroAoDeletarUsuario, ex);
                }
            }
        }

        public void AtivarInativar(Usuario usuario)
        {
            if (usuario == null)
                throw new ArgumentException(KeyMessages.Usuario.UsuarioNaoInformado);

            if (usuario.IsDeletado)
                throw new FactoringException("Usuário está deletado, não é possível ativar/inativar.");

            using (var transaction = _usuarioRepository.Session.GetCurrentTransaction()?.IsActive == true ? null : _usuarioRepository.Session.BeginTransaction())
            {
                try
                {
                    usuario.IsAtivo = !usuario.IsAtivo;
                    usuario.Status = usuario.IsAtivo ? StatusUsuario.Ativo : StatusUsuario.Inativo;
                    _usuarioRepository.Session.Update(usuario);
                    transaction?.Commit();
                }
                catch (Exception ex)
                {
                    transaction?.Rollback();
                    throw new FactoringException(KeyMessages.Usuario.ErroAoAtivarInativarUsuario, ex);
                }
            }
        }

        public bool IsUsuarioGerenteGrupo(int usuarioId, int empresaId)
        {
            if (usuarioId <= 0)
                throw new ArgumentException(KeyMessages.Utils.IdNãoInformado);

            if (empresaId <= 0)
                throw new ArgumentException(KeyMessages.Utils.IdNãoInformado);

            bool isGerente = false;

            isGerente = _grupoRepository.IsUsuarioGerenteGrupo(usuarioId, empresaId);

            if (!isGerente)
            {
                isGerente = _gerenteProjetoRepository.IsUsuarioGerenteProjeto(usuarioId, empresaId);
            }

            return isGerente;
        }

        public IList<UsuarioProjetoGerenciaModel> GetUsuariosForGerencia(Usuario usuario, string? buscarPor, int empresaId, DateTime? dataInicio = null, DateTime? dataFim = null, TipoDataGerencia? tipoDataGerencia = null, bool isApenasGerenciados = false)
        {
            if (empresaId <= 0)
                throw new ArgumentException(KeyMessages.Utils.IdNãoInformado);

            if (usuario == null)
                throw new ArgumentException(KeyMessages.Usuario.UsuarioNaoInformado);

            IList<Usuario> usuarios = new List<Usuario>();
            
            //Pega os grupos que meu usuário é responsável
            var grupos = _grupoRepository.Session.QueryOver<Grupo>()
                            .Where(g => g.UsuarioResponsavelId == usuario.Id && g.Empresa.Id == empresaId && g.IsAtivo && !g.IsDeletado)
                            .List();

            var projetos = _projetoService.GetProjetosForGerencia(usuario, empresaId, null, dataInicio: dataInicio, dataFim: dataFim, tipoDataProjeto: TipoDataProjeto.DataCriacao);

            IList<int> projetosId = new List<int>();

            projetosId = projetos.Select(p => p.Id).ToList();

            foreach (var projetoId in projetosId)
            {
                var participantes = _participanteProjetoService.GetParticipanteProjeto(empresaId, projetoId);
                var usuariosParticipantes = participantes.Where(p => p.TipoEntidade == TipoEntidade.Usuario).ToList();
                if (usuariosParticipantes != null && usuariosParticipantes.Any())
                {
                    var usuariosDoProjeto = ObterPorIds(usuariosParticipantes.Select(u => u.EntidadeId).ToList());

                    if (usuariosDoProjeto != null && usuariosDoProjeto.Any())
                    {
                        foreach (var usu in usuariosDoProjeto)
                        {
                            if (usuarios.All(u => u.Id != usu.Id))
                                usuarios.Add(usu);
                        }
                    }
                }
            }

            if (grupos != null || grupos.Any())
            {
                foreach (var grupo in grupos)
                {
                    if (grupo.IsDeletado || !grupo.IsAtivo)
                        continue;

                    if (grupo.UsuarioResponsavelId == usuario.Id)
                    {
                        var usuariosDoGrupo = ObterTodosPorGrupoId(grupo.Id, buscarPor);

                        if (usuariosDoGrupo != null && usuariosDoGrupo.Any())
                        {
                            if (usuarios == null)
                                usuarios = new List<Usuario>();

                            foreach (var usu in usuariosDoGrupo)
                            {
                                if (usuarios.All(u => u.Id != usu.Id))
                                    usuarios.Add(usu);
                            }
                        }
                    }
                }
            }

            return usuarios.Select(u =>
            {
                var atividades = _atividadeRepository.ObterAtividades(empresaId, usuarioResponsavelId: u.Id, dataInicio: dataInicio, dataFinal: dataFim, tipoDataGerencia: tipoDataGerencia);
                var projetosParticipantes = _projetoService.ObterProjetosDoUsuario(u, null, null, null);

                return new UsuarioProjetoGerenciaModel
                {
                    Id = u.Id,
                    Nome = u.Nome,
                    Email = u.Email,
                    StatusDescription = u.Status.GetDescription(),
                    QtdeAtividadesAbertas = atividades.Where(a => a.Situacao == SituacaoAtividade.AFazer || a.Situacao == SituacaoAtividade.EmProgresso).Count(),
                    QtdeAtividadesConcluidas = atividades.Where(a => a.Situacao == SituacaoAtividade.Concluido).Count(),
                    QtdeAtividadesEmAtraso = atividades.Where(a => (a.Situacao == SituacaoAtividade.AFazer || a.Situacao == SituacaoAtividade.EmProgresso) && a.DataPrazo.HasValue && a.DataPrazo < DateTime.UtcNow).Count(),
                    QtdeProjetosAtivos = projetosParticipantes.Where(p => p.Situacao == SituacaoProjeto.EmAndamento).Count(),
                };
            }).ToList();
        }

        public UsuarioGerenciaModel GetUsuarioForGerenciaById(int usuarioId, int empresaId, DateTime? dataInicio, DateTime? dataFim, TipoDataGerencia? tipoDataGerencia, int? projetoId = null)
        {
            var usuario = _usuarioRepository.ObterPorId(usuarioId);
            if (usuario == null)
                return null;

            var atividades = _atividadeRepository.ObterAtividades(empresaId, projetoId: projetoId, usuarioResponsavelId: usuarioId, dataInicio: dataInicio, dataFinal: dataFim, tipoDataGerencia: tipoDataGerencia);
            var projetos = _projetoService.ObterProjetosDoUsuario(usuario, null, null, null);

            var totalPontos = atividades.Where(a => a.Situacao == SituacaoAtividade.Concluido).Sum(a => a.Pontuacao ?? 0);
            
            var mediaPontos = atividades.Any() 
                ? atividades.Where(a => a.Pontuacao.HasValue).Select(a => (decimal)a.Pontuacao.Value).DefaultIfEmpty(0m).Average()
                : 0;

            var distribuicaoStatus = atividades
                .GroupBy(a => a.Situacao)
                .Select(g => new GraficoGerenciaModel
                {
                    Name = g.Key.GetDescription(),
                    Quantidade = g.Count()
                }).ToList();

            var model = new UsuarioGerenciaModel
            {
                Usuario = _mapper.ToMapper<UsuarioModel>(usuario),
                TotalProjetos = projetos.Count,
                TotalAtividades = atividades.Count,
                TotalAtividadesConcluidas = atividades.Count(a => a.Situacao == SituacaoAtividade.Concluido),
                TotalAtividadesAbertas = atividades.Count(a => a.Situacao == SituacaoAtividade.AFazer || a.Situacao == SituacaoAtividade.EmProgresso),
                TotalAtividadesEmAtraso = atividades.Count(a => (a.Situacao == SituacaoAtividade.AFazer || a.Situacao == SituacaoAtividade.EmProgresso) && a.DataPrazo.HasValue && a.DataPrazo < DateTime.UtcNow),
                TotalPontos = totalPontos,
                MediaPontos = mediaPontos,
                DistribuicaoStatusAtividades = distribuicaoStatus
            };

            return model;
        }

        private bool IsSenhaValida(Usuario usuario, string senha)
        {
            if (usuario != null && PasswordHasher.VerifyPassword(senha, usuario.Senha, usuario.SaltSenha))
                return true;

            return false;
        }

        public IList<Usuario> GetUsuariosPorProjeto(int empresaId, int projetoId)
        {
            if (projetoId <= 0)
                throw new ArgumentException(KeyMessages.Utils.IdNãoInformado);

            var projeto = _projetoService.ObterPorId(empresaId, projetoId);

            if (projeto == null)
                throw new FactoringException("Projeto não encontrado.");

            var participantes = _participanteProjetoService.GetParticipanteProjeto(empresaId, projetoId);

            IList<Usuario> usuariosProjeto = new List<Usuario>();

            var usuarios = participantes.Where(p => p.TipoEntidade == TipoEntidade.Usuario).ToList();
            var grupos = participantes.Where(p => p.TipoEntidade == TipoEntidade.GrupoPermissa).ToList();

            var usuariosParticipantesLista = null as IList<Usuario>;

            if (usuarios != null && usuarios.Count > 0)
            {
                usuariosParticipantesLista = ObterPorIds(usuarios.Select(u => u.EntidadeId).ToList());
                if (usuariosParticipantesLista != null && usuariosParticipantesLista.Count > 0)
                {
                    foreach (var usuario in usuariosParticipantesLista)
                    {
                        if (usuariosProjeto.All(u => u.Id != usuario.Id))
                            usuariosProjeto.Add(usuario);
                    }
                }
            }

            if (grupos != null && grupos.Count > 0)
            {
                foreach (var grupoParticipante in grupos)
                {
                    var usuariosGrupo = ObterTodosPorGrupoId(grupoParticipante.EntidadeId);
                    if (usuariosGrupo != null && usuariosGrupo.Count > 0)
                    {
                        foreach (var usuario in usuariosGrupo)
                        {
                            if (usuariosProjeto.All(u => u.Id != usuario.Id))
                                usuariosProjeto.Add(usuario);
                        }
                    }
                }

            }

            return usuariosProjeto;
        }

        public IList<UsuarioProjetoGerencia> GetParticipantesProjetoGerencia(int empresaId, int projetoId, string? buscarPor, DateTime? dataInicio = null, DateTime? dataFim = null, TipoDataGerencia? tipoDataGerencia = null)
        {
            if (projetoId <= 0)
                throw new ArgumentException(KeyMessages.Utils.IdNãoInformado);

            var projeto = _projetoService.ObterPorId(empresaId, projetoId);

            if (projeto == null)
                throw new FactoringException("Projeto não encontrado.");

            var participantes = _participanteProjetoService.GetParticipanteProjeto(empresaId, projetoId);

            IList<Usuario> usuariosProjeto = GetUsuariosPorProjeto(empresaId, projetoId);

            // aplica filtro 'buscarPor' no nome ou documento do usuário (LIKE anywhere)
            if (!string.IsNullOrWhiteSpace(buscarPor))
            {
                var term = buscarPor.Trim().ToLowerInvariant();
                usuariosProjeto = usuariosProjeto
                    .Where(u =>
                        (!string.IsNullOrEmpty(u.Nome) && u.Nome.ToLowerInvariant().Contains(term)) ||
                        (!string.IsNullOrEmpty(u.Documento) && u.Documento.ToLowerInvariant().Contains(term))
                    ).ToList();
            }

            IList<UsuarioProjetoGerencia> usuarioProjetoGerencias = new List<UsuarioProjetoGerencia>();

            foreach (var usuario in usuariosProjeto)
            {
                // monta query inicial das atividades do projeto e filtra por responsável
                var atividadesQuery = (projeto.Atividades ?? Enumerable.Empty<Atividade>())
                                        .Where(a => a.UsuarioResponsavelId != null && a.UsuarioResponsavelId == usuario.Id);

                // se foi informado TipoDataGerencia, aplica filtro por intervalo nas atividades do usuário
                if (tipoDataGerencia.HasValue)
                {
                    // normalize dates (start inclusive, end inclusive end-of-day)
                    DateTime? start = dataInicio?.Date;
                    DateTime? end = dataFim?.Date;
                    if (end.HasValue)
                        end = end.Value.Date.AddDays(1).AddTicks(-1);

                    if (tipoDataGerencia.Value == TipoDataGerencia.DataCriacao)
                    {
                        if (start.HasValue)
                            atividadesQuery = atividadesQuery.Where(a => a.DataCriacao >= start.Value);
                        if (end.HasValue)
                            atividadesQuery = atividadesQuery.Where(a => a.DataCriacao <= end.Value);
                    }
                    else if (tipoDataGerencia.Value == TipoDataGerencia.DataPrazo)
                    {
                        if (start.HasValue)
                            atividadesQuery = atividadesQuery.Where(a => a.DataPrazo.HasValue && a.DataPrazo.Value >= start.Value);
                        if (end.HasValue)
                            atividadesQuery = atividadesQuery.Where(a => a.DataPrazo.HasValue && a.DataPrazo.Value <= end.Value);
                    }
                }

                var atividadesDoUsuario = atividadesQuery.ToList();

                // Total de pontos do usuário (soma de pontuacao para as atividades do usuário)
                var usuarioTotalPontosInt = atividadesDoUsuario
                                            .Where(a => a.Pontuacao.HasValue)
                                            .Sum(a => a.Pontuacao) ?? 0;

                // Total de pontos do projeto (soma de pontuacao para todas as atividades do projeto)
                var projetoTotalPontosInt = projeto.Atividades != null
                                            ? projeto.Atividades.Where(a => a.Pontuacao.HasValue).Sum(a => a.Pontuacao) ?? 0
                                            : 0;

                var totalPontosAtividadeConcluidas = projeto.Atividades != null 
                                                    ? projeto.Atividades.Where(a => a.Pontuacao.HasValue && a.UsuarioResponsavelId == usuario.Id && a.Situacao == SituacaoAtividade.Concluido).Sum(a => a.Pontuacao) 
                                                    ?? 0 : 0;

                // Média de pontos das atividades do usuário
                var mediaPontosUsuario = atividadesDoUsuario
                                            .Where(a => a.Pontuacao.HasValue)
                                            .Select(a => (decimal)a.Pontuacao!.Value)
                                            .DefaultIfEmpty(0m)
                                            .Average();

                // Percentual de pontos do projeto que este usuário é responsável
                var percentualPontosResponsavel = Math.Round(projetoTotalPontosInt > 0
                                            ? (decimal)totalPontosAtividadeConcluidas / (decimal)projetoTotalPontosInt * 100m
                                            : 0m);

                var usuarioProjetoGerencia = new UsuarioProjetoGerencia
                {
                    Id = usuario.Id,
                    Nome = usuario.Nome,
                    Email = usuario.Email,
                    StatusDescription = usuario.Status.GetDescription(),
                    QtdeAtividadesAbertas = atividadesDoUsuario.Count(a => a.Situacao == SituacaoAtividade.AFazer || a.Situacao == SituacaoAtividade.EmProgresso),
                    QtdeAtividadesConcluidas = atividadesDoUsuario.Count(a => a.Situacao == SituacaoAtividade.Concluido),
                    QtdeAtividadesEmAtraso = atividadesDoUsuario.Count(a => (a.Situacao == SituacaoAtividade.AFazer || a.Situacao == SituacaoAtividade.EmProgresso) && a.DataPrazo.HasValue && a.DataPrazo < DateTime.UtcNow),
                    MediaPontosProjeto = mediaPontosUsuario,
                    TotalPontosProjeto = usuarioTotalPontosInt,
                    PercentualResponsavelConclusaoProjeto = percentualPontosResponsavel
                };

                usuarioProjetoGerencias.Add(usuarioProjetoGerencia);
            }

            return usuarioProjetoGerencias;
        }
    }
}
