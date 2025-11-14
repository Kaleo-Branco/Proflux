using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OrgaSys.Server.Core.Infra;
using OrgaSys.Server.Core.Model.Sistema;
using OrgaSys.Server.Model.Sistema;
using OrgaSys.Server.Service.Services.Sistema;
using OrgaSys.Server.Service.Sistema;

namespace OrgaSys.Server.Controllers.Sistema
{
    [ApiController]
    [Route("api/empresa")]
    [Authorize]
    public class EmpresaController : BaseApiController
    {
        private readonly ICurrentContextProvider _contextProvider;
        private readonly IEmpresaService _empresaService;
        private readonly IAutoMapperToMapperMethods _mapper;
        private readonly IConfiguracaoService _configuracaoService;
        public EmpresaController(ICurrentContextProvider contextProvider, IEmpresaService empresaService, IAutoMapperToMapperMethods mapper, IConfiguracaoService configuracaoService) : base(contextProvider)
        {
            _empresaService = empresaService;
            _mapper = mapper;
            _configuracaoService = configuracaoService;
        }

        [HttpGet]
        [Route("{id}")]
        public IActionResult GetEmpresaById(int id)
        {
            if (id <= 0)
                return NotFound();

            var empresa = _empresaService.GetById(id);

            var empresaModel = _mapper.ToMapper<EmpresaModel>(empresa);

            empresaModel.Configuracoes = _configuracaoService.ObterConfiguracoesPorEmpresaId(id);

            return Ok(empresaModel);
        }

        [HttpPut]
        [Route("update")]
        public IActionResult Put([FromBody] EmpresaModel empresaModel)
        {
            if (empresaModel == null || !ModelState.IsValid)
                return BadRequest();

            var empresa = _empresaService.GetById(CurrentContext.CurrentEmpresaId);

            if (empresa == null)
                return NotFound();

            if (empresaModel.Configuracoes != null && empresaModel.Configuracoes.Count > 0)
                _configuracaoService.Salvar(empresaModel.Configuracoes, CurrentContext.CurrentEmpresaId);

            _mapper.ToMapper(empresaModel, empresa);

            _empresaService.Salvar(empresa);

            return Ok();
        }
    }
}
