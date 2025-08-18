using Microsoft.AspNetCore.Mvc;
using OrgaSys.Server.Core.Infra;
using OrgaSys.Server.Model;
using System.ComponentModel.DataAnnotations;

namespace OrgaSys.Server.Controllers
{
    public class BaseApiController : ControllerBase
    {
        protected readonly CurrentContext CurrentContext;
        protected readonly IAutoMapperToMapperMethods Mapper;

        public BaseApiController(ICurrentContextProvider contextProvider)
        {
            CurrentContext = contextProvider.CurrentContext;
        }

        protected IActionResult ValidationError()
        {
            if (ModelState.IsValid)
                return Ok(new { success = true });

            return BadRequest(new ValidationErrorModel
            {
                Type = "Validation",
                Errors = ModelState.ToListErrors().ToList()
            });
        }

        protected IActionResult ValidationError(ValidationResult validationResult)
        {
            if (ModelState.IsValid)
                return Ok(new { success = true });

            return BadRequest(new ValidationErrorModel
            {
                Type = "Validation",
                Errors = validationResult.MemberNames
                .Select(member => new JsonValidationError
                {
                    Key = member,
                    Message = validationResult.ErrorMessage ?? ModelState[member]?.Errors.FirstOrDefault()?.ErrorMessage ?? "Invalid value"
                })
                .ToList()
                    });
        }

        protected virtual IActionResult OkSuccess()
        {
            return Ok(new { success = true });
        }

        protected virtual IActionResult OkSuccess(bool isSuccess)
        {
            return Ok(new { success = isSuccess });
        }
    }
}
