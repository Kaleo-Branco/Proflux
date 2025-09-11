using Microsoft.AspNetCore.Mvc;
using OrgaSys.Server.Core.Infra;
using OrgaSys.Server.Model;
using System.ComponentModel.DataAnnotations;

namespace OrgaSys.Server.Controllers
{
    /// <summary>
    /// Controller base para APIs, fornecendo métodos utilitários para padronizar respostas,
    /// tratamento de erros e acesso ao contexto do usuário autenticado.
    /// </summary>
    public class BaseApiController : ControllerBase
    {
        /// <summary>
        /// Contexto atual do usuário autenticado, contendo informações como ID, nome, e-mail, empresa e tenant.
        /// </summary>
        protected readonly CurrentContext CurrentContext;

        /// <summary>
        /// Utilitário para mapeamento de objetos (AutoMapper).
        /// </summary>
        protected readonly IAutoMapperToMapperMethods Mapper;

        /// <summary>
        /// Construtor que injeta o provedor de contexto do usuário.
        /// </summary>
        public BaseApiController(ICurrentContextProvider contextProvider)
        {
            CurrentContext = contextProvider.CurrentContext;
        }

        /// <summary>
        /// Retorna erro de validação caso o ModelState não seja válido.
        /// Caso contrário, retorna sucesso.
        /// </summary>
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

        /// <summary>
        /// Retorna erro de validação baseado em um ValidationResult específico.
        /// Útil para validações manuais ou customizadas.
        /// </summary>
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
                    // Prioriza mensagem do ValidationResult, depois do ModelState, e por fim uma mensagem padrão
                    Message = validationResult.ErrorMessage ?? ModelState[member]?.Errors.FirstOrDefault()?.ErrorMessage ?? "Invalid value"
                })
                .ToList()
            });
        }

        /// <summary>
        /// Retorna resposta de sucesso padrão.
        /// </summary>
        protected virtual IActionResult OkSuccess()
        {
            return Ok(new { success = true });
        }

        /// <summary>
        /// Retorna resposta de sucesso personalizada (true/false).
        /// </summary>
        protected virtual IActionResult OkSuccess(bool isSuccess)
        {
            return Ok(new { success = isSuccess });
        }

        /// <summary>
        /// Retorna resposta de erro padrão com mensagem.
        /// </summary>
        protected virtual IActionResult Erro(string message)
        {
            return BadRequest(new { success = false, message });
        }

        /// <summary>
        /// Retorna resposta de erro com mensagem e dados adicionais.
        /// </summary>
        protected virtual IActionResult Erro(string message, object data)
        {
            return BadRequest(new { success = false, message, data });
        }

        /// <summary>
        /// Retorna resposta de sucesso com dados.
        /// </summary>
        protected virtual IActionResult OkResult(object data)
        {
            return Ok(new { success = true, data });
        }

        /// <summary>
        /// Retorna resposta de sucesso com mensagem e dados.
        /// </summary>
        protected virtual IActionResult OkResult(object data, string message)
        {
            return Ok(new { success = true, message, data });
        }

        /// <summary>
        /// Retorna resposta de erro padrão (BadRequest sem detalhes).
        /// </summary>
        protected virtual IActionResult Erro()
        {
            return BadRequest();
        }
    }
}
