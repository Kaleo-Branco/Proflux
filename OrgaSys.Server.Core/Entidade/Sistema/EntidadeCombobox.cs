namespace OrgaSys.Server.Core.Entidade.Sistema
{
    public abstract class EntidadeCombobox
    {
        public virtual int Id { get; set; }
        public virtual string Text { get; set; }
        public virtual object AdditionalData { get; set; }
    }
}
