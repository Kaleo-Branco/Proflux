using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OrgaSys.Server.Core.Infra;
using OrgaSys.Server.Core.Model.Sistema.ComboBox;
using OrgaSys.Server.Service.Services.Movimentos;

namespace OrgaSys.Server.Controllers.Movimento
{
    [ApiController]
    [Route("api/participanteprojeto")]
    [Authorize]
    public class ParticipanteProjetoController : BaseApiController
    {
        private readonly IParticipanteProjetoService _participanteProjetoService;
        private readonly IAutoMapperToMapperMethods _mapper;
        private readonly IProjetoService _projetoService;

        public ParticipanteProjetoController(ICurrentContextProvider contextProvider, IParticipanteProjetoService participanteProjetoService, IProjetoService projetoService, IAutoMapperToMapperMethods mapper) : base(contextProvider)
        {
            _participanteProjetoService = participanteProjetoService;
            _projetoService = projetoService;
            _mapper = mapper;
        }

        [HttpGet]
        [Route("projeto/{projetoId}/list")]
        [Authorize]
        public IActionResult GetByProjetoId(int projetoId)
        {
            if (projetoId <= 0 || projetoId == null)
                throw new ArgumentException("ProjetoId inválido.");

            var projeto = _projetoService.ObterPorId(CurrentContext.CurrentEmpresaId, projetoId);

            if (projeto == null)
                return NotFound("Projeto não encontrado.");

            var participantes = _participanteProjetoService.GetParticipanteProjeto(CurrentContext.CurrentEmpresaId, projetoId);

            var participanteProjetoCombobox = _mapper.ToMapper<IList<ParticipanteProjetoCombobox>>(participantes);

            return Ok(participanteProjetoCombobox);
        }
    }
}
