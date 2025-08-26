using OrgaSys.Server.Core.Entidade.Sistema;

namespace OrgaSys.Server.Service.Sistema
{
    public interface IEmpresaService
    {
        Empresa GetById(int empresaId, bool isProxy = true);
        void Salvar(Empresa empresa);
        bool IsDocumentoUnique(string documento, int? empresaId = null);
    }
}
