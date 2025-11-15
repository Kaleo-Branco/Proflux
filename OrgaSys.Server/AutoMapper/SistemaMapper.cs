using AutoMapper;
using OrgaSys.Server.Core.Entidade.Sistema;
using OrgaSys.Server.Core.Infra;
using OrgaSys.Server.Core.Model.Sistema;
using OrgaSys.Server.Model;
using OrgaSys.Server.Model.Sistema;

namespace OrgaSys.Server.AutoMapper
{
    public class SistemaMapper : Profile
    {
        public SistemaMapper()
        {
            // Mapeamentos de entidades do Sistema
            CreateMap<Grupo, GrupoModel>()
                .ForMember(dest => dest.TipoGrupo, opt => opt.MapFrom(src => src.TipoGrupo.GetDescription()))
                .ReverseMap()
                .ForMember(dest => dest.TipoGrupo, opt => opt.Ignore());

            CreateMap<GrupoRequest, Grupo>();

            CreateMap<Usuario, UsuarioModel>()
               .ForMember(dest => dest.Empresa, scr => scr.MapFrom(u => $"{u.Empresa.Id} - {u.Empresa.RazaoSocial}"))
               .ForMember(dest => dest.Status, scr => scr.MapFrom(u => u.Status.ToString()))
               .ForMember(dest => dest.StatusDescription, scr => scr.MapFrom(u => u.Status.GetDescription()))
               .ReverseMap()
               .ForMember(dest => dest.Empresa, scr => scr.Ignore())
               .ForMember(dest => dest.Status, scr => scr.Ignore());

            CreateMap<Usuario, UsuarioResponseModel>()
                .ForMember(dest => dest.Situacao, scr => scr.MapFrom(u => u.Status.GetDescription()))
                .ForMember(dest => dest.Documento, scr => scr.MapFrom(u => u.Documento.FormataCpfCnpj()));

            CreateMap<Empresa, EmpresaModel>()
                .ForMember(dest => dest.TipoPessoa, opt => opt.MapFrom(src => src.TipoPessoa.ToString()))
                .ForMember(dest => dest.TipoPessoaDescription, opt => opt.MapFrom(src => src.TipoPessoa.GetDescription()))
                .ForMember(dest => dest.NaturezaJuridica, opt => opt.MapFrom(src => src.NaturezaJuridica.ToString()))
                .ForMember(dest => dest.NaturezaJuridicaDescription, opt => opt.MapFrom(src => src.NaturezaJuridica.HasValue ? src.NaturezaJuridica.Value.GetDescription() : string.Empty))
                .ForMember(dest => dest.DataFundacao, opt => opt.MapFrom(src => src.DataFundacao.HasValue ? src.DataFundacao.Value.ToString("yyyy-MM-dd") : null))
                .ReverseMap()
                .ForMember(dest => dest.TipoPessoa, opt => opt.Ignore())
                .ForMember(dest => dest.NaturezaJuridica, opt => opt.Ignore());

            CreateMap<Usuario, UsuarioUpdateRequest>()
                .ReverseMap();

            CreateMap<Configuracao, ConfiguracaoModel>()
                .ForMember(dest => dest.TipoCampo, opt => opt.MapFrom(src => src.TipoCampo.GetDescription()))
                .ForMember(dest => dest.TipoConfig, opt => opt.MapFrom(src => src.TipoConfig.GetDescription()))
                .ReverseMap()
                .ForMember(dest => dest.TipoCampo, opt => opt.Ignore())
                .ForMember(dest => dest.TipoConfig, opt => opt.Ignore());
        }
    }
}
