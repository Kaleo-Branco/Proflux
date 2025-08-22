using OrgaSys.Server.Core.Entidade.Sistema;
using OrgaSys.Server.Repository.Repositories.Sistema;

namespace OrgaSys.Server.Service.Services.Sistema
{
    public class PermissaoService : IPermissaoService
    {
        private readonly IPermissaoRepository _permissaoRepositorio;
        private readonly IUsuarioRepository _usuarioRepositorio;

        public PermissaoService(IPermissaoRepository permissaoRepositorio, IUsuarioRepository usuarioRepositorio)
        {
            _permissaoRepositorio = permissaoRepositorio;
            _usuarioRepositorio = usuarioRepositorio;
        }

        public IList<Permissao> ObterMenuNavegacao(Usuario usuario, int idEmpresa)
        {
            var permissaoGrupoSubquery = _usuarioRepositorio.VerificaUsuarioPermissao(usuario, idEmpresa);

            var permissoes = _permissaoRepositorio.BuscaPermissaoMenu(permissaoGrupoSubquery, idEmpresa);

            // Exemplo: filtrar por códigos de permissão não acessíveis (se necessário) AINDA NAO IMPLEMENTADO
            // var codigosNaoAcessiveis = ObterCodigosPermissoesNaoAcessiveis(...);
            // foreach (var codigo in codigosNaoAcessiveis)
            //     query.And(Restrictions.Not(Restrictions.Like(Projections.Property<Permissao>(p => p.Codigo), codigo, MatchMode.Anywhere)));

            return permissoes;
        }

        public IList<Permissao> BuscaPermissaoDistinctPorUsuario(Usuario usuario, int idEmpresa)
        {
            var permissoes = _permissaoRepositorio.BuscaPermissaoDistinctPorUsuario(
                usuario.Id,
                idEmpresa,
                usuario.IsAdmin
            );

            return permissoes;
        }
    }
}
