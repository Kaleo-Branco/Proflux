using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OrgaSys.Server.Core.Domain.ValueObject;
using OrgaSys.Server.Core.Entidade.Movimentos;
using OrgaSys.Server.Core.Entidade.Sistema;
using OrgaSys.Server.Core.Infra;
using OrgaSys.Server.Core.Model.Movimentos;
using OrgaSys.Server.Model.Movimentos;
using OrgaSys.Server.Model.Movimentos.Projeto;
using OrgaSys.Server.Service.Services.Movimentos;
using OrgaSys.Server.Service.Services.Sistema;
using System;

namespace OrgaSys.Server.Controllers.Movimento
{
    [ApiController]
    [Route("api/projeto")]
    [Authorize]
    public class ProjetoController : BaseApiController
    {
        private readonly IAutoMapperToMapperMethods _mapper;
        private readonly IProjetoService _projetoService;
        private readonly IParticipanteProjetoService _participanteProjetoService;
        private readonly IUsuarioService _usuarioService;
        private readonly IAtividadeService _atividadeService;
        private readonly IGrupoService _grupoService;

        public ProjetoController(ICurrentContextProvider contextProvider, IProjetoService projetoService, IAutoMapperToMapperMethods mapper, IUsuarioService usuarioService, IAtividadeService atividadeService, IParticipanteProjetoService participanteProjetoService, IGrupoService grupoService) : base(contextProvider)
        {
            _projetoService = projetoService;
            _mapper = mapper;
            _usuarioService = usuarioService;
            _atividadeService = atividadeService;
            _participanteProjetoService = participanteProjetoService;
            _grupoService = grupoService;
        }

        [HttpGet]
        [Route("all")]
        [Authorize]
        public IActionResult GetAll([FromHeader] ProjetoFilterModel model)
        {
            if (model == null)
                return BadRequest("Modelo inválido.");

            var usuarioId = CurrentContext.CurrentUsuarioId;

            Usuario usuario = _usuarioService.GetById(usuarioId);

            var projetos = _projetoService.ObterTodos(CurrentContext.CurrentEmpresaId, usuario, model.NomeProjeto, model.SituacaoProjeto, model.DataInicio, model.DataFinal);
            var projetoModels = _mapper.ToMapper<List<ProjetoListModel>>(projetos);

            return Ok(projetoModels);
        }

        [HttpGet]
        [Route("{id}")]
        [Authorize]
        public IActionResult GetById(int id)
        {
            if (id <= 0)
                return BadRequest("ID inválido.");

            var projeto = _projetoService.ObterPorId(CurrentContext.CurrentEmpresaId, id);
            var projetoModel = _mapper.ToMapper<ProjetoModel>(projeto);

            // Popular nome do usuário responsável nas atividades, se houver
            if (projetoModel?.Atividades != null && projetoModel.Atividades.Count > 0)
            {
                var responsavelIds = projetoModel.Atividades
                    .Where(a => a.UsuarioResponsavelId.HasValue)
                    .Select(a => a.UsuarioResponsavelId!.Value)
                    .Distinct()
                    .ToList();

                var nomesPorId = new Dictionary<int, string>();

                foreach (var uid in responsavelIds)
                {
                    try
                    {
                        var usuario = _usuarioService.GetById(uid);
                        if (usuario != null)
                        {
                            nomesPorId[uid] = !string.IsNullOrWhiteSpace(usuario.Nome) ? usuario.Nome : (usuario.Apelido ?? "—");
                        }
                        else
                        {
                            nomesPorId[uid] = "—";
                        }
                    }
                    catch
                    {
                        nomesPorId[uid] = "—";
                    }
                }

                foreach (var at in projetoModel.Atividades)
                {
                    if (at.UsuarioResponsavelId.HasValue && nomesPorId.ContainsKey(at.UsuarioResponsavelId.Value))
                        at.UsuarioResponsavelNome = nomesPorId[at.UsuarioResponsavelId.Value];
                    else
                        at.UsuarioResponsavelNome = "—";
                }
            }

            //Popular nome dos gerentes do projeto ou nome do grupo dos gerentes do projeto, se houver
            if (projetoModel?.GerenteProjeto != null && projetoModel.GerenteProjeto.Count > 0)
            {
                foreach (var gerente in projetoModel.GerenteProjeto)
                {
                    if (gerente.EntidadeId > 0)
                    {
                        switch (gerente.EntidadeGerente)
                        {
                            case nameof(TipoEntidade.GrupoPermissa):
                                var grupo = _grupoService.GetGrupoById(gerente.EntidadeId);
                                gerente.NomeEntidadeGerente = grupo != null ? grupo.Nome : "—";
                                break;
                            case nameof(TipoEntidade.Usuario):
                                var usuario = _usuarioService.GetById(gerente.EntidadeId);
                                gerente.NomeEntidadeGerente = usuario != null ? (!string.IsNullOrWhiteSpace(usuario.Nome) ? usuario.Nome : (usuario.Apelido ?? "—")) : "—";
                                break;
                        }
                    }
                }
            }

            return Ok(projetoModel);
        }

        [HttpPut]
        [Authorize]
        [Route("{id}")]
        public IActionResult Put(int id, [FromBody] ProjetoUpdateModel model)
        {
            if (id <= 0 || model == null || !ModelState.IsValid)
                return BadRequest();

            var projeto = _projetoService.ObterPorId(CurrentContext.CurrentEmpresaId, id);

            if (projeto == null)
                return NotFound();

            _mapper.ToMapper(model, projeto);

            _projetoService.Salvar(projeto, model);

            return Ok(new { success = true });
        }

        [HttpPost]
        [Authorize]
        public IActionResult Post([FromBody] ProjetoRequestModel model)
        {
            if (model == null)
                return BadRequest("Modelo inválido.");

            var empresaId = CurrentContext.CurrentEmpresaId;
            var usuarioId = CurrentContext.CurrentUsuarioId;

            var projeto = _mapper.ToMapper<Projeto>(model);

            _projetoService.Salvar(empresaId, usuarioId, projeto);

            return Ok(new { success = true, id = projeto.Id });
        }

        [HttpDelete]
        [Route("{id}")]
        [Authorize]
        public IActionResult Delete(int id)
        {
            if (id <= 0)
                return BadRequest("ID inválido.");

            var projeto = _projetoService.ObterPorId(CurrentContext.CurrentEmpresaId, id);

            _projetoService.Excluir(projeto, CurrentContext.CurrentUsuarioId);

            return Ok(new { success = true });
        }

        [HttpGet]
        [Route("gerencia")]
        [Authorize]
        public IActionResult Gerencia([FromHeader] ProjetoGerenciaFilters projetoGerenciaFilters)
        {
            var usuario = _usuarioService.GetById(CurrentContext.CurrentUsuarioId);

            if (usuario == null)
                return NotFound();

            var projetos = _projetoService.GetProjetosForGerencia(usuario, CurrentContext.CurrentEmpresaId, projetoGerenciaFilters.BuscarPor, projetoGerenciaFilters.DataInicio, projetoGerenciaFilters.DataFim, projetoGerenciaFilters.TipoDataProjeto, projetoGerenciaFilters.SituacaoProjeto);

            var projetoModels = _mapper.ToMapper<List<ProjetoGerenciaModel>>(projetos);

            return Ok(projetoModels);
        }

        [HttpGet]
        [Route("gerencia/projeto/{projetoId}")]
        [Authorize]
        public IActionResult GetProjetoForGerenciaById(int projetoId, [FromHeader] ProjetoGerenciaFilters projetoGerenciaFilters)
        {
            if (projetoId <= 0)
                return BadRequest();

            var projeto = _projetoService.ObterPorId(CurrentContext.CurrentEmpresaId, projetoId);
            var projetoModel = _mapper.ToMapper<ProjetoModel>(projeto);

            var atividades = _atividadeService.ObterAtividades(CurrentContext.CurrentEmpresaId, projetoId, dataInicio: projetoGerenciaFilters.DataInicio, dataFinal: projetoGerenciaFilters.DataFim);

            int total = atividades.Count(a => !a.IsDeletado);
            int concluidas = atividades.Count(a => !a.IsDeletado && a.Situacao == SituacaoAtividade.Concluido);
            double progresso = total > 0 ? (double)concluidas / total * 100 : 0;

            var statusDistribuicao = atividades
                .Where(a => !a.IsDeletado)
                .GroupBy(a => a.Situacao)
                .Select(g => new { name = g.Key.GetDescription(), Quantidade = g.Count() })
                .ToList();

            var gerenciaProjeto = new
            {
                dadosGerais = new
                {
                    titulo = projeto.Titulo,
                    descricao = projeto.Descricao,
                    situacao = projeto.Situacao,
                    situacaoDescricao = projeto.Situacao.GetDescription(),
                    dataCriacao = projeto.DataCriacao.ToString("dd/MM/yyyy"),
                    somaPontuacao = projeto.SomaPontuacao,
                    qtdeGerentes = projeto.Gerentes?.Count(),
                    qtdeParticipantes = 2
                },
                progressoProjeto = new
                {
                    progresso = projetoModel.PorcentagemConcluido,
                    graficoProgresso = new
                    {
                        progressoPercentual = progresso,
                        totalAtividades = total,
                        atividadesConcluidas = concluidas,
                        distribuicaoStatus = statusDistribuicao
                    }
                }
            };

            return Ok(gerenciaProjeto);
        }

        [HttpGet]
        [Route("{projetoId}/atividades")]
        [Authorize]
        public IActionResult GetAtividades(int projetoId, [FromHeader] AtividadeFilterModel atividadeFilterModel)
        {
            if (projetoId <= 0)
                return BadRequest();

            var atividades = _atividadeService.ObterAtividades(CurrentContext.CurrentEmpresaId, projetoId, atividadeFilterModel.UsuarioResponsavelId, atividadeFilterModel.SituacaoAtividade,
                atividadeFilterModel.DataInicio, atividadeFilterModel.DataFim, atividadeFilterModel.TipoDataAtividade, atividadeFilterModel.IsMostrarApenasSemUsuario);

            var atividadeModels = _mapper.ToMapper<List<AtividadeModel>>(atividades);

            // Popular nome do usuário responsável nas atividades retornadas
            if (atividadeModels != null && atividadeModels.Count > 0)
            {
                var responsavelIds = atividadeModels
                    .Where(a => a.UsuarioResponsavelId.HasValue)
                    .Select(a => a.UsuarioResponsavelId!.Value)
                    .Distinct()
                    .ToList();

                var nomesPorId = new Dictionary<int, string>();

                foreach (var uid in responsavelIds)
                {
                    try
                    {
                        var usuario = _usuarioService.GetById(uid);
                        if (usuario != null)
                        {
                            nomesPorId[uid] = !string.IsNullOrWhiteSpace(usuario.Nome) ? usuario.Nome : (usuario.Apelido ?? "—");
                        }
                        else
                        {
                            nomesPorId[uid] = "—";
                        }
                    }
                    catch
                    {
                        nomesPorId[uid] = "—";
                    }
                }

                foreach (var at in atividadeModels)
                {
                    if (at.UsuarioResponsavelId.HasValue && nomesPorId.ContainsKey(at.UsuarioResponsavelId.Value))
                        at.UsuarioResponsavelNome = nomesPorId[at.UsuarioResponsavelId.Value];
                    else
                        at.UsuarioResponsavelNome = "—";
                }
            }

            return Ok(atividadeModels);
        }

        [HttpGet("usuario/{usuarioId}")]
        [Authorize]
        public IActionResult GetProjetosDoUsuario(int usuarioId, [FromQuery] string? nomeProjeto, [FromQuery] DateTime? dataInicio, [FromQuery] DateTime? dataFinal)
        {
            if (usuarioId <= 0)
                return BadRequest("ID do usuário inválido.");

            var usuario = _usuarioService.GetById(usuarioId);
            if (usuario == null)
                return NotFound("Usuário não encontrado.");

            var projetos = _projetoService.ObterProjetosDoUsuario(usuario, nomeProjeto, dataInicio, dataFinal);
            var projetoModels = _mapper.ToMapper<List<ProjetoListModel>>(projetos);

            return Ok(projetoModels);
        }

        [HttpPost]
        [Route("{projetoId}/participantes")]
        [Authorize]
        public IActionResult SalvarParticipantes(int projetoId, [FromBody] ParticipanteProjetoRequestModel participantesModel)
        {
            if (projetoId <= 0)
                return BadRequest("ID do projeto inválido.");

            if (participantesModel == null || participantesModel.Participantes == null)
                return BadRequest("Lista de participantes inválida.");

            var participantesAtuais = _participanteProjetoService.GetParticipanteProjeto(CurrentContext.CurrentEmpresaId, projetoId)
                                      ?? new List<ParticipanteProjeto>();

            var participantesRequisicao = _mapper.ToMapper<IList<ParticipanteProjeto>>(participantesModel.Participantes)
                                          ?? new List<ParticipanteProjeto>();

            // Normaliza EmpresaId e Projeto nas entidades mapeadas
            foreach (var p in participantesRequisicao)
            {
                p.EmpresaId = CurrentContext.CurrentEmpresaId;
                p.Projeto = new Projeto { Id = projetoId };
            }

            // Adiciona participantes que existem na requisição e não existem atualmente
            foreach (var p in participantesRequisicao)
            {
                var existe = participantesAtuais.Any(a =>
                    a.EntidadeId == p.EntidadeId &&
                    a.TipoEntidade == p.TipoEntidade);

                if (!existe)
                {
                    _participanteProjetoService.Salvar(CurrentContext.CurrentEmpresaId, projetoId, p);
                }
            }

            // Remove participantes que existem atualmente e não estão mais na requisição
            foreach (var atual in participantesAtuais)
            {
                var presenteNaRequisicao = participantesRequisicao.Any(r =>
                    r.EntidadeId == atual.EntidadeId &&
                    r.TipoEntidade == atual.TipoEntidade);

                if (!presenteNaRequisicao)
                {
                    var atividadesDoParticipante = _atividadeService.ObterAtividades(atual.EmpresaId, atual.Projeto.Id, atual.EntidadeId);

                    if (atividadesDoParticipante.Any())
                    {
                        string nomeEntidade = string.Empty;

                        switch (atual.TipoEntidade)
                        {
                            case TipoEntidade.GrupoPermissa:
                                nomeEntidade = _grupoService.GetGrupoById(atual.EntidadeId)?.Nome ?? "—";
                                throw new Exception($"Não é possível excluir o grupo '{nomeEntidade}' do projeto, pois existem atividades associadas aos usurios desse grupo.");
                            case TipoEntidade.Usuario:
                                nomeEntidade = _usuarioService.GetById(atual.EntidadeId)?.Nome ?? "—";
                                throw new Exception($"Não é possível excluir o usuário '{nomeEntidade}' do projeto, pois existem atividades associadas a ele.");
                        }

                        throw new Exception("Não é possível excluir o participante do projeto, pois existem atividades associadas a ele.");
                    }

                    _participanteProjetoService.Excluir(atual);
                }
            }

            return Ok(new { success = true });
        }
    }
}