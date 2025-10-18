namespace OrgaSys.Server.Core.Domain.ValueObject
{
    public static class PermissionKey
    {
        public static class Movimentos
        {
            public const string Principal = "MOV";
            public static class  Projeto
            {
                public const string Principal = "MOV.PROJETO";
                public const string Adicionar = "MOV.PROJETO_C";
                public const string Ver = "MOV.PROJETO_R";
                public const string Editar = "MOV.PROJETO_U";
                public const string Deletar = "MOV.PROJETO_D";
            }
        }

        public static class Gerentencia
        {
            public const string Principal = "GERENTE";
        }
    }
}
