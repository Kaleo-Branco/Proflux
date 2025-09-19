using FluentNHibernate.Conventions.Instances;
using FluentNHibernate.Conventions;
using FluentNHibernate;
using System;
using System.Collections.Generic;

namespace OrgaSys.Server.Core.Infra
{
    /// <summary>
    /// Conventions personalizadas para o FluentNHibernate, padronizando nomes de chaves estrangeiras
    /// e tipos de propriedades em mappings da aplicação.
    /// </summary>
    public class CustomForeignKeyConvention : ForeignKeyConvention
    {
        /// <summary>
        /// Lista estática para armazenar providers de mapping, caso seja necessário acessar os mappings registrados.
        /// </summary>
        public static IList<IMappingProvider> Mappings = new List<IMappingProvider>();

        /// <summary>
        /// Define o padrão de nomenclatura para chaves estrangeiras.
        /// Se a propriedade for nula, utiliza o nome do tipo seguido de "Id".
        /// Caso contrário, utiliza o nome da propriedade seguido de "Id".
        /// </summary>
        /// <param name="property">Propriedade de navegação (pode ser nula).</param>
        /// <param name="type">Tipo da entidade referenciada.</param>
        /// <returns>Nome da chave estrangeira.</returns>
        protected override string GetKeyName(Member property, Type type)
        {
            if (property == null)
                return type.Name + "Id";
            return property.Name + "Id";
        }

        /// <summary>
        /// Convention personalizada para referências (chaves estrangeiras) em entidades.
        /// Define o nome da constraint de chave estrangeira no banco de dados no formato "FK_{Entidade}_{Propriedade}".
        /// </summary>
        public class CustomReferenceConvention : IReferenceConvention
        {
            public void Apply(IManyToOneInstance instance)
            {
                instance.ForeignKey(string.Format("FK_{0}_{1}", instance.EntityType.Name, instance.Name));
            }
        }

        /// <summary>
        /// Convention personalizada para propriedades do tipo string e enum.
        /// Define que propriedades string e enum devem ser mapeadas como "AnsiString" no banco de dados.
        /// </summary>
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
