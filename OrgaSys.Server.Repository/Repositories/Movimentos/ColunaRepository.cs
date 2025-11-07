using OrgaSys.Server.Core.Entidade.Movimentos;
using OrgaSys.Server.Core.Infra;
using OrgaSys.Server.Repository.Repositories.Infra;
using NHibernate;
using System.Collections.Generic;

namespace OrgaSys.Server.Repository.Repositories.Movimentos
{
    public class ColunaRepository : NHibernateRepositorio<Coluna>, IColunaRepository
    {
        public ColunaRepository(ISessionProvider sessionProvider) : base(sessionProvider)
        {
        }

        public int ObterTotalDeColunas(int projetoId)
        {
            return Session.QueryOver<Coluna>()
                .Where(c => c.Projeto.Id == projetoId)
                .RowCount();
        }
    }
}
