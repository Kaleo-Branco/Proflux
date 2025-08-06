using NHibernate;
using NHibernate.Metadata;
using NHibernate.Persister.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrgaSys.Server.Repository.Infra;

public class SessionFactory
{
    public static ISessionFactory For<T>()
    {
        ISessionFactory ret = null;
        SessionFactoryContainer.Current.SessionFactories.ToList().ForEach(delegate (KeyValuePair<string, ISessionFactory> factory)
        {
            if (ret == null)
            {
                factory.Value.GetAllClassMetadata().ToList().ForEach(delegate (KeyValuePair<string, IClassMetadata> keyValuePair)
                {
                    if (keyValuePair.Value is AbstractEntityPersister abstractEntityPersister && abstractEntityPersister.EntityType.ReturnedClass == typeof(T))
                    {
                        ret = factory.Value;
                    }
                });
            }
        });
        return ret;
    }
}

