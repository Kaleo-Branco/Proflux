using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace OrgaSys.Server.Controllers.Movimento
{
    [ApiController]
    [Route("api/coluna")]
    [Authorize]
    public class ColunaController : BaseApiController
    {
        public ColunaController(ICurrentContextProvider contextProvider) : base(contextProvider)
        {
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
