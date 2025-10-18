using OrgaSys.Server.Core.Entidade.Sistema;
using OrgaSys.Server.Repository.Repositories.Infra;

namespace OrgaSys.Server.Repository.Repositories.Sistema
{
    public interface IGrupoRepository : IRepository<Grupo>
    {
        IList<Grupo> GetAllGrupos(int empresaId);
        void Create(Grupo grupo);
        void Update(Grupo grupo);
        IList<Grupo> ObterGruposPorIds(IList<int> gruposIds);
        bool IsUsuarioGerenteGrupo(int usuarioId, int empresaId);
        List<int> GetGruposIdsPorGerente(int usuarioId, int empresaId);
    }
}
