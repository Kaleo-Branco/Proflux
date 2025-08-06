using FluentNHibernate.Mapping;
using OrgaySys.Server.Core.Entidade.Sistema;
using OrgaySys.Server.Core.Infra;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
                .Not.Nullable();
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
                .Not.Nullable();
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
