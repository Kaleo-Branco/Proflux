using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrgaSys.Server.Core.Model.Gerencia
{
    public class UsuarioProjetoGerenciaModel
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public string Email { get; set; }
        public string StatusDescription { get; set; }
        public decimal QtdeAtividadesAbertas { get; set; }
        public decimal QtdeAtividadesConcluidas { get; set; }
        public decimal QtdeAtividadesEmAtraso { get; set; }
        public decimal QtdeProjetosAtivos { get; set; }
    }
}
