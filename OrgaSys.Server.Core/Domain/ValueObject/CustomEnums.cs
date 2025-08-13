using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrgaySys.Server.Core.Domain.ValueObject
{
    class CustomEnums
    {
        public enum TipoPessoa
        {
            Fisica,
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
    }
}
