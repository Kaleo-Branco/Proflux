using NHibernate;
using OrgaSys.Server.Core.Domain.ValueObject;
using OrgaSys.Server.Core.Entidade.Sistema;
using OrgaSys.Server.Core.Infra;
using OrgaSys.Server.Repository.Repositories.Infra;

namespace OrgaSys.Server.Repository.Repositories.Sistema
{
    public class PermissaoGrupoRepository : NHibernateRepositorio<PermissaoGrupo>, IPermissaoGrupoRepository
    {
        private readonly IPermissaoRepository _permissaoRepositorio;
        private readonly IGrupoRepository _grupoRepositorio;

        public PermissaoGrupoRepository(ISessionProvider sessionProvider,IPermissaoRepository permissaoRepositorio, IGrupoRepository grupoRepositorio) : base(sessionProvider)
        {
            _permissaoRepositorio = permissaoRepositorio;
            _grupoRepositorio = grupoRepositorio;
        }        
    }
}
