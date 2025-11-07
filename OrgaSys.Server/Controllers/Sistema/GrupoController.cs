using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OrgaSys.Server.Core.Domain.ValueObject;
using OrgaSys.Server.Core.Entidade.Sistema;
using OrgaSys.Server.Core.Infra;
using OrgaSys.Server.Core.Model.Sistema;
using OrgaSys.Server.Core.Model.Sistema.ComboBox;
using OrgaSys.Server.Infra;
using OrgaSys.Server.Model;
using OrgaSys.Server.Model.Sistema;
using OrgaSys.Server.Service.Services.Sistema;
using OrgaSys.Server.Service.Sistema;

namespace OrgaSys.Server.Controllers.Sistema
{
    [ApiController]
    [Route("api/grupo")]
    [Authorize]
    public class GrupoController : BaseApiController
    {
        private readonly IGrupoService _grupoService;
        private readonly IAutoMapperToMapperMethods _mapper;
        private readonly IEmpresaService _empresaService;
        private readonly IUsuarioService _usuarioService;
        public GrupoController(ICurrentContextProvider contextProvider, IGrupoService grupoService, IAutoMapperToMapperMethods mapper, IEmpresaService empresaService, IUsuarioService usuarioService) : base(contextProvider)
        {
            _grupoService = grupoService;
            _mapper = mapper;
            _empresaService = empresaService;
            _usuarioService = usuarioService;
        }

        [HttpGet]
        [Route("all")]
        public ActionResult GetAllGrupos()
        {
            var grupos = _grupoService.GetAllGrupos(CurrentContext.CurrentEmpresaId);

            var grupoModels = _mapper.ToMapper<List<GrupoModel>>(grupos);

            return Ok(grupoModels);
        }

        [HttpGet]
        [Route("list")]
        [Authorize]
        public IActionResult GetGruposList()
        {
            var grupos = _grupoService.GetAllGrupos(CurrentContext.CurrentEmpresaId);
            var grupoModels = _mapper.ToMapper<List<GrupoCombobox>>(grupos);
            return Ok(grupoModels);
        }

        [HttpGet]
        [Route("{id}")]
        public IActionResult GetGrupoById(int id)
        {
            if (id <= 0)
                return NotFound();

            var grupo = _grupoService.GetGrupoById(id);

            var grupoModel = _mapper.ToMapper<GrupoModel>(grupo);

            return Ok(grupoModel);
        }

        [HttpPost]
        [Route("create")]
        public IActionResult CreateGrupo([FromBody] GrupoRequest grupoModel)
        {
            if (grupoModel == null || !ModelState.IsValid)
                return BadRequest();

            var grupo = _mapper.ToMapper<Grupo>(grupoModel);
            var empresa = _empresaService.GetById(CurrentContext.CurrentEmpresaId);

            grupo.Empresa = empresa;

            _grupoService.Create(grupo);

            return Ok(new { success = true, id = grupo.Id });
        }

        [HttpPut]
        [Route("update")]
        public IActionResult UpdateGrupo([FromBody] GrupoRequest grupoModel)
        {
            if (grupoModel == null || !ModelState.IsValid)
                return BadRequest();

            var grupo = _grupoService.GetGrupoById(grupoModel.Id);

            if (grupo == null || !grupo.IsAtivo)
                return NotFound();

            _mapper.ToMapper(grupoModel, grupo);

            if (grupo.IsAtivo == false)
                throw new Exception(KeyMessages.Grupo.GrupoInativo);

            _grupoService.Update(grupo);

            return Ok(new { success = true, id = grupo.Id });
        }

        [HttpDelete]
        [Route("{id}")]
        public IActionResult DeleteGrupo(int id)
        {
            if (id <= 0)
                return NotFound();

            var grupo = _grupoService.GetGrupoById(id);

            if (grupo == null || !grupo.IsAtivo)
                return NotFound();

            grupo.IsAtivo = false;
            grupo.IsDeletado = true;
            grupo.DataDelecao = DateTime.UtcNow.ToUniversalTime();

            _grupoService.Update(grupo);

            return Ok(new { success = true, id = grupo.Id });
        }

        [HttpGet]
        [Route("{grupoId}/usuarios")]
        public IActionResult GetUsuariosByGrupoId(int grupoId)
        {
            if (grupoId == 0)
                return NotFound();

            var usuario = _usuarioService.ObterTodosPorGrupoId(grupoId);

            return Ok(_mapper.ToMapper<List<UsuarioModel>>(usuario));
        }

        [HttpPut]
        [Route("ativar_inativar/{id}")]
        public IActionResult AtivarInativarGrupo(int id)
        {
            if (id <= 0)
                return NotFound();

            var grupo = _grupoService.GetGrupoById(id);

            if (grupo == null)
                return NotFound();

            grupo.IsAtivo = !grupo.IsAtivo;

            _grupoService.Update(grupo);

            return Ok(new { success = true });
        }

        [HttpPut]
        [Route("vincular")]
        public IActionResult VincularUsuariosGrupo([FromBody] VincularUsuariosGrupoRequest request)
        {
            if (request == null || request.GrupoId <= 0)
                return BadRequest();

            var grupo = _grupoService.GetGrupoById(request.GrupoId);

            if (grupo == null || !grupo.IsAtivo)
                return NotFound();

            if (request.UsuarioIds == null || !request.UsuarioIds.Any())
                return BadRequest();

            var usuarioList = _usuarioService.ObterPorIds(request.UsuarioIds);

            _grupoService.VincularUsuariosAoGrupo(grupo, usuarioList);

            return Ok(new { success = true });
        }

        [HttpPut]
        [Route("desvincular")]
        public IActionResult DesvincularUsuariosGrupo(int grupoid, int usuarioId)
        {
            if (grupoid <= 0 || usuarioId <= 0)
                return BadRequest();

            var grupo = _grupoService.GetGrupoById(grupoid);

            if (grupo == null || !grupo.IsAtivo)
                return NotFound();

            var usuario = _usuarioService.GetById(usuarioId);

            if (usuario == null || usuario.IsDeletado)
                return NotFound();

            _grupoService.DesvincularUsuariosDoGrupo(grupo, usuario);

            return Ok(new { success = true });
        }
    }
}
