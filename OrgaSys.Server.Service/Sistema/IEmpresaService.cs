using OrgaSys.Server.Core.Entidade.Sistema;

namespace OrgaSys.Server.Service.Sistema
{
    public interface IEmpresaService
    {
        Empresa GetById(int empresaId);
    }
}
