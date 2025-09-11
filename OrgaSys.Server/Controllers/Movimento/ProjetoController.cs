using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OrgaSys.Server.Core.Entidade.Movimentos;
using OrgaSys.Server.Core.Infra;
using OrgaSys.Server.Core.Model.Movimentos;
using OrgaSys.Server.Service.Services.Movimentos;

namespace OrgaSys.Server.Controllers.Movimento
{
    [ApiController]
    [Route("api/projeto")]
    [Authorize]
    public class ProjetoController : BaseApiController
    {
        private readonly ICurrentContextProvider _contextProvider;
        private readonly IAutoMapperToMapperMethods _mapper;
        private readonly IProjetoService _projetoService;

        public ProjetoController(ICurrentContextProvider contextProvider,
            IProjetoService projetoService,
            IAutoMapperToMapperMethods mapper
            ) : base(contextProvider)
        {
            _projetoService = projetoService;
            _contextProvider = contextProvider;
            _mapper = mapper;
        }

        [HttpGet]
        [Authorize]
        public IActionResult GetAll()
        {
            return Ok("ProjetoController::Get");
        }

        [HttpGet]
        [Route("{id}")]
        [Authorize]
        public IActionResult GetById(int id)
        {
            return Ok($"ProjetoController::GetById {id}");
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
