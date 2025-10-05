namespace OrgaSys.Server.Core.Model.Sistema
{
    public class UsuarioResponseModel
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public string Documento { get; set; }
        public string Funcao { get; set; }
        public string Email { get; set; }
        public string Situacao { get; set; }
    }
}
