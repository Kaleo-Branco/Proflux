using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OrgaSys.Server.Core.Entidade.Sistema;
using OrgaSys.Server.Core.Infra;
using OrgaSys.Server.Model;
using OrgaSys.Server.Service.Sistema;

namespace OrgaSys.Server.Controllers.Sistema
{

    [ApiController]
    [Route("api/usuario")]
    //[Authorize]
    public class UsuarioController : BaseApiController
    {
        private readonly IUsuarioService _usuarioService;
        public UsuarioController(IUsuarioService usuarioService, ICurrentContextProvider contextProvider) : base(contextProvider)
        {
            _usuarioService = usuarioService;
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
