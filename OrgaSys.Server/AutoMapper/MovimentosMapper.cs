using AutoMapper;
using OrgaSys.Server.Controllers.Movimento;
using OrgaSys.Server.Core.Domain.ValueObject;
using OrgaSys.Server.Core.Entidade.Movimentos;
using OrgaSys.Server.Core.Infra;
using OrgaSys.Server.Core.Model.Movimentos;
using OrgaSys.Server.Model.Movimentos;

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
                .ForMember(dest => dest.GerentesProjeto, src => src.MapFrom(x => x.Gerentes))
                .ForMember(dest => dest.Progresso, src => src.MapFrom(x =>
                    x.Situacao == SituacaoProjeto.Concluido
                        ? 100m
                        : (x.Atividades != null && x.Atividades.Count > 0
                            ? Math.Round(
                                (decimal)x.Atividades.Count(a => a.Situacao == SituacaoAtividade.Concluido) / x.Atividades.Count * 100, 2)
                            : 0m
                        )
                ));

            CreateMap<GerenteProjeto, GerenteProjetoListModel>();

            CreateMap<ColunaRequestModel, Coluna>()
               .ReverseMap();

            CreateMap<GerenteProjetoRequestModel, GerenteProjeto>()
                .ReverseMap();

            CreateMap<Projeto, ProjetoModel>()
                .ForMember(dest => dest.Situacao, src => src.MapFrom(x => x.Situacao))
                .ForMember(dest => dest.SituacaoDescricao, src => src.MapFrom(x => x.Situacao.GetDescription()))
                .ForMember(dest => dest.PorcentagemConcluido, src => src.MapFrom(x =>
                    x.Situacao == SituacaoProjeto.Concluido
                        ? 100m
                        : (x.Atividades != null && x.Atividades.Count > 0
                            ? Math.Round(
                                (decimal)x.Atividades.Count(a => a.Situacao == SituacaoAtividade.Concluido) / x.Atividades.Count * 100, 2)
                            : 0m
                        )
                ));

            CreateMap<Coluna, ColunaModel>()
                .ForMember(dest => dest.ProjetoId, src => src.MapFrom(x => x.Projeto.Id));

            CreateMap<Atividade, AtividadeModel>()
                .ForMember(dest => dest.Situacao, src => src.MapFrom(x => x.Situacao.HasValue ? x.Situacao.Value.ToString() : null))
                .ForMember(dest => dest.SituacaoDescription, src => src.MapFrom(x => x.Situacao.HasValue ? x.Situacao.Value.GetDescription() : null))
                .ForMember(dest => dest.ProjetoId, src => src.MapFrom(x => x.ProjetoId));

            CreateMap<Projeto, ProjetoGerenciaModel>()
                .ForMember(dest => dest.Situacao, src => src.MapFrom(x => x.Situacao.ToString()))
                .ForMember(dest => dest.SituacaoDescricao, src => src.MapFrom(x => x.Situacao.GetDescription()))
                .ForMember(dest => dest.Progresso, src => src.MapFrom(x =>
                    x.Situacao == SituacaoProjeto.Concluido
                        ? 100m
                        : (x.Atividades != null && x.Atividades.Count > 0
                            ? Math.Round(
                                (decimal)x.Atividades.Count(a => a.Situacao == SituacaoAtividade.Concluido) / x.Atividades.Count * 100, 2)
                            : 0m
                        )
                ))
                .ForMember(dest => dest.QtdeParticipantesProjetos, src => src.MapFrom(x => x.Participantes != null ? x.Participantes.Count : 0))
                .ForMember(dest => dest.SomaPontuacao, src => src.MapFrom(x => x.SomaPontuacao.HasValue ? x.SomaPontuacao.Value : 0))
                .ForMember(dest => dest.PrazoDecorrido, src => src.MapFrom(x =>
                    x.DataConclusao.HasValue
                        ? (x.DataConclusao.Value - x.DataCriacao).Days
                        : (DateTime.UtcNow - x.DataCriacao).Days
                ));
        }
    }
}
