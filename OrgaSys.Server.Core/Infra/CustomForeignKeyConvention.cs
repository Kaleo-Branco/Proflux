using FluentNHibernate.Conventions.Instances;
using FluentNHibernate.Conventions;
using FluentNHibernate;
using System;
using System.Collections.Generic;

namespace OrgaySys.Server.Core.Infra
{
    public class CustomForeignKeyConvention : ForeignKeyConvention
    {
        public static IList<IMappingProvider> Mappings = new List<IMappingProvider>();

        protected override string GetKeyName(Member property, Type type)
        {
            if (property == null)
                return type.Name + "Id";
            return property.Name + "Id";
        }

        public class CustomReferenceConvention : IReferenceConvention
        {
            public void Apply(IManyToOneInstance instance)
            {
                instance.ForeignKey(string.Format("FK_{0}_{1}", instance.EntityType.Name, instance.Name));
            }
        }

        public class CustomStringPropertyConvention : IPropertyConvention
        {
            public void Apply(IPropertyInstance instance)
            {
                if (instance.Property.PropertyType == typeof(string))
                    instance.CustomType("AnsiString");

                if (instance.Property.PropertyType == typeof(Enum))
                    instance.CustomType("AnsiString");
            }
        }
    }
}
