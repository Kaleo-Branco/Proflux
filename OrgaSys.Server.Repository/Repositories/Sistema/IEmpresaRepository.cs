using OrgaSys.Server.Core.Entidade.Sistema;
using OrgaSys.Server.Repository.Repositories.Infra;

namespace OrgaSys.Server.Repository.Repositories.Sistema
{
    public interface IEmpresaRepository : IRepository<Empresa>
    {
        Empresa GetEmpresaByDocumento(string documento);
        bool IsDocumentoUnique(string documento, int? empresaId = null);
    }
}
