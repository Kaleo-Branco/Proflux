using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OrgaSys.Server.Core.Infra;

namespace OrgaSys.Server.Controllers.Sistema
{
    [ApiController]
    [Route("api/configuracao")]
    [Authorize]
    public class ConfiguracaoController : BaseApiController
    {
        private readonly ICurrentContextProvider _contextProvider;
        private readonly IAutoMapperToMapperMethods _mapper;

        public ConfiguracaoController(ICurrentContextProvider contextProvider, IAutoMapperToMapperMethods mapper) : base(contextProvider)
        {
            _contextProvider = contextProvider;
            _mapper = mapper;
        }
    }
}
