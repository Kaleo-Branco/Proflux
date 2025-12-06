using System.ComponentModel;

namespace OrgaSys.Server.Core.Domain.ValueObject
{
    public enum DatabaseType
    {
        Default,
        Tenant
    }
    public enum TipoPessoa
    {
        [Description("Pessoa Fisíca")]
        Fisica,
        [Description("Pessoa Jurídica")]
        Juridica
    }

    public enum NaturezaJuridica
    {
        MEI,
        EI,
        EIRLI,
        SLU,
        LTDA,
        SA,
        SS,
        Cooperativa,
        [Description("Associação / ONG")]
        AssociacaoONG,
    }

    public enum EstadosBrasil
    {
        [Description("Acre")]
        AC,
        [Description("Alagoas")]
        AL,
        [Description("Amapá")]
        AP,
        [Description("Amazonas")]
        AM,
        [Description("Bahia")]
        BA,
        [Description("Ceará")]
        CE,
        [Description("Distrito Federal")]
        DF,
        [Description("Espírito Santo")]
        ES,
        [Description("Goiás")]
        GO,
        [Description("Maranhão")]
        MA,
        [Description("Mato Grosso")]
        MT,
        [Description("Mato Grosso do Sul")]
        MS,
        [Description("Minas Gerais")]
        MG,
        [Description("Pará")]
        PA,
        [Description("Paraíba")]
        PB,
        [Description("Paraná")]
        PR,
        [Description("Pernambuco")]
        PE,
        [Description("Piauí")]
        PI,
        [Description("Rio de Janeiro")]
        RJ,
        [Description("Rio Grande do Norte")]
        RN,
        [Description("Rio Grande do Sul")]
        RS,
        [Description("Rondônia")]
        RO,
        [Description("Roraima")]
        RR,
        [Description("Santa Catarina")]
        SC,
        [Description("São Paulo")]
        SP,
        [Description("Sergipe")]
        SE,
        [Description("Tocantins")]
        TO
    }

    public enum TipoUsuario
    {
        [Description("Usuário")]
        Usuario
    }

    public enum TipoPermissao
    {
        Modulo,
        Submenu,
        Cadastro,
        Relatorio,
        Outros,
        Crud,
        Campo
    }

    public enum StatusUsuario
    {
        [Description("Bloqueado")]
        Bloqueado,
        [Description("Inativo")]
        Inativo,
        [Description("Ativo")]
        Ativo
    }

    public enum SituacaoProjeto
    {
        [Description("Em Andamento")]
        EmAndamento,
        [Description("Concluído")]
        Concluido,
        Pausado,
        Cancelado
    }

    public enum SituacaoAtividade
    {
        [Description("A Fazer")]
        AFazer,
        [Description("Em Progresso")]
        EmProgresso,
        [Description("Concluído")]
        Concluido,
        Bloqueado,
        Atraso
    }

    public enum  TipoEntidade
    {
        Usuario,
        GrupoPermissa,
    }

    public enum TipoDataGerencia
    {
        [Description("Data Criação da Atividade")]
        DataCriacao,
        [Description("Data Prazo da Atividade")]
        DataPrazo
    }

    public enum PriotidadeTarefa
    {
        Baixa,
        Media,
        Alta,
        Urgente
    }

    public enum TipoDataProjeto
    {
        [Description("Data Criação")]
        DataCriacao,
        [Description("Data Inicio")]
        DataInicio,
        [Description("Data Conclusão")]
        DataConclusao
    }

    public enum TipoDataAtividade
    {
        [Description("Data Criação")]
        DataCriacao,
        [Description("Data Prazo")]
        DataPrazo,
        [Description("Data Conclusão")]
        DataConclusao
    }

    public enum TipoCampoConfiguracao
    {
        JSON,
        STRING,
        INT,
        BOOL,
        NONE,
        DECIMAL
    }

    public enum TipoConfig
    {
        Sistema,
        Projeto
    }
}