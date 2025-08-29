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

        public GrupoService(IGrupoRepository grupoRepository, IPermissaoRepository permissaoRepository, IPermissaoService permissaoService)
        {
            _grupoRepository = grupoRepository;
            _permissaoRepository = permissaoRepository;
            _permissaoService = permissaoService;
        }

        public Grupo GetGrupoById(int empresaId, bool isProxy = true)
        {
            if (empresaId <= 0)
                throw new Exception("Id da empresa é obrigatório!");

            return _grupoRepository.GetGrupobyId(empresaId, isProxy);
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
    }
}
