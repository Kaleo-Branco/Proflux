using OrgaSys.Server.Core.Entidade.Utility;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrgaSys.Server.Core.Model.Sistema
{
    public class UsuarioModel : EntidadeBase<int>
    {
        public string Empresa { get; set; }
        public int EmpresaId { get; set; }
        public string Nome { get; set; }
        public string Sobrenome { get; set; }
        public string Apelido { get; set; }
        public string Documento { get; set; }
        public string Email { get; set; }
        public string Telefone { get; set; }
        public string Celular { get; set; }
        public string Funcao { get; set; }
        public string Status { get; set; }
        public string StatusDescription { get; set; }
        public IList<GrupoModel> Grupos { get; set; }
        public string Endereco { get; set; }
        public string Cep { get; set; }
        public string Numero { get; set; }
        public string Cidade { get; set; }
        public string Uf { get; set; }
        public string Bairro { get; set; }
        public string Observacao { get; set; }
        public DateTime? DataNascimento { get; set; }
    }
}
