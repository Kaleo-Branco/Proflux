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


            CreateMap<Projeto, ProjetoListModel>()
                .ForMember(dest => dest.NomeProjeto, src => src.MapFrom(x => x.Titulo))
                .ForMember(dest => dest.Descricao, src => src.MapFrom(x => x.Descricao))
                .ForMember(dest => dest.Situacao, src => src.MapFrom(x => x.Situacao))
                .ForMember(dest => dest.SituacaoDescricao, src => src.MapFrom(x => x.Situacao.GetDescription()))
                .ForMember(dest => dest.Progresso, src => src.MapFrom(x => x.SomaPontuacao.HasValue && x.SomaPontuacao.Value > 100 ? 100 : x.SomaPontuacao ?? 0))
                .ForMember(dest => dest.GerentesProjeto, src => src.MapFrom(x => x.Gerentes));

            CreateMap<GerenteProjeto, GerenteProjetoListModel>();

            CreateMap<ColunaRequestModel, Coluna>()
               .ReverseMap();

            CreateMap<GerenteProjetoRequestModel, GerenteProjeto>()
                .ReverseMap();

            CreateMap<Projeto, ProjetoModel>()
                .ForMember(dest => dest.Situacao, src => src.MapFrom(x => x.Situacao))
                .ForMember(dest => dest.SituacaoDescricao, src => src.MapFrom(x => x.Situacao.GetDescription()));

            CreateMap<Coluna, ColunaModel>()
                .ForMember(dest => dest.ProjetoId, src => src.MapFrom(x => x.Projeto.Id));
        }
    }
}
