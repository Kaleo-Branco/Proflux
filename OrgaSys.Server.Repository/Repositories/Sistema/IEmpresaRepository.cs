using OrgaSys.Server.Core.Entidade.Sistema;

namespace OrgaSys.Server.Repository.Repositories.Sistema
{
    public interface IEmpresaRepository
    {
        Empresa GetById(int empresaId, bool isProxy = true);
        Empresa GetEmpresaByDocumento(string documento);
        void Salvar(Empresa empresa);
        bool IsDocumentoUnique(string documento, int? empresaId = null);
    }
}
