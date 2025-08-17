using OrgaSys.Server.Core.Entidade.Sistema;
using OrgaSys.Server.Repository.Repositories.Infra;

namespace OrgaSys.Server.Repository.Repositories.Sistema
{
    public interface IGrupoRepository : IRepository<Grupo>
    {
        Grupo GetGrupobyId(int id, bool isProxy = true);
        IList<Grupo> GetAllGrupos(int empresaId);
        void Create(Grupo grupo);
        void Update(Grupo grupo);
    }
}
