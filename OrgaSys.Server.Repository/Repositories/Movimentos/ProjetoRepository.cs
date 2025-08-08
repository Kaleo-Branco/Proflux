using OrgaSys.Server.Core.Entidade.Movimentos;
using OrgaSys.Server.Core.Infra;
using OrgaySys.Server.Core.Entidade.Sistema;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static NHibernate.Engine.Query.CallableParser;

namespace OrgaSys.Server.Repository.Repositories.Movimentos
{
    public class ProjetoRepository : IProjetoRepository
    {
        public IList<Projeto> GetAllProjetos()
        {
            using (var session = SessionFactoryContainer.Current.GetByName("tenant").OpenSession())
            {
                try
                {
                    var projetos = session.Query<Projeto>()
                        .ToList();

                    return projetos;
                }
                catch (Exception ex)
                {
                    throw new Exception("Erro ao obter projeto", ex);
                }
            }
        }
    }
}
