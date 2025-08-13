using OrgaSys.Server.Core.Entidade.Sistema;
using System;
using System.Linq;
using OrgaSys.Server.Core.Infra;
using OrgaSys.Server.Core.Entidade.Sistema;

namespace OrgaSys.Server.Repository.Repositories.Sistema
{
    public class EmpresaRepository : IEmpresaRepository
    {
        public Empresa GetById(int empresaId)
        {
            using (var session = SessionFactoryContainer.Current.GetByName("default").OpenSession())
            {
                try
                {
                    var empresa = session.Query<Empresa>()
                                                .Where(x => x.Id == empresaId)
                                                .FirstOrDefault();

                    return empresa;
                }
                catch
                {
                    throw new Exception("Erro ao obter organização");
                }
            }
        }

        public Empresa GetEmpresaByDocumento(string documento)
        {
            using (var session = SessionFactoryContainer.Current.GetByName("default").OpenSession())
            {
                try
                {
                    var empresa = session.Query<Empresa>()
                                                .Where(x => x.Documento == documento)
                                                .FirstOrDefault();

                    return empresa;
                }
                catch
                {
                    throw new Exception("Erro ao obter organização");
                }
            }
        }
    }
}
