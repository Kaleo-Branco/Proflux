namespace OrgaSys.Server.Core.Model.Movimentos
{
    public class AtividadeDashboard
    {
        public string Mes { get; set; }
        public int Ano { get; set; }
        public int TaskCompleted { get; set; }
        public int TaskLate { get; set; }
        public int TotalTask { get; set; }
    }
}