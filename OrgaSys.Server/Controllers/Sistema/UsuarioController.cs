using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OrgaSys.Server.Core.Entidade.Sistema;
using OrgaSys.Server.Core.Infra;
using OrgaSys.Server.Core.Model.Sistema;
using OrgaSys.Server.Core.Model.Sistema.ComboBox;
using OrgaSys.Server.Model;
using OrgaSys.Server.Model.Gerencia;
using OrgaSys.Server.Model.Sistema;
using OrgaSys.Server.Service.Services.Sistema;
using OrgaSys.Server.Service.Sistema;

namespace OrgaSys.Server.Controllers.Sistema
{

    [ApiController]
    [Route("api/usuario")]
    [Authorize]
    public class UsuarioController : BaseApiController
    {
        private readonly IUsuarioService _usuarioService;
        private readonly IAutoMapperToMapperMethods _mapper;
        private readonly IGrupoService _grupoService;
        public UsuarioController(IUsuarioService usuarioService, ICurrentContextProvider contextProvider, IAutoMapperToMapperMethods mapper, IGrupoService grupoService) : base(contextProvider)
        {
            _usuarioService = usuarioService;
            _mapper = mapper;
            _grupoService = grupoService;
        }

        [HttpGet]
        [Route("{usuarioId}")]
        public ActionResult<Usuario> GetById(int usuarioId)
        {
            if (usuarioId <= 0)
                return NotFound();

            var usuario = _usuarioService.GetById(usuarioId);

            var usuarioModel = _mapper.ToMapper<UsuarioModel>(usuario);

            return Ok(usuarioModel);
        }

        [HttpGet]
        [Route("all")]
        public IActionResult GetAll([FromHeader] UsuarioFilterModel usuarioFilterModel)
        {
            var usuarios = _usuarioService.GetAllUsuarios(usuarioFilterModel.BuscarPor, usuarioFilterModel.Status, CurrentContext.CurrentEmpresaId);

            var usuarioModel = _mapper.ToMapper<IList<UsuarioResponseModel>>(usuarios);

            return Ok(usuarioModel);
        }

        [HttpGet]
        [Route("list")]
        public IActionResult GetList()
        {
            var usuarios = _usuarioService.GetAllUsuarios(null, null, CurrentContext.CurrentEmpresaId);
            var usuarioModel = _mapper.ToMapper<IList<UsuarioCombobox>>(usuarios);

            return Ok(usuarioModel);
        }

        [HttpGet]
        [Route("projeto/{projetoId}/list")]
        public IActionResult GetParticipantesDoProjeto(int projetoId)
        {
            if (projetoId <= 0)
                return BadRequest();

            var usuarios = _usuarioService.GetUsuariosPorProjeto(CurrentContext.CurrentEmpresaId, projetoId);
            var usuarioModel = _mapper.ToMapper<IList<UsuarioCombobox>>(usuarios);

            return Ok(usuarioModel);
        }

        [HttpPost]
        public IActionResult CreateNew([FromBody] UsuarioUpdateRequest usuarioUpdateRequest)
        {
            if (usuarioUpdateRequest == null)
                return BadRequest();

            _usuarioService.CadastrarUsuario(CurrentContext.CurrentEmpresaId, usuarioUpdateRequest.Nome, usuarioUpdateRequest.Apelido, usuarioUpdateRequest.Documento, usuarioUpdateRequest.Funcao, usuarioUpdateRequest.Email, usuarioUpdateRequest.Telefone, usuarioUpdateRequest.Celular,
                usuarioUpdateRequest.Endereco, usuarioUpdateRequest.Cep, usuarioUpdateRequest.Numero, usuarioUpdateRequest.Cidade, usuarioUpdateRequest.Uf, usuarioUpdateRequest.Bairro, usuarioUpdateRequest.Observacao, usuarioUpdateRequest.DataNascimento, usuarioUpdateRequest.GrupoIds);

            return OkSuccess();
        }

        [HttpPut]
        [Route("{usuarioId}")]
        public IActionResult Update(int usuarioId, [FromBody] UsuarioUpdateRequest usuarioUpdateRequest)
        {
            if (usuarioUpdateRequest == null || usuarioId <= 0)
                return BadRequest();

            var usuario = _usuarioService.GetById(usuarioId);

            if (usuario == null)
                return NotFound();

            var listaGrupos = _grupoService.ObterPorIds(usuarioUpdateRequest.GrupoIds);

            if (listaGrupos == null || !listaGrupos.Any())
                return BadRequest("É obrigatório informar ao menos um grupo válido para o usuário.");

            usuario.Grupos = listaGrupos;

            _mapper.ToMapper(usuarioUpdateRequest, usuario);

            _usuarioService.Salvar(usuario);

            return Ok(new { success = true, id = usuario.Id });
        }

        [HttpDelete]
        [Route("{usuarioId}")]
        public IActionResult Delete(int usuarioId)
        {
            if (usuarioId <= 0)
                return BadRequest();

            var usuario = _usuarioService.GetById(usuarioId);

            if (usuario == null)
                return NotFound();

            _usuarioService.Deletar(usuario);

            return OkSuccess();
        }

        [HttpPost]
        [Route("ativar-inativar/{usuarioId}")]
        public IActionResult AtivarInativar(int usuarioId)
        {
            if (usuarioId <= 0)
                return BadRequest();

            var usuario = _usuarioService.GetById(usuarioId);

            if (usuario == null)
                return NotFound();

            _usuarioService.AtivarInativar(usuario);

            return OkSuccess();
        }

        [HttpGet]
        [Route("gerencia")]
        public IActionResult GetUsuariosForGerencia([FromHeader] GerenciFilterModel gerenciaFilterModel)
        {
            var usuario = _usuarioService.GetById(CurrentContext.CurrentUsuarioId);

            if (usuario == null)
                return NotFound();

            var usuarios = _usuarioService.GetUsuariosForGerencia(usuario, gerenciaFilterModel.BuscarPor, CurrentContext.CurrentEmpresaId, gerenciaFilterModel.DataInicio, gerenciaFilterModel.DataFim, gerenciaFilterModel.TipoDataGerencia, gerenciaFilterModel.IsApenasGerenciados);

            return Ok(usuarios);
        }

        [HttpGet]
        [Route("gerencia/{usuarioId}")]
        public IActionResult GetUsuarioForGerenciaById(int usuarioId, [FromHeader] GerenciFilterModel gerenciaFilterModel)
        {
            if (usuarioId <= 0)
                return BadRequest();

            var usuario = _usuarioService.GetUsuarioForGerenciaById(usuarioId, CurrentContext.CurrentEmpresaId, gerenciaFilterModel.DataInicio, gerenciaFilterModel.DataFim, gerenciaFilterModel.TipoDataGerencia, gerenciaFilterModel.ProjetoId);

            if (usuario == null)
                return NotFound();

            return Ok(usuario);
        }

        [HttpGet]
        [Route("gerencia/{projetoId}/participantes")]
        public IActionResult GetParticipantesProjetoGerencia(int projetoId, [FromHeader] GerenciFilterModel gerenciaFilterModel)
        {
            if (projetoId <= 0)
                return BadRequest();

            var usuariosProjetoGerencia = _usuarioService.GetParticipantesProjetoGerencia(CurrentContext.CurrentEmpresaId, projetoId, gerenciaFilterModel.BuscarPor, gerenciaFilterModel.DataInicio, gerenciaFilterModel.DataFim, gerenciaFilterModel.TipoDataGerencia);            

            return Ok(usuariosProjetoGerencia);
        }
    }
}
