using AutoMapper;

namespace OrgaSys.Server.Core.Infra
{
    public class AutoMapperToMapperMethods : IAutoMapperToMapperMethods
    {
        private readonly IMapper _mapper;

        public AutoMapperToMapperMethods(IMapper mapper)
        {
            _mapper = mapper;
        }

        public TDestination ToMapper<TDestination>(object source)
        {
            return _mapper.Map<TDestination>(source);
        }

        public TDestination ToMapper<TSource, TDestination>(TSource source, TDestination destination)
        {
            return _mapper.Map(source, destination);
        }
    }
}
