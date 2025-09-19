using System.ComponentModel.DataAnnotations;

namespace OrgaSys.Server.Model.Sistema
{
    public class PermissaoRequest
    {
        [Required]
        public int EmpresaId { get; set; }
        [Required]
        public int GrupoId { get; set; }
        [Required]
        public List<PermissaoDataPair> Permissoes { get; set; }

        public class PermissaoDataPair
        {
            public int Id { get; set; }
            public string Valor { get; set; }
        }
    }
}
