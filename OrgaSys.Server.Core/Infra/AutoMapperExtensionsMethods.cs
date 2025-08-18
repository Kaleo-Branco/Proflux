using Org.BouncyCastle.Asn1.Ocsp;
using Microsoft.Extensions.DependencyInjection;

namespace OrgaSys.Server.Core.Infra
{
    public static class AutoMapperExtensionsMethods
    {
        public static TDestination ToMapper<TDestination>(this object source)
        {
            var mapper = ResolveMapper();
            return mapper.ToMapper<TDestination>(source);
        }

        public static TDestination ToMapper<TSource, TDestination>(this TSource source, TDestination destination)
        {
            var mapper = ResolveMapper();
            return mapper.ToMapper(source, destination);
        }

        private static IAutoMapperToMapperMethods ResolveMapper()
        {
            var provider = ServiceLocator.Instance;
            return provider.GetRequiredService<IAutoMapperToMapperMethods>();
        }
    }
}
