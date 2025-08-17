using FluentNHibernate.Mapping;
using NHibernate.Type;
using OrgaSys.Server.Core.Domain.ValueObject;
using OrgaSys.Server.Core.Entidade.Sistema;
using OrgaSys.Server.Core.Infra;

namespace OrgaSys.Server.Repository.Mappings.Sistema
{
    [DefaultMapping]
    public class EmpresaMap : ClassMap<Empresa>
    {
        public EmpresaMap()
        {
            Id(x => x.Id)
                .GeneratedBy.Identity();
            Map(x => x.TipoPessoa)
                .Length(20)
                .Not.Nullable()
                .CustomType<EnumStringType<TipoPessoa>>();
            Map(x => x.NaturezaJuridica)
                .Length(50)
                .Nullable()
                .CustomType<EnumStringType<NaturezaJuridica>>();
            Map(x => x.RazaoSocial)
                .Length(255)
                .Not.Nullable();
            Map(x => x.NomeFantasia)
                .Length(255)
                .Not.Nullable();
            Map(x => x.Documento)
                .Length(50)
                .Not.Nullable();
            Map(x => x.InscricaoEstadual)
                .Length(50)
                .Nullable();
            Map(x => x.DataFundacao)
                .Nullable();
            Map(x => x.EmailEmpresa)
                .Length(150)
                .Nullable();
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
            Map(x => x.TenantName)
                .CustomSqlType("VARCHAR(MAX)")
                .Nullable();
            Map(x => x.IsDeletado)
                .Not.Nullable()
                .Default("0");
            Map(x => x.IsAtivo)
                .Not.Nullable()
                .Default("1");
            Map(x => x.DataCadastro)
                .Default("GETDATE()")
                .Not.Insert()
                .Not.Update();
            Version(x => x.Versao);
        }
    }
}