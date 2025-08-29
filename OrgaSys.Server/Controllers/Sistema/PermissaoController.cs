using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OrgaSys.Server.Core.Domain.ValueObject;
using OrgaSys.Server.Core.Model.Sistema;
using OrgaSys.Server.Model.Sistema;
using OrgaSys.Server.Service.Services.Sistema;
using OrgaSys.Server.Service.Sistema;
using System.Net;

namespace OrgaSys.Server.Controllers.Sistema
{
    [ApiController]
    [Route("api/permissao")]
    [Authorize]
    public class PermissaoController : BaseApiController
    {
        private readonly IPermissaoService _permissaoService;
        private readonly IUsuarioService _usuarioService;
        public PermissaoController(ICurrentContextProvider contextProvider, IPermissaoService permissaoService, IUsuarioService usuarioService) : base(contextProvider)
        {
            _permissaoService = permissaoService;
            _usuarioService = usuarioService;
        }

        [Route("menu")]
        [HttpGet]
        public IEnumerable<MenuNavegacaoModel> GetMenuNavegacao()
        {
            var usuario = _usuarioService.GetById(CurrentContext.CurrentUsuarioId);

            var permissoes = _permissaoService.ObterMenuNavegacao(usuario, CurrentContext.CurrentEmpresaId);

            var menuNavegacao = permissoes.Where(x => x.TipoPermissao == TipoPermissao.Modulo && x.PaiPermissao == null).Select(p => new MenuNavegacaoModel(p, permissoes)).ToList();

            return menuNavegacao;
        }

        [HttpPost]
        public IActionResult Post(PermissaoRequest permissaoRequest)
        {
            if (ModelState.IsValid)
            {
                _permissaoService.SalvarPermissoes(permissaoRequest.EmpresaId, permissaoRequest.GrupoId, permissaoRequest.Permissoes.ToDictionary(p => p.Id, p => p.Valor));

                return Ok();
            }

            return Erro("Erro ao salvar permissões.");
        }

        [HttpGet]
        [Route("{empresaId}/grupo/{grupoId}")]
        public IActionResult GetAllPermissoesPorGrupo(int empresaId, int grupoId)
        {
            if (empresaId <= 0 || grupoId <= 0)
                return BadRequest();

            var permissoesSelecionadas = _permissaoService.ObterPermissoesPorGrupo(empresaId, grupoId);
            var permissoes = _permissaoService.ObterTodasPermissoesPorEmpresa(empresaId).ToList();

            return Ok(permissoes.ToPermissaoModel(permissoesSelecionadas));
        }
    }
}