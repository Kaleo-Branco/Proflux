using Org.BouncyCastle.Asn1.Ocsp;
using Microsoft.Extensions.DependencyInjection;

namespace OrgaSys.Server.Core.Infra
{
    /// <summary>
    /// Métodos de extensão para facilitar o uso do AutoMapper na aplicação.
    /// Permite mapear objetos de um tipo para outro de forma simplificada.
    /// </summary>
    public static class AutoMapperExtensionsMethods
    {
        /// <summary>
        /// Mapeia o objeto de origem para um novo objeto do tipo de destino.
        /// Utiliza a instância de IAutoMapperToMapperMethods registrada no container de DI.
        /// </summary>
        /// <typeparam name="TDestination">Tipo de destino do mapeamento.</typeparam>
        /// <param name="source">Objeto de origem.</param>
        /// <returns>Nova instância do tipo de destino com os dados mapeados.</returns>
        public static TDestination ToMapper<TDestination>(this object source)
        {
            var mapper = ResolveMapper();
            return mapper.ToMapper<TDestination>(source);
        }

        /// <summary>
        /// Mapeia o objeto de origem para um objeto de destino já existente.
        /// Útil para atualizar instâncias existentes com novos dados.
        /// </summary>
        /// <typeparam name="TSource">Tipo do objeto de origem.</typeparam>
        /// <typeparam name="TDestination">Tipo do objeto de destino.</typeparam>
        /// <param name="source">Objeto de origem.</param>
        /// <param name="destination">Objeto de destino a ser atualizado.</param>
        /// <returns>O próprio objeto de destino, atualizado com os dados do source.</returns>
        public static TDestination ToMapper<TSource, TDestination>(this TSource source, TDestination destination)
        {
            var mapper = ResolveMapper();
            return mapper.ToMapper(source, destination);
        }

        /// <summary>
        /// Resolve a instância de IAutoMapperToMapperMethods a partir do ServiceLocator.
        /// Isso permite acessar o serviço de mapeamento configurado na aplicação.
        /// </summary>
        /// <returns>Instância de IAutoMapperToMapperMethods.</returns>
        private static IAutoMapperToMapperMethods ResolveMapper()
        {
            var provider = ServiceLocator.Instance;
            return provider.GetRequiredService<IAutoMapperToMapperMethods>();
        }
    }
}
