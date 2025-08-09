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

        public enum TipoEmpresa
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
}
