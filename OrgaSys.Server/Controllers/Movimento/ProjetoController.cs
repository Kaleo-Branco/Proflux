using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OrgaSys.Server.Core.Entidade.Movimentos;
using OrgaSys.Server.Core.Infra;
using OrgaSys.Server.Core.Model.Movimentos;
using OrgaSys.Server.Service.Services.Movimentos;
using OrgaSys.Server.Service.Sistema;

namespace OrgaSys.Server.Controllers.Movimento
{
    [ApiController]
    [Route("api/projeto")]
    [Authorize]
    public class ProjetoController : BaseApiController
    {
        private readonly IAutoMapperToMapperMethods _mapper;
        private readonly IProjetoService _projetoService;
        private readonly IUsuarioService _usuarioService;

        public ProjetoController(ICurrentContextProvider contextProvider, IProjetoService projetoService, IAutoMapperToMapperMethods mapper, IUsuarioService usuarioService) : base(contextProvider)
        {
            _projetoService = projetoService;
            _mapper = mapper;
            _usuarioService = usuarioService;
        }

        [HttpGet]
        [Route("all")]
        [Authorize]
        public IActionResult GetAll([FromHeader] ProjetoFilterModel model)
        {
            if (model == null)
                return BadRequest("Modelo inválido.");

            var empresaId = CurrentContext.CurrentEmpresaId;
            var projetos = _projetoService.ObterTodos(empresaId, model.NomeProjeto, model.SituacaoProjeto, model.DataInicio, model.DataFinal);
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

            return Ok(projetoModel);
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

        [HttpPut]
        [Route("{id}")]
        [Authorize]
        public IActionResult Put(int id, [FromBody] object projeto)
        {
            return Ok($"ProjetoController::Put {id}");
        }

        [HttpDelete]
        [Route("{id}")]
        public IActionResult Delete(int id) 
        {
            return Ok($"ProjetoController::Delete {id}");
        }
    }
}
