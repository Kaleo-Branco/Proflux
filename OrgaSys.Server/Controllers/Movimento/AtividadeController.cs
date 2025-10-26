using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NHibernate.Criterion;
using OrgaSys.Server.Core.Domain.ValueObject;
using OrgaSys.Server.Core.Entidade.Movimentos;
using OrgaSys.Server.Core.Infra;
using OrgaSys.Server.Core.Model.Movimentos;
using OrgaSys.Server.Service.Services.Movimentos;

namespace OrgaSys.Server.Controllers.Movimento
{
    [ApiController]
    [Route("api/atividade")]
    [Authorize]
    public class AtividadeController : BaseApiController
    {
        private readonly IAutoMapperToMapperMethods _mapper;
        private readonly IAtividadeService _atividadeService;
        private readonly IProjetoService _projetoService;

        public AtividadeController(ICurrentContextProvider contextProvider, IAutoMapperToMapperMethods mapper, IAtividadeService atividadeService, IProjetoService projetoService) : base(contextProvider)
        {
            _mapper = mapper;
            _atividadeService = atividadeService;
            _projetoService = projetoService;
        }

        [HttpGet]
        [Route("all")]
        [Authorize]
        public IActionResult GetAll()
        {
            throw new NotImplementedException();
        }

        [HttpGet]
        [Route("{id}")]
        [Authorize]
        public IActionResult GetById(int id)
        {
            throw new NotImplementedException();
        }

        [HttpGet]
        [Route("projeto/${projetoId}/list")]
        [Authorize]
        public IActionResult GetByProjetoId(int projetoId)
        {
            throw new NotImplementedException();
        }

        [HttpPost]
        [Authorize]
        public IActionResult Post([FromBody]AtividadeRequestModel atividadeRequestModel)
        {
            if (atividadeRequestModel == null)
                return BadRequest("Modelo inválido.");

            var projeto = _projetoService.ObterPorId(CurrentContext.CurrentEmpresaId, atividadeRequestModel.ProjetoId);

            if (projeto.Situacao == SituacaoProjeto.Pausado || projeto.Situacao == SituacaoProjeto.Cancelado)
                throw new Exception("Não é possível adicionar atividades a um projeto que não esteja em andamento.");

            var atividade = _mapper.ToMapper<Atividade>(atividadeRequestModel);

            _atividadeService.Salvar(CurrentContext.CurrentUsuarioId, atividade);

            return Ok(atividade.Id);
        }

        [HttpPut]
        [Authorize]
        public IActionResult Put()
        {
            throw new NotImplementedException();
        }
    }
}
