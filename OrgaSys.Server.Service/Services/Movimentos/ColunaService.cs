using OrgaSys.Server.Core.Entidade.Movimentos;
using OrgaSys.Server.Core.Infra;
using OrgaSys.Server.Repository.Repositories.Movimentos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrgaSys.Server.Service.Services.Movimentos
{
    public class ColunaService : IColunaService
    {
        private readonly IColunaRepository _colunaRepository;

        public ColunaService(IColunaRepository colunaRepository)
        {
            _colunaRepository = colunaRepository;
        }

        public void Salvar(int empresaId, int usuarioId, Coluna coluna)
        {
            if (coluna == null)
                throw new FactoringException("Coluna não pode ser null");

            coluna.EmpresaId = empresaId;
            coluna.UsuarioCriacaoId = usuarioId;

            using var transaction = _colunaRepository.Session.BeginTransaction();
            try
            {
                _colunaRepository.Salvar(coluna);
                transaction.Commit();
            }
            catch(Exception ex)
            {
                transaction.Rollback();
                throw new Exception("Erro ao salvar coluna.", ex);
            }
        }
    }
}
