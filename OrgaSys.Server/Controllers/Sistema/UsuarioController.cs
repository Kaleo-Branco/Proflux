using Microsoft.AspNetCore.Mvc;
using OrgaSys.Server.Service.Sistema;
using OrgaySys.Server.Core.Entidade.Sistema;

namespace OrgaSys.Server.Controllers.Sistema
{

    [ApiController]
    [Route("[controller]")]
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
        public ActionResult<Usuario> Create([FromBody] Usuario usuario)
        {
            return BadRequest("Operação não implementada. Por favor, implemente o método Create no serviço IUsuarioService.");
            // return CreatedAtAction(nameof(GetById), new { usuarioId = novoUsuario.Id }, novoUsuario);
        }
    }
}
