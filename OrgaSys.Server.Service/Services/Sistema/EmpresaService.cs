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
        public Empresa GetById(int empresaId, bool isProxy = true)
        {
            if (empresaId <= 0)
                throw new Exception("O ID da empresa deve ser maior que zero.");

            return _empresaRepository.ObterPorId(empresaId, isProxy);
        }

        public void Salvar(Empresa empresa)
        {
            if (empresa == null)
                throw new Exception("A empresa não pode ser nula.");

            empresa.ValidarDados();

            if (!IsDocumentoUnique(empresa.Documento, empresa.Id))
                throw new Exception("O documento informado já está em uso por outra empresa.");

            _empresaRepository.Salvar(empresa);
        }

        public bool IsDocumentoUnique(string documento, int? empresaId = null)
        {
            if (string.IsNullOrWhiteSpace(documento))
                throw new Exception("O documento não pode ser nulo ou vazio.");

            return _empresaRepository.IsDocumentoUnique(documento, empresaId);
        }
    }
}
