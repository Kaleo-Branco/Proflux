using FluentNHibernate.Mapping;
using NHibernate.Type;
using OrgaSys.Server.Core.Domain.ValueObject;
using OrgaSys.Server.Core.Entidade.Sistema;
using OrgaSys.Server.Core.Infra;

namespace OrgaSys.Server.Repository.Mappings.Sistema
{
    [DefaultMapping]
    public class UsuarioMap : ClassMap<Usuario>
    {
        public UsuarioMap()
        {
            Id(x => x.Id)
                .GeneratedBy.Identity();
            Map(x => x.Nome)
                .Length(255)
                .Not.Nullable();
            Map(x => x.Apelido)
                .Length(50)
                .Not.Nullable();
            Map(x => x.Documento)
                .Length(50)
                .Not.Nullable();
            Map(x => x.Funcao)
                .Length(70)
                .Nullable();
            Map(x => x.Email)
                .Length(150)
                .Not.Nullable();
            HasManyToMany(x => x.Grupos)
                .Table("UsuarioGrupo")
                .Fetch.Select()
                .LazyLoad();
            Map(x => x.Telefone)
                .Length(20)
                .Nullable();
            Map(x => x.Celular)
                .Length(20)
                .Nullable();
            Map(x => x.Endereco)
                .Length(255)
                .Nullable();
            Map(x => x.Cep)
                .Length(10)
                .Nullable();
            Map(x => x.Numero)
                .Length(10)
                .Nullable();
            Map(x => x.Cidade)
                .Length(50)
                .Nullable();
            Map(x => x.Uf)
                .Length(50)
                .Nullable();
            Map(x => x.Bairro)
                .Length(255)
                .Nullable();
            Map(x => x.Observacao)
                .CustomSqlType("VARCHAR(MAX)")
                .Nullable();
            References(x => x.Empresa)
                .Column("EmpresaId")
                .LazyLoad();
            Map(x => x.DataCadastro)
                .Default("GETDATE()")
                .Not.Insert()
                .Not.Update();
            Map(x => x.DataNascimento)
                .Not.Nullable()
                .CustomSqlType("DATE");
            Map(x => x.Senha)
                .CustomSqlType("VARCHAR(MAX)")
                .Not.Nullable();
            Map(x => x.SaltSenha)
                .CustomSqlType("VARCHAR(MAX)")
                .Not.Nullable();
            Map(x => x.IsDeletado)
                .Not.Nullable()
                .Default("0");
            Map(x => x.IsAtivo)
                .Not.Nullable()
                .Default("1");
            Map(x => x.Status)
                .CustomType<EnumStringType<StatusUsuario>>()
                .Not.Nullable()
                .Default("Ativo");
            Map(x => x.IsAdmin)
                .ReadOnly();
            Map(x => x.IsSolicitarNovaSenha)
                .Not.Nullable()
                .Default("0");
            Map(x => x.CodigoConfirmacaoSenha)
                .Nullable();
            Map(x => x.DataExpiracaoCodigoConfirmacaoSenha)
                .Nullable();
            Map(x => x.Aceite)
                .Not.Nullable()
                .Default("0");
            Version(x => x.Versao);
            Where($"{nameof(Usuario.IsDeletado)} = 0");
        }
    }
}
