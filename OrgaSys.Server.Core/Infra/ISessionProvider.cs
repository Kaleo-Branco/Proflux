using NHibernate;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrgaSys.Server.Core.Infra
{
    public interface ISessionProvider
    {
        ISession GetSession();
        ISession GetSessionForEntity<TEntity>();
    }
}
