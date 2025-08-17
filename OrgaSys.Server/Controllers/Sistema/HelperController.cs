using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OrgaSys.Server.Core.Infra;
using System.ComponentModel;

namespace OrgaSys.Server.Controllers.Sistema
{
    [ApiController]
    [Route("api/helper")]
    public class HelperController : BaseApiController
    {
        public HelperController(ICurrentContextProvider contextProvider) : base(contextProvider) { }

        [HttpGet]
        [Route("enum/{enumTipo}")]
        public object GetEnum(string enumTipo)
        {
            if (string.IsNullOrEmpty(enumTipo))
                return BadRequest("Enum type cannot be null or empty.");
            
            var enumType = AppDomain.CurrentDomain.GetAssemblies()
                    .SelectMany(a => a.GetTypes())
                    .FirstOrDefault(t => t.IsEnum && t.Name == enumTipo);

            if (enumType == null || !enumType.IsEnum)
                return BadRequest($"Enum type '{enumTipo}' not found or is not a valid enum.");

            var enumValues = Enum.GetValues(enumType).Cast<Enum>().Select(e => new
            {
                Value = Convert.ToInt32(e),
                Name = e.ToString(),
                Description = e.GetType().GetField(e.ToString())?.GetCustomAttributes(typeof(DescriptionAttribute), false)
                    .Cast<DescriptionAttribute>().FirstOrDefault()?.Description ?? e.ToString()
            }).ToList();

            return Ok(enumValues);
        }
    }
}