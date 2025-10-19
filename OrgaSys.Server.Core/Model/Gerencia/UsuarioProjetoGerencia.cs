using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrgaSys.Server.Core.Model.Gerencia
{
    public class UsuarioProjetoGerencia
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public string Email { get; set; }
        public string StatusDescription { get; set; }
        public int QtdeAtividadesAbertas { get; set; }
        public int QtdeAtividadesConcluidas { get; set; }
        public int QtdeAtividadesEmAtraso { get; set; }
        public decimal MediaPontosProjeto { get; set; }
        public decimal TotalPontosProjeto { get; set; }
        public decimal PercentualResponsavelConclusaoProjeto { get; set; }
    }
}
