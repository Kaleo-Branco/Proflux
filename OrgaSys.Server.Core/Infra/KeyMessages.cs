namespace OrgaSys.Server.Core.Infra
{
    public static class KeyMessages
    {
        #region Utils
        public static class Utils
        {
            public const string IdNãoInformado = "É obrigatório informar o ID.";
        }

        #endregion

        #region Usuario

        public static class  Usuario
        {
            public const string ErroObterUsuario = "Erro ao obter o usuário.";
            public const string EmailSenhaInvalidos = "Email ou senha inválidos.";
            public const string UsuarioNaoInformado = "É obrigatório informar o usuário.";
            public const string ErroAoDeletarUsuario = "Erro ao deletar o usuário.";
            public const string ErroAoAtivarInativarUsuario = "Erro ao ativar/inativar o usuário.";
        }

        #endregion

        #region Grupo
        public static class Grupo
        {
            public const string GrupoNaoEncontrado = "Grupo não encontrado.";
            public const string GrupoInativo = "Grupo inativo.";
            public const string GrupoObrigatorioInformar = "É obrigatório informar o grupo.";
            public const string GrupoSemNomeInformado = "É obrigatório informar o nome do grupo.";
            public const string GrupoErroAoCriar = "Erro ao criar o grupo.";
            public const string GrupoErroAoObterGrupo = "Erro ao obter o grupo.";
            public const string GrupoErroAoAtualizar = "Erro ao atualizar o grupo.";
        }

        #endregion

        #region Empresa

        public static class Empresa
        {
            public const string EmpresaErroAoObterEmpresa = "Erro ao obter a empresa.";
            public const string EmpresaErroAoSalvarEmpresa = "Erro ao salvar a empresa.";
            public const string EmpresaNaoEncontrada = "Empresa não encontrada.";
        }

        #endregion

        #region Permissao
        public static class Permissao
        {
            public const string PermissaoErroAoObterPermissoes = "Erro ao obter as permissões.";
            public const string PermissaoErroAoSalvarPermissoes = "Erro ao salvar as permissões.";
            public const string PermissaoErroAoExcluirPermissoes = "Erro ao excluir as permissões.";
        }

        #endregion
    }
}