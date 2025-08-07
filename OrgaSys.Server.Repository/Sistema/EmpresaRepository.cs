using OrgaySys.Server.Core.Entidade.Sistema;
using System;
using System.Linq;
using OrgaSys.Server.Repository.Infra;

namespace OrgaSys.Server.Repository.Sistema
{
    public class EmpresaRepository : IEmpresaRepository
    {
        private readonly ISessionFactoryProvider _sessionFactoryProvider;

        public EmpresaRepository(ISessionFactoryProvider sessionFactoryProvider)
        {
            _sessionFactoryProvider = sessionFactoryProvider;
        }
        public Empresa GetById(int empresaId)
        {
            using (var session = _sessionFactoryProvider.OpenSession("default"))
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
    }
}
