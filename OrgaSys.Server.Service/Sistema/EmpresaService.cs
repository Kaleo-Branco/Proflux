using OrgaSys.Server.Core.Entidade.Sistema;
using OrgaSys.Server.Repository.Repositories.Sistema;

namespace OrgaSys.Server.Service.Sistema
{
    public class EmpresaService : IEmpresaService
    {
        private readonly IEmpresaRepository _empresaRepository;

        public EmpresaService(IEmpresaRepository empresaRepository)
        {
            _empresaRepository = empresaRepository;
        }
        public Empresa GetById(int empresaId)
        {
            return _empresaRepository.GetById(empresaId);
        }
    }
}
