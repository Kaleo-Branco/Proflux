using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NHibernate.Criterion;
using OrgaSys.Server.Core.Domain.ValueObject;
using OrgaSys.Server.Core.Entidade.Movimentos;
using OrgaSys.Server.Core.Infra;
using OrgaSys.Server.Core.Model.Movimentos;
using OrgaSys.Server.Core.Model.Sistema;
using OrgaSys.Server.Model.Movimentos.Projeto;
using OrgaSys.Server.Service.Services.Movimentos;

namespace OrgaSys.Server.Controllers.Movimento
{
    [ApiController]
    [Route("api/atividade")]
    [Authorize]
    public class AtividadeController : BaseApiController
    {
        private readonly IAutoMapperToMapperMethods _mapper;
        private readonly IAtividadeService _atividadeService;
        private readonly IProjetoService _projetoService;

        public AtividadeController(ICurrentContextProvider contextProvider, IAutoMapperToMapperMethods mapper, IAtividadeService atividadeService, IProjetoService projetoService) : base(contextProvider)
        {
            _mapper = mapper;
            _atividadeService = atividadeService;
            _projetoService = projetoService;
        }

        [HttpGet]
        [Route("all")]
        [Authorize]
        public IActionResult GetAll()
        {
            throw new NotImplementedException();
        }

        [HttpGet]
        [Route("{id}")]
        [Authorize]
        public IActionResult GetById(int id)
        {
            if (id <= 0) return BadRequest("ID inválido.");

            // locate activity within company scope
            var atividade = _atividadeService.ObterPorId(id);

            if (atividade == null) return NotFound("Atividade não encontrada.");

            // map to request model (fields expected by the client form)
            var model = _mapper.ToMapper<AtividadeRequestModel>(atividade);
            return Ok(model);
        }

        [HttpPost]
        [Authorize]
        public IActionResult Post([FromBody]AtividadeRequestModel atividadeRequestModel)
        {
            if (atividadeRequestModel == null)
                return BadRequest("Modelo inválido.");

            var projeto = _projetoService.ObterPorId(CurrentContext.CurrentEmpresaId, atividadeRequestModel.ProjetoId);

            if (projeto.Situacao == SituacaoProjeto.Pausado || projeto.Situacao == SituacaoProjeto.Cancelado)
                throw new Exception("Não é possível adicionar atividades a um projeto que não esteja em andamento.");

            var atividade = _mapper.ToMapper<Atividade>(atividadeRequestModel);

            atividade.EmpresaId = CurrentContext.CurrentEmpresaId;

            _atividadeService.Salvar(CurrentContext.CurrentUsuarioId, atividade);

            return Ok(atividade.Id);
        }

        [HttpPut]
        [Route("{id}")]
        [Authorize]
        public IActionResult Put(int id, [FromBody] AtividadeRequestModel request)
        {
            if (id <= 0) return BadRequest("ID inválido.");
            if (request == null) return BadRequest("Modelo inválido.");

            var projeto = _projetoService.ObterPorId(CurrentContext.CurrentEmpresaId, request.ProjetoId);
            if (projeto == null) return BadRequest("Projeto inválido.");

            var atividade = _atividadeService.ObterPorId(id);

            _mapper.ToMapper(request, atividade);

            _atividadeService.Salvar(atividade);

            return Ok();
        }

        [HttpDelete]
        [Route("{id}")]
        [Authorize]
        public IActionResult Delete(int id)
        {
            if (id <= 0) return BadRequest("ID inválido.");

            try
            {
                var atividade = _atividadeService.ObterPorId(id);
                if (atividade == null) return NotFound("Atividade não encontrada.");

                _atividadeService.ExcluirAtividadeReordenada(CurrentContext.CurrentUsuarioId, id);

                return OkSuccess();
            }
            catch (Exception ex)
            {
                return Erro(ex.Message);
            }
        }

        [HttpPost]
        [Route("move")]
        [Authorize]
        public IActionResult Move([FromBody] MoveAtividadeRequestModel model)
        {
            if (model == null)
                return BadRequest("Modelo inválido.");

            try
            {
                // Validação: projeto existe
                var projeto = _projetoService.ObterPorId(CurrentContext.CurrentEmpresaId, model.ProjetoId);
                if (projeto == null)
                    return Erro("Projeto não encontrado.");

                // Validação: coluna destino pertence ao projeto
                // Assume que projeto.Colunas existe e contem Id (adapte se necessário)
                var colunaExiste = projeto.Colunas != null && projeto.Colunas.Any(c => c.Id == model.ToColumnId);
                if (!colunaExiste)
                    return BadRequest("Coluna destino não pertence ao projeto informado.");

                // Opcional: validar que atividade realmente pertence ao projeto e que fromColumnId condiz com a atividade
                var atividade = _atividadeService.ObterPorId(model.AtividadeId);

                if (atividade == null)
                    return BadRequest("Atividade não encontrada no projeto informado.");

                // Se FromColumnId foi informado e não bate com atividade atual, podemos ignorar ou validar:
                if (model.FromColumnId != 0 && atividade.ColunaId != model.FromColumnId)
                {
                    // sincroniza: usa coluna atual da atividade
                    model.FromColumnId = atividade.ColunaId;
                }

                _atividadeService.MoverAtividade(CurrentContext.CurrentUsuarioId, model.AtividadeId, model.ToColumnId, model.NewIndex);
                return OkSuccess();
            }
            catch (Exception ex)
            {
                return Erro(ex.Message);
            }
        }
    }
}
