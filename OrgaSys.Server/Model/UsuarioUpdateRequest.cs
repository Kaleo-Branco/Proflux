namespace OrgaSys.Server.Model
{
    public class UsuarioUpdateRequest
    {
        public string Nome { get; set; }
        public string? Apelido { get; set; }
        public string Documento { get; set; }
        public string? Funcao { get; set; }
        public string Email { get; set; }
        public string? Telefone { get; set; }
        public string? Celular { get; set; }
        public string? Endereco { get; set; }
        public string? Cep { get; set; }
        public string? Numero { get; set; }
        public string? Cidade { get; set; }
        public string? Uf { get; set; }
        public string? Bairro { get; set; }
        public string? Observacao { get; set; }
        public DateTime? DataNascimento { get; set; }
        public IList<int> GrupoIds { get; set; }
    }
}
