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
            if (empresaId <= 0)
                throw new Exception("O ID da empresa deve ser maior que zero.");

            return _empresaRepository.GetById(empresaId);
        }
    }
}
