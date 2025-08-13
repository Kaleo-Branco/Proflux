using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrgaSys.Server.Core.Domain.ValueObject
{
    public enum TipoPessoa
    {
        [Description("Pessoa Fisíca")]
        Fisica,
        [Description("Pessoa Jurídica")]
        Juridica
    }

    public enum TipoNaturezaJuricia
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
}
