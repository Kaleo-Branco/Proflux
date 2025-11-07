using OrgaSys.Server.Core.Domain.ValueObject;
using OrgaSys.Server.Core.Entidade.Movimentos;
using OrgaSys.Server.Core.Infra;
using OrgaSys.Server.Repository.Repositories.Infra;

namespace OrgaSys.Server.Repository.Repositories.Movimentos
{
    public class GerenteProjetoRepository : NHibernateRepositorio<GerenteProjeto>, IGerenteProjetoRepository
    {
        public GerenteProjetoRepository(ISessionProvider sessionProvider) : base(sessionProvider)
        {
        }

        public bool IsUsuarioGerenteProjeto(int usuarioId, int empresaId)
        {
            try
            {
                var query = Session.QueryOver<GerenteProjeto>()
                                   .Where(gp => gp.EntidadeId == usuarioId && gp.EmpresaId == empresaId && gp.EntidadeGerente == TipoEntidade.Usuario);

                return query.RowCount() > 0;
            }
            catch (Exception ex)
            {
                throw new Exception("Erro ao verificar se o usuário é gerente de projeto", ex);
            }
        }
    }
}
