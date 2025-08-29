using OrgaSys.Server.Core.Entidade.Sistema;
using OrgaSys.Server.Core.Infra;
using OrgaSys.Server.Core.Model.Sistema;
using OrgaSys.Server.Repository.Repositories.Sistema;

namespace OrgaSys.Server.Service.Services.Sistema
{
    public class PermissaoService : IPermissaoService
    {
        private readonly IPermissaoRepository _permissaoRepositorio;
        private readonly IUsuarioRepository _usuarioRepositorio;
        private readonly IPermissaoGrupoRepository _permissaoGrupoRepositorio;
        private readonly IEmpresaRepository _empresaRepositorio;

        public PermissaoService(IPermissaoRepository permissaoRepositorio, IUsuarioRepository usuarioRepositorio, IPermissaoGrupoRepository permissaoGrupoRepositorio, IEmpresaRepository empresaRepositorio)
        {
            _permissaoRepositorio = permissaoRepositorio;
            _usuarioRepositorio = usuarioRepositorio;
            _permissaoGrupoRepositorio = permissaoGrupoRepositorio;
            _empresaRepositorio = empresaRepositorio;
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

        public void SalvarPermissoes(int idEmpresa, int grupoId, Dictionary<int, string> permissoesAdding)
        {
            try
            {
                var permissoesGrupo = _permissaoRepositorio.GetPermissoesByGrupoId(grupoId, idEmpresa);

                //Faz processo de remoção das permissões
                RemoverPermissoesExceto(permissoesGrupo, permissoesAdding);

                //Faz processo de adição/alteração das permissões
                AdicionaPermissoes(permissoesGrupo, permissoesAdding, idEmpresa, grupoId);

                _permissaoGrupoRepositorio.Salvar(permissoesGrupo);

            }
            catch (Exception ex)
            {
                throw new FactoringException("Erro ao salvar permissões do grupo", ex);
            }
        }

        public void AtribuiPermissoesAoGrupo(Grupo grupo, Empresa empresa)
        {
            var permissoes = _permissaoRepositorio.GetAllPermissoes();

            foreach (var permissao in permissoes)
            {
                var permissaoGrupo = new PermissaoGrupo()
                {
                    Permissao = permissao,
                    Empresa = empresa,
                    Grupo = grupo
                };

                _permissaoGrupoRepositorio.Salvar(permissaoGrupo);
            }
        }

        public IEnumerable<PermissaoSelectModel> ObterPermissoesPorGrupo(int empresaId, int grupoId)
        {
            if (empresaId <= 0 || grupoId <= 0)
                throw new FactoringException("Informe um Id válido.");

            return _permissaoRepositorio.ObterPermissoesPorGrupo(empresaId, grupoId);
        }

        public IEnumerable<Permissao> ObterTodasPermissoesPorEmpresa(int empresaId)
        {
            if (empresaId <= 0)
                throw new FactoringException("Informe um Id válido.");

            return _permissaoRepositorio.ObterTodasPermissoesPorEmpresa(empresaId);
        }

        private void RemoverPermissoesExceto(IList<PermissaoGrupo> permissoesGrupo, Dictionary<int, string> permissoesRemovingExceto)
        {
            if (permissoesGrupo.Any())
            {
                var idPermissoesUsuarioRemoving = permissoesGrupo.Select(x => x.Permissao.Id).Except(permissoesRemovingExceto.Select(x => x.Key)).ToList();

                if (idPermissoesUsuarioRemoving.Any())
                    _permissaoGrupoRepositorio.Excluir(permissoesGrupo.Where(pt => idPermissoesUsuarioRemoving.Contains(pt.Permissao.Id)));
            }
        }

        private void AdicionaPermissoes(IList<PermissaoGrupo> permissoesGrupo, Dictionary<int, string> permissoesAdding, int idEmpresa, int grupoId)
        {
            if (permissoesAdding.Any())
            {
                var empresa = _empresaRepositorio.GetById(idEmpresa);

                _permissaoGrupoRepositorio.AdicionarPermissoes(permissoesGrupo, permissoesAdding, empresa, grupoId);

            }
        }
    }
}
