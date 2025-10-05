using NHibernate;
using OrgaSys.Server.Core.Domain.ValueObject;
using OrgaSys.Server.Core.Entidade.Sistema;
using OrgaSys.Server.Core.Infra;
using OrgaSys.Server.Repository.Repositories.Sistema;

namespace OrgaSys.Server.Service.Services.Sistema
{
    public class GrupoService : IGrupoService
    {
        private readonly IGrupoRepository _grupoRepository;
        private readonly IPermissaoRepository _permissaoRepository;
        private readonly IPermissaoService _permissaoService;
        private readonly IUsuarioRepository _usuarioRepository;

        public GrupoService(IGrupoRepository grupoRepository, IPermissaoRepository permissaoRepository, IPermissaoService permissaoService, IUsuarioRepository usuarioRepository)
        {
            _grupoRepository = grupoRepository;
            _permissaoRepository = permissaoRepository;
            _permissaoService = permissaoService;
            _usuarioRepository = usuarioRepository;
        }

        public Grupo GetGrupoById(int empresaId, bool isProxy = true)
        {
            if (empresaId <= 0)
                throw new Exception("Id da empresa é obrigatório!");

            return _grupoRepository.ObterPorId(empresaId, isProxy);
        }

        public IList<Grupo> GetAllGrupos(int empresaId)
        {
            if (empresaId <= 0)
                throw new Exception("Id da empresa é obrigatório!");

            var grupos = _grupoRepository.GetAllGrupos(empresaId);

            return grupos;
        }

        public void Create(Grupo grupo)
        {
            if (grupo == null)
                throw new Exception(KeyMessages.Grupo.GrupoObrigatorioInformar);

            if (grupo.Id > 0)
                throw new Exception(KeyMessages.Grupo.GrupoErroAoCriar);

            if (string.IsNullOrWhiteSpace(grupo.Nome))
                throw new Exception(KeyMessages.Grupo.GrupoSemNomeInformado);

            grupo.IsAtivo = true;

            _grupoRepository.Create(grupo);

            _permissaoService.AtribuiPermissoesAoGrupo(grupo, grupo.Empresa);
        }

        public void Update(Grupo grupo)
        {
            if (grupo == null)
                throw new Exception(KeyMessages.Grupo.GrupoObrigatorioInformar);

            _grupoRepository.Update(grupo);
        }

        public void VincularUsuariosAoGrupo (Grupo grupo, IList<Usuario> usuarios)
        {
            if (grupo == null)
                throw new Exception(KeyMessages.Grupo.GrupoObrigatorioInformar);

            if (usuarios == null || !usuarios.Any())
                throw new Exception("É obrigatório informar ao menos um usuário para vincular ao grupo.");

            using (var transaction = _usuarioRepository.Session.GetCurrentTransaction()?.IsActive == true ? null : _usuarioRepository.Session.BeginTransaction())
            {
                try
                {
                    foreach (var usuario in usuarios)
                    {
                        if (usuario.Grupos == null)
                            usuario.Grupos = new List<Grupo>();

                        if (!usuario.Grupos.Any(g => g.Id == grupo.Id))
                            usuario.Grupos.Add(grupo);

                        _usuarioRepository.Session.Update(usuario);
                    }
                    transaction?.Commit();
                }
                catch
                {
                    transaction?.Rollback();
                    throw new FactoringException("Erro ao vincular usuários ao grupo.");
                }
            }
        }

        public void DesvincularUsuariosDoGrupo(Grupo grupo, Usuario usuario)
        {
            if (grupo == null)
                throw new Exception(KeyMessages.Grupo.GrupoObrigatorioInformar);

            if (usuario == null)
                throw new Exception("É obrigatório informar ao menos um usuário para vincular ao grupo.");

            using (var transaction = _usuarioRepository.Session.GetCurrentTransaction()?.IsActive == true ? null : _usuarioRepository.Session.BeginTransaction())
            {
                try
                {
                    usuario.Grupos?.Remove(grupo);

                    _usuarioRepository.Session.Update(usuario);

                    transaction?.Commit();
                }
                catch
                {
                    transaction?.Rollback();
                    throw new FactoringException("Erro ao desvincular usuário do grupo.");
                }
            }
        }

        public IList<Grupo> ObterPorIds(IList<int> ids)
        {
            if (ids == null || !ids.Any())
                throw new Exception("É obrigatório informar ao menos um ID.");

            var grupos = _grupoRepository.ObterGruposPorIds(ids);

            return grupos;
        }
    }
}
