using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OrgaSys.Server.Core.Infra;
using OrgaSys.Server.Core.Entidade.Movimentos;
using OrgaSys.Server.Repository.Repositories.Movimentos;
using System;
using System.Linq;
using OrgaSys.Server.Model.Movimentos.Projeto;
using OrgaSys.Server.Service.Services.Movimentos;
using OrgaSys.Server.Core.Model.Movimentos;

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
        private readonly IColunaRepository _colunaRepository;

        public ColunaController(
            ICurrentContextProvider contextProvider,
            IAutoMapperToMapperMethods mapper,
            IColunaService colunaService,
            IColunaRepository colunaRepository
            ) : base(contextProvider)
        {
            _colunaService = colunaService;
            _contextProvider = contextProvider;
            _mapper = mapper;
            _colunaRepository = colunaRepository;
        }

        [HttpGet]
        [Route("projeto/{projetoId}/colunas")]
        [Authorize]
        public IActionResult GetByProjeto(int projetoId)
        {
            if (projetoId <= 0) return BadRequest("Projeto inválido.");

            var colunas = _colunaService.ObterPorProjeto(projetoId);

            var colunasModel = _mapper.ToMapper<List<ColunaModel>>(colunas);

            return Ok(colunasModel);
        }

        [HttpPost]
        [Route("projeto/{projetoId}/coluna")]
        [Authorize]
        public IActionResult CreateForProjeto(int projetoId, [FromBody] ColunaCreateRequest request)
        {
            if (projetoId <= 0) return BadRequest("Projeto inválido.");

            if (request == null || string.IsNullOrWhiteSpace(request.Nome)) return BadRequest("Nome da coluna é obrigatório.");

            // determine insertion ordem (append if null or greater than count)
            var total = _colunaService.ObterTotalDeColunas(projetoId);            

            var ordem = request.Ordem.HasValue ? Math.Max(0, request.Ordem.Value) : total;

            _colunaService.SalvarColunaReordenada(CurrentContext.CurrentEmpresaId, CurrentContext.CurrentUsuarioId, projetoId, ordem, request.Nome, request.IsPermiteAFazer, request.IsPermiteEmProgresso, request.IsPermiteConcluido, request.IsPermiteBloqueado);

            return Ok("Coluna criada com sucesso.");
        }

        [HttpPut]
        [Route("coluna/{id}")]
        [Authorize]
        public IActionResult UpdateNome(int id, [FromBody] ColunaUpdateRequest request)
        {
            if (id <= 0) return BadRequest("ID inválido.");
            if (request == null || string.IsNullOrWhiteSpace(request.Nome)) return BadRequest("Nome é obrigatório.");

            var coluna = _colunaRepository.ObterPorId(id, false);
            if (coluna == null) return NotFound("Coluna não encontrada.");

            if (string.Equals(coluna.Nome, "backlog", StringComparison.OrdinalIgnoreCase)
                && !string.Equals(request.Nome, coluna.Nome, StringComparison.OrdinalIgnoreCase))
            {
                return BadRequest("A coluna Backlog não pode ser renomeada.");
            }

            coluna = _mapper.ToMapper(request, coluna);

            _colunaService.Salvar(CurrentContext.CurrentEmpresaId, CurrentContext.CurrentUsuarioId, coluna);
            return Ok(new { success = true, id = coluna.Id });
        }

        [HttpDelete]
        [Route("{id}")]
        [Authorize]
        public IActionResult Delete(int id)
        {
            if (id <= 0) return BadRequest("ID inválido.");

            var coluna = _colunaRepository.ObterPorId(id, false);
            if (coluna == null) return NotFound("Coluna não encontrada.");

            if (string.Equals(coluna.Nome, "backlog", StringComparison.OrdinalIgnoreCase))
            {
                return BadRequest("A coluna Backlog não pode ser removida.");
            }

            _colunaService.ExcluirColunaReordenada(CurrentContext.CurrentUsuarioId, coluna);

            return Ok(new { success = true });
        }
    }
}
