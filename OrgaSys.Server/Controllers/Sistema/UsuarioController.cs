using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OrgaSys.Server.Core.Entidade.Sistema;
using OrgaSys.Server.Core.Infra;
using OrgaSys.Server.Core.Model.Sistema;
using OrgaSys.Server.Core.Model.Sistema.ComboBox;
using OrgaSys.Server.Model;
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
        public UsuarioController(IUsuarioService usuarioService, ICurrentContextProvider contextProvider, IAutoMapperToMapperMethods mapper) : base(contextProvider)
        {
            _usuarioService = usuarioService;
            _mapper = mapper;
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
        public IActionResult GetAll()
        {
            var usuarios = _usuarioService.GetAllUsuarios(CurrentContext.CurrentEmpresaId);

            var usuarioModel = _mapper.ToMapper<IList<UsuarioResponseModel>>(usuarios);

            return Ok(usuarioModel);
        }

        [HttpGet]
        [Route("list")]
        public IActionResult GetList()
        {
            var usuarios = _usuarioService.GetAllUsuarios(CurrentContext.CurrentEmpresaId);
            var usuarioModel = _mapper.ToMapper<IList<UsuarioCombobox>>(usuarios);

            return Ok(usuarioModel);
        }

        [HttpPost]
        public IActionResult CreateNew([FromBody] UsuarioRequest usuarioRequest)
        {
            if (usuarioRequest == null)
                return BadRequest();

            _usuarioService.CadastrarUsuario(CurrentContext.CurrentEmpresaId, usuarioRequest.Nome, usuarioRequest.Apelido, usuarioRequest.Documento, usuarioRequest.Funcao, usuarioRequest.Email, usuarioRequest.Telefone, usuarioRequest.Celular,
                usuarioRequest.Endereco, usuarioRequest.Cep, usuarioRequest.Numero, usuarioRequest.Cidade, usuarioRequest.Uf, usuarioRequest.Bairro, usuarioRequest.Observacao, usuarioRequest.Senha, false);

            return OkSuccess();
        }

        [HttpPut]
        [Route("{usuarioId}")]
        public IActionResult Update(int usuarioId, [FromBody] UsuarioUpdateRequest usuarioUpdateRequest)
        {
            if (usuarioUpdateRequest == null)
                return BadRequest();

            if (CurrentContext.CurrentUsuarioId != usuarioId)
                return BadRequest();

            var usuario = _usuarioService.GetById(usuarioId);

            if (usuario == null)
                return NotFound();

            _mapper.ToMapper(usuarioUpdateRequest, usuario);

            _usuarioService.Salvar(usuario);

            return Ok(new { success = true, id = usuario.Id });
        }
    }
}
