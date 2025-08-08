//using Microsoft.AspNetCore.Components;
//using OrgaSys.Server.Model;
//using System.ComponentModel.DataAnnotations;
//using System.Net;
//using System.Web.Http;
//using FluentValidation.Results;
//using ValidationResult = FluentValidation.Results.ValidationResult;

//namespace OrgaSys.Server.Controllers
//{
//    public class BaseApiController : ApiController
//    {
//        //[Inject]
//        //public ICurrentContext CurrentContext { get; set; }

//        protected HttpResponseMessage ValidationError()
//        {
//            if (ModelState.IsValid)
//                return Request.CreateResponse(HttpStatusCode.OK, new { success = true });

//            return Request.CreateResponse(HttpStatusCode.BadRequest, new ValidationErrorModel { Type = "Validation", Errors = ModelState.ToListErrors().ToList() });
//        }

//        protected HttpResponseMessage ValidationError(ValidationResult validationResult)
//        {
//            if (ModelState.IsValid)
//                return Request.CreateResponse(HttpStatusCode.OK, new { success = true });

//            return Request.CreateResponse(HttpStatusCode.BadRequest, new ValidationErrorModel { Type = "Validation", Errors = validationResult.Errors.Select(err => new JsonValidationError { Key = err.PropertyName, Message = err.ErrorMessage }).ToList() });
//        }

//        protected virtual IHttpActionResult OkSuccess()
//        {
//            return Ok(new { success = true });
//        }

//        protected virtual HttpResponseMessage OkSuccess(bool isSuccess)
//        {
//            return Request.CreateResponse(HttpStatusCode.OK, new { success = isSuccess });
//        }
//    }
//}
