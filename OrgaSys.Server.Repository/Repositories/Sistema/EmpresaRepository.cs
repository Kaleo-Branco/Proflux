using OrgaSys.Server.Core.Entidade.Sistema;
using System;
using System.Linq;
using OrgaSys.Server.Core.Infra;

namespace OrgaSys.Server.Repository.Repositories.Sistema
{
    public class EmpresaRepository : IEmpresaRepository
    {
        public Empresa GetById(int empresaId, bool isProxy = true)
        {
            using (var session = SessionFactoryContainer.Current.GetByName("default").OpenSession())
            using (var transaction = session.BeginTransaction())
            {
                try
                {
                    return isProxy ? session.Get<Empresa>(empresaId) : session.Load<Empresa>(empresaId);
                }
                catch
                {
                    throw new FactoringException(KeyMessages.Empresa.EmpresaErroAoObterEmpresa);
                }
            }
        }

        public Empresa GetEmpresaByDocumento(string documento)
        {
            using (var session = SessionFactoryContainer.Current.GetByName("default").OpenSession())
            using (var transaction = session.BeginTransaction())
            {
                try
                {
                    return session.Query<Empresa>()
                                                .Where(x => x.Documento == documento)
                                                .FirstOrDefault();
                }
                catch
                {
                    throw new FactoringException(KeyMessages.Empresa.EmpresaErroAoObterEmpresa);
                }
            }
        }

        public void Salvar(Empresa empresa)
        {
            using (var session = SessionFactoryContainer.Current.GetByName("default").OpenSession())
            using (var transaction = session.BeginTransaction())
            {
                try
                {
                    session.Update(empresa);
                    transaction.Commit();
                }
                catch
                {
                    transaction.Rollback();
                    throw new FactoringException(KeyMessages.Empresa.EmpresaErroAoSalvarEmpresa);
                }
            }
        }

        public bool IsDocumentoUnique(string documento, int? empresaId = null)
        {
            using (var session = SessionFactoryContainer.Current.GetByName("default").OpenSession())
            using (var transaction = session.BeginTransaction())
            {
                try
                {
                    var query = session.Query<Empresa>()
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
}
