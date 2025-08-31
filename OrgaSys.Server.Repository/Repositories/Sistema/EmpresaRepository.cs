using OrgaSys.Server.Core.Entidade.Sistema;
using System;
using System.Linq;
using OrgaSys.Server.Core.Infra;
using OrgaSys.Server.Repository.Repositories.Infra;

namespace OrgaSys.Server.Repository.Repositories.Sistema
{
    public class EmpresaRepository : NHibernateRepositorio<Empresa>, IEmpresaRepository
    {
        public EmpresaRepository(ISessionProvider sessionProvider) : base(sessionProvider)
        {
        }

        public Empresa GetEmpresaByDocumento(string documento)
        {
            try
            {
                return Session.Query<Empresa>()
                              .Where(x => x.Documento == documento)
                              .FirstOrDefault();
            }
            catch
            {
                throw new FactoringException(KeyMessages.Empresa.EmpresaErroAoObterEmpresa);
            }
        }

        public bool IsDocumentoUnique(string documento, int? empresaId = null)
        {
            try
            {
                var query = Session.Query<Empresa>()
                                    .Where(x => x.Documento == documento);
                if (empresaId.HasValue)
                    query = query.Where(x => x.Id != empresaId.Value);

                return !query.Any();
            }
            catch
            {
                throw new FactoringException(KeyMessages.Empresa.EmpresaErroAoObterEmpresa);
            }
        }
    }
}
