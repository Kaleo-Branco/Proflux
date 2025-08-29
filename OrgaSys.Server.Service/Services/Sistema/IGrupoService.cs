using OrgaSys.Server.Core.Entidade.Sistema;

namespace OrgaSys.Server.Service.Services.Sistema
{
    public interface IGrupoService
    {
        Grupo GetGrupoById(int id, bool isProxy = true);
        IList<Grupo> GetAllGrupos(int empresaId);
        void Create(Grupo grupo);
        void Update(Grupo grupo);
    }
}
