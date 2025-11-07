using AutoMapper;
using OrgaSys.Server.Core.Domain.ValueObject;
using OrgaSys.Server.Core.Entidade.Movimentos;
using OrgaSys.Server.Core.Entidade.Sistema;
using OrgaSys.Server.Core.Model.Sistema.ComboBox;

namespace OrgaSys.Server.AutoMapper
{
    public class ComboboxMapper : Profile
    {
        public ComboboxMapper()
        {
            CreateMap<Usuario, UsuarioCombobox>()
                .ForMember(dest => dest.Text, opt => opt.MapFrom(src => src.Nome))
                .ForMember(dest => dest.AdditionalData, opt => opt.MapFrom(src => new { id = src.Id, email = src.Email, tipoEntidade = TipoEntidade.Usuario.ToString() }))
                .ReverseMap();

            CreateMap<Grupo, GrupoCombobox>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.Text, opt => opt.MapFrom(src => src.Nome))
                .ForMember(dest => dest.AdditionalData, opt => opt.MapFrom(src => new { id = src.Id, nome = src.Nome, tipoEntidade = TipoEntidade.GrupoPermissa.ToString() }))
                .ReverseMap();

            CreateMap<ParticipanteProjeto, ParticipanteProjetoCombobox>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.Text, opt => opt.MapFrom(src => src.TipoEntidade))
                .ForMember(dest => dest.AdditionalData, opt => opt.MapFrom(src => new { entidadeId = src.EntidadeId, tipoEntidade = src.TipoEntidade }))
                .ReverseMap();
        }
    }
}
