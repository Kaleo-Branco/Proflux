namespace OrgaSys.Server.Model.Sistema
{
    public class VincularUsuariosGrupoRequest
    {
        public int GrupoId { get; set; }
        public List<int> UsuarioIds { get; set; }
    }
}
