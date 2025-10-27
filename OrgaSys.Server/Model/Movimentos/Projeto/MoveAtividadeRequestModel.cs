namespace OrgaSys.Server.Model.Movimentos.Projeto
{
    public class MoveAtividadeRequestModel
    {
        public int AtividadeId { get; set; }
        public int FromColumnId { get; set; }
        public int ToColumnId { get; set; }
        public int NewIndex { get; set; }
        public int ProjetoId { get; set; }
    }
}
