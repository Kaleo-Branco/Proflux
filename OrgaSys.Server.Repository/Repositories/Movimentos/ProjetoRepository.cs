using OrgaSys.Server.Core.Entidade.Movimentos;
using OrgaSys.Server.Core.Infra;
using OrgaSys.Server.Repository.Repositories.Infra;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrgaSys.Server.Repository.Repositories.Movimentos
{
    public class ProjetoRepository : NHibernateRepositorio<Projeto>, IProjetoRepository
    {
        public ProjetoRepository(ISessionProvider sessionProvider) : base(sessionProvider)
        {
        }

        //public void Salvar(Projeto projeto)
        //{
        //    using (var session = SessionFactoryContainer.Current.GetByName("tenant").OpenSession())
        //    using (var transaction = session.BeginTransaction())
        //    {
        //        try
        //        {
        //            session.Save(projeto);
        //            transaction.Commit();
        //        }
        //        catch (Exception ex)
        //        {
        //            transaction.Rollback();
        //            throw new Exception("Erro ao salvar projeto", ex);
        //        }
        //    }
        //}
    }
}
