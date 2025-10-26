using OrgaSys.Server.Core.Entidade.Movimentos;
using OrgaSys.Server.Core.Entidade.Sistema;
using OrgaSys.Server.Repository.Repositories.Movimentos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrgaSys.Server.Service.Services.Movimentos
{

    public class AtividadeService : IAtividadeService
    {

        private readonly IAtividadeRepository _atividadeRepository;

        public AtividadeService(IAtividadeRepository atividadeRepository)
        {
            _atividadeRepository = atividadeRepository;
        }

        public void Salvar(int usuarioId, Atividade atividade)
        {
            if (atividade == null)
                throw new ArgumentNullException(nameof(atividade));

            if (usuarioId == null)
                throw new ArgumentNullException(nameof(usuarioId));

            atividade.UsuarioCriacaoId = usuarioId;
            atividade.DataCriacao = DateTime.UtcNow;

            using var transaction = _atividadeRepository.Session.BeginTransaction();
            {
                try
                {
                    _atividadeRepository.Salvar(atividade);
                    transaction.Commit();
                }
                catch (Exception)
                {
                    transaction.Rollback();
                    throw;
                }
            }
        }
    }
}
