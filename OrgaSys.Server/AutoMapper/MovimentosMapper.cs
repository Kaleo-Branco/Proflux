using AutoMapper;
using OrgaSys.Server.Controllers.Movimento;
using OrgaSys.Server.Core.Domain.ValueObject;
using OrgaSys.Server.Core.Entidade.Movimentos;
using OrgaSys.Server.Core.Infra;
using OrgaSys.Server.Core.Model.Movimentos;
using OrgaSys.Server.Model.Movimentos;
using OrgaSys.Server.Model.Movimentos.Projeto;
using System;
using System.Collections.Generic;
using System.Linq;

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
                .ForMember(dest => dest.GerenteProjeto, src => src.MapFrom(x => x.Gerentes))
                .ForMember(dest => dest.ParticipanteProjeto, src => src.MapFrom(x => x.Participantes))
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

            CreateMap<GerenteProjeto, GerenteProjetoModel>()
                .ForMember(dest => dest.ProjetoId, src => src.MapFrom(x => x.Projeto.Id));

            CreateMap<ParticipanteProjeto, ParticipanteProjetoModel>()
                .ForMember(dest => dest.EmpresaId, opt => opt.MapFrom(src => src.EmpresaId))
                .ForMember(dest => dest.EntidadeId, opt => opt.MapFrom(src => src.EntidadeId))
                .ForMember(dest => dest.TipoEntidade, opt => opt.MapFrom(src => src.TipoEntidade.GetDescription()))
                .ForMember(dest => dest.ProjetoId, opt => opt.MapFrom(src => src.Projeto != null ? src.Projeto.Id : 0));

            CreateMap<Participante, ParticipanteProjeto>()
                .ForMember(dest => dest.EmpresaId, opt => opt.MapFrom(src => src.EmpresaId))
                .ForMember(dest => dest.EntidadeId, opt => opt.MapFrom(src => src.EntidadeId))
                .ForMember(dest => dest.TipoEntidade, opt => opt.MapFrom(src =>
                    !string.IsNullOrEmpty(src.TipoEntidade)
                        ? Enum.Parse<TipoEntidade>(src.TipoEntidade)
                        : TipoEntidade.Usuario
                ))
                .ForMember(dest => dest.Projeto, opt => opt.Ignore())
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.Versao, opt => opt.Ignore());

            CreateMap<AtividadeRequestModel, Atividade>()
                .ForMember(dest => dest.Titulo, opt => opt.MapFrom(src => src.Titulo))
                .ForMember(dest => dest.Descricao, opt => opt.MapFrom(src => src.Descricao))
                .ForMember(dest => dest.CriteriosAvaliacao, opt => opt.MapFrom(src => src.CriteriosAvaliacao))
                .ForMember(dest => dest.AtividadePai, opt => opt.MapFrom(src => src.AtividadePaiId.HasValue ? new Atividade { Id = src.AtividadePaiId.Value } : null))
                .ForMember(dest => dest.Situacao, opt => opt.MapFrom(src => !string.IsNullOrEmpty(src.Situacao) ? Enum.Parse<SituacaoAtividade>(src.Situacao) : (SituacaoAtividade?)null))
                .ForMember(dest => dest.Pontuacao, opt => opt.MapFrom(src => src.Pontuacao))
                .ForMember(dest => dest.UsuarioResponsavelId, opt => opt.MapFrom(src => src.UsuarioResponsavelId))
                .ForMember(dest => dest.Ordem, opt => opt.MapFrom(src => src.Ordem))
                .ForMember(dest => dest.ColunaId, opt => opt.MapFrom(src => src.ColunaId))
                .ForMember(dest => dest.ProjetoId, opt => opt.MapFrom(src => src.ProjetoId))
                .ReverseMap()
                .ForMember(dest => dest.Situacao, opt => opt.MapFrom(src => src.Situacao.HasValue ? src.Situacao.Value.ToString() : null))
                .ForMember(dest => dest.AtividadePaiId, opt => opt.MapFrom(src => src.AtividadePai != null ? (int?)src.AtividadePai.Id : null));

            CreateMap<Atividade, AtividadeModel>()
                .ForMember(dest => dest.Titulo, opt => opt.MapFrom(src => src.Titulo))
                .ForMember(dest => dest.Descricao, opt => opt.MapFrom(src => src.Descricao))
                .ForMember(dest => dest.CriteriosAvaliacao, opt => opt.MapFrom(src => src.CriteriosAvaliacao))
                .ForMember(dest => dest.Pontuacao, opt => opt.MapFrom(src => src.Pontuacao))
                .ForMember(dest => dest.Situacao, opt => opt.MapFrom(src => src.Situacao.HasValue ? src.Situacao.Value.ToString() : null))
                .ForMember(dest => dest.SituacaoDescription, opt => opt.MapFrom(src => src.Situacao.HasValue ? src.Situacao.Value.GetDescription() : null))
                .ForMember(dest => dest.Prioridade, opt => opt.MapFrom(src => src.Prioridade.ToString()))
                .ForMember(dest => dest.PrioridadeDescription, opt => opt.MapFrom(src => src.Prioridade.GetDescription()))
                .ForMember(dest => dest.Ordem, opt => opt.MapFrom(src => src.Ordem ?? 0))
                .ForMember(dest => dest.ColunaId, opt => opt.MapFrom(src => src.ColunaId))
                .ForMember(dest => dest.ProjetoId, opt => opt.MapFrom(src => src.ProjetoId))
                .ForMember(dest => dest.EmpresaId, opt => opt.MapFrom(src => src.EmpresaId))
                .ForMember(dest => dest.UsuarioCriacaoId, opt => opt.MapFrom(src => src.UsuarioCriacaoId))
                .ForMember(dest => dest.UsuarioResponsavelId, opt => opt.MapFrom(src => src.UsuarioResponsavelId))
                .ForMember(dest => dest.DataPrazo, opt => opt.MapFrom(src => src.DataPrazo))
                .ForMember(dest => dest.DataCriacao, opt => opt.MapFrom(src => src.DataCriacao))
                .ForMember(dest => dest.IsDeletado, opt => opt.MapFrom(src => src.IsDeletado))
                .ForMember(dest => dest.DataDelecao, opt => opt.MapFrom(src => src.DataDelecao))
                .ForMember(dest => dest.DataConclusao, opt => opt.MapFrom(src => src.DataConclusao))
                .ForMember(dest => dest.UsuarioDelecaoId, opt => opt.MapFrom(src => src.UsuarioDelecaoId));

            CreateMap<ColunaUpdateRequest, Coluna>()
                .ReverseMap();

            CreateMap<ColunaCreateRequest, Coluna>()
                .ReverseMap();

            CreateMap<ProjetoUpdateModel, Projeto>()
                .ForMember(dest => dest.Gerentes, opt => opt.Ignore())
                .ReverseMap();
        }
    }
}
