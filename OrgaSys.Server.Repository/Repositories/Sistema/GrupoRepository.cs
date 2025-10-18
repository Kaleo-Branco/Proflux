using NHibernate;
using OrgaSys.Server.Core.Entidade.Sistema;
using OrgaSys.Server.Core.Infra;
using OrgaSys.Server.Repository.Repositories.Infra;

namespace OrgaSys.Server.Repository.Repositories.Sistema
{
    public class GrupoRepository : NHibernateRepositorio<Grupo>, IGrupoRepository
    {
        public GrupoRepository(ISessionProvider sessionProvider) : base(sessionProvider)
        {
        }

        public IList<Grupo> GetAllGrupos(int empresaId)
        {
            try
            {
                return Session.Query<Grupo>()
                            .Where(g => g.Empresa.Id == empresaId)
                            .ToList();
            }
            catch
            {
                throw new FactoringException(KeyMessages.Grupo.GrupoErroAoObterGrupo);
            }
        }

        public void Create(Grupo grupo)
        {
            using (var transaction = Session.GetCurrentTransaction()?.IsActive == true ? null : Session.BeginTransaction())
            {
                try
                {
                    Session.Save(grupo);
                    transaction?.Commit();
                }
                catch
                {
                    transaction?.Rollback();
                    throw new FactoringException(KeyMessages.Grupo.GrupoErroAoCriar);
                }
            }
        }

        public void Update(Grupo grupo)
        {
            using (var transaction = Session.GetCurrentTransaction()?.IsActive == true ? null : Session.BeginTransaction())
            {
                try
                {
                    Session.Update(grupo);
                    transaction.Commit();
                }
                catch
                {
                    transaction.Rollback();
                    throw new FactoringException(KeyMessages.Grupo.GrupoErroAoAtualizar);
                }
            }
        }

        public IList<Grupo> ObterGruposPorIds(IList<int> gruposIds)
        {
            try
            {
                return Session.Query<Grupo>()
                            .Where(g => gruposIds.Contains(g.Id) && g.IsAtivo && !g.IsDeletado)
                            .ToList();
            }
            catch
            {
                throw new FactoringException(KeyMessages.Grupo.GrupoErroAoObterGrupo);
            }
        }

        public bool IsUsuarioGerenteGrupo(int usuarioId, int empresaId)
        {
            try
            {
                var query = Session.QueryOver<Grupo>()
                                   .Where(g => g.UsuarioResponsavelId == usuarioId && g.Empresa.Id == empresaId).RowCount() > 0;

                return query;
            }
            catch (Exception ex)
            {
                throw new Exception("Erro ao verificar se o usuário é gerente de grupo", ex);
            }
        }

        public List<int> GetGruposIdsPorGerente(int usuarioId, int empresaId)
        {
            try
            {
                return Session.Query<Grupo>()
                            .Where(g => g.UsuarioResponsavelId == usuarioId && g.Empresa.Id == empresaId)
                            .Select(g => g.Id)
                            .ToList();
            }
            catch (Exception ex)
            {
                throw new Exception("Erro ao obter os IDs dos grupos gerenciados pelo usuário", ex);
            }
        }
    }
}
