using AutoMapper;

namespace OrgaSys.Server.Core.Infra
{
    /// <summary>
    /// Implementação de métodos utilitários para mapeamento de objetos usando AutoMapper.
    /// Centraliza o uso do AutoMapper para facilitar a conversão entre tipos de objetos na aplicação.
    /// </summary>
    public class AutoMapperToMapperMethods : IAutoMapperToMapperMethods
    {
        private readonly IMapper _mapper;

        /// <summary>
        /// Injeta a instância do AutoMapper (IMapper) configurada na aplicação.
        /// </summary>
        public AutoMapperToMapperMethods(IMapper mapper)
        {
            _mapper = mapper;
        }

        /// <summary>
        /// Mapeia um objeto de origem para um novo objeto do tipo de destino.
        /// Utiliza o AutoMapper para realizar a conversão.
        /// </summary>
        /// <typeparam name="TDestination">Tipo de destino do mapeamento.</typeparam>
        /// <param name="source">Objeto de origem.</param>
        /// <returns>Nova instância do tipo de destino com os dados mapeados.</returns>
        public TDestination ToMapper<TDestination>(object source)
        {
            return _mapper.Map<TDestination>(source);
        }

        /// <summary>
        /// Mapeia um objeto de origem para um objeto de destino já existente.
        /// Útil para atualizar instâncias existentes com novos dados.
        /// </summary>
        /// <typeparam name="TSource">Tipo do objeto de origem.</typeparam>
        /// <typeparam name="TDestination">Tipo do objeto de destino.</typeparam>
        /// <param name="source">Objeto de origem.</param>
        /// <param name="destination">Objeto de destino a ser atualizado.</param>
        /// <returns>O próprio objeto de destino, atualizado com os dados do source.</returns>
        public TDestination ToMapper<TSource, TDestination>(TSource source, TDestination destination)
        {
            return _mapper.Map(source, destination);
        }
    }
}
