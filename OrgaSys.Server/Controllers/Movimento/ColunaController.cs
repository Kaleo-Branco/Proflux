using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using OrgaSys.Server.Core.Infra;
using OrgaSys.Server.Service.Services.Movimentos;

namespace OrgaSys.Server.Controllers.Movimento
{
    [ApiController]
    [Route("api/coluna")]
    [Authorize]
    public class ColunaController : BaseApiController
    {
        private readonly ICurrentContextProvider _contextProvider;
        private readonly IAutoMapperToMapperMethods _mapper;
        private readonly IColunaService _colunaService;

        public ColunaController(
            ICurrentContextProvider contextProvider,
            IAutoMapperToMapperMethods mapper,
            IColunaService colunaService
            ) : base(contextProvider)
        {
            _colunaService = colunaService;
            _contextProvider = contextProvider;
            _mapper = mapper;
        }

        [HttpGet]
        [Authorize]
        public IActionResult GetAll()
        {
            return Ok("ColunaController::Get");
        }

        [HttpGet]
        [Route("{id}")]
        [Authorize]
        public IActionResult GetById(int id)
        {
            return Ok($"ColunaController::GetById {id}");
        }

        [HttpPost]
        [Authorize]
        public IActionResult Post([FromBody] object coluna)
        {
            return Ok("ColunaController::Post");
        }

        [HttpPut]
        [Route("{id}")]
        [Authorize]
        public IActionResult Put(int id, [FromBody] object coluna)
        {
            return Ok($"ColunaController::Put {id}");
        }

        [HttpDelete]
        [Route("{id}")]
        [Authorize]
        public IActionResult Delete(int id)
        {
            return Ok($"ColunaController::Delete {id}");
        }
    }
}
