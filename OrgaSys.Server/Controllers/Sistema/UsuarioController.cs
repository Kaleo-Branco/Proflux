using OrgaSys.Server.Core.Entidade.Sistema;
using OrgaSys.Server.Core.Infra;
using OrgaSys.Server.Core.Model.Sistema;
using OrgaSys.Server.Model;
using OrgaSys.Server.Service.Sistema;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using OrgaSys.Server.Core.Model.Sistema.ComboBox;

namespace OrgaSys.Server.Controllers.Sistema
{

    [ApiController]
    [Route("api/usuario")]
    //[Authorize]
    public class UsuarioController : BaseApiController
    {
        private readonly IUsuarioService _usuarioService;
        private readonly IAutoMapperToMapperMethods _mapper;
        public UsuarioController(IUsuarioService usuarioService, ICurrentContextProvider contextProvider, IAutoMapperToMapperMethods mapper) : base(contextProvider)
        {
            _usuarioService = usuarioService;
            _mapper = mapper;
        }

        //[Authorize(Roles = "Admin")]
        //Custom Authorization Handlers para regras mais avançadas.
        [HttpGet("{usuarioId}")]
        public ActionResult<Usuario> GetById(int usuarioId)
        {
            if (usuarioId <= 0)
                return NotFound();

            return _usuarioService.GetById(usuarioId);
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
        [Authorize]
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
    }
}
