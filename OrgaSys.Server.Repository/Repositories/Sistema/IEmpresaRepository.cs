using OrgaSys.Server.Core.Entidade.Sistema;

namespace OrgaSys.Server.Repository.Repositories.Sistema
{
    public interface IEmpresaRepository
    {
        Empresa GetById(int empresaId);
        Empresa GetEmpresaByDocumento(string documento);
    }
}
