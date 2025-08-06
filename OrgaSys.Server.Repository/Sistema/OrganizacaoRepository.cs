using OrgaySys.Server.Core.Entidade.Sistema;
using System;
using System.Linq;
using OrgaSys.Server.Core.Infra;

namespace OrgaSys.Server.Repository.Sistema
{
    public class OrganizacaoRepository : IOrganizacaoRepository
    {
        public Organizacao GetById(int organizacaoId)
        {
            using (var session = SessionFactoryContainer.Current.GetByName("default").OpenSession())
            {
                try
                {
                    var organizacao = session.Query<Organizacao>()
                                                .Where(x => x.Id == organizacaoId)
                                                .FirstOrDefault();

                    return organizacao;
                }
                catch
                {
                    throw new Exception("Erro ao obter organização");
                }
            }
        }
    }
}
