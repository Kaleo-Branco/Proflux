using AutoMapper;
using OrgaSys.Server.Core.Domain.ValueObject;
using OrgaSys.Server.Core.Entidade.Movimentos;
using OrgaSys.Server.Core.Infra;
using OrgaSys.Server.Core.Model.Movimentos;

namespace OrgaSys.Server.AutoMapper
{
    public class MovimentosMapper : Profile
    {
        public MovimentosMapper()
        {
            // Mapeamentos de entidades de Movimentos
            // Adicione seus mapeamentos aqui

            CreateMap<Projeto, ProjetoRequestModel>()
               .ForMember(dest => dest.Situacao, opt => opt.MapFrom(src => src.Situacao.GetDescription()))
               .ForMember(dest => dest.Colunas, opt => opt.MapFrom(src => src.Colunas))
               .ReverseMap()
               .ForMember(
                            dest => dest.Situacao,
                            opt => opt.MapFrom(src =>
                                !string.IsNullOrEmpty(src.Situacao)
                                    ? Enum.Parse<SituacaoProjeto>(src.Situacao)
                                    : SituacaoProjeto.EmAndamento
                            )
                        );

            CreateMap<ColunaRequestModel, Coluna>()
               .ReverseMap();

            CreateMap<GerenteProjetoRequestModel, GerenteProjeto>()
                .ReverseMap();
        }
    }
}
