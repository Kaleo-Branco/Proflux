namespace OrgaSys.Server.Core.Infra
{
    public interface IAutoMapperToMapperMethods
    {
        TDestination ToMapper<TDestination>(object source);
        TDestination ToMapper<TSource, TDestination>(TSource source, TDestination destination);
    }
}
