-- ==============================================================================
-- US 13 Sistema: Criar cadastro de Usuário e Criação do banco Tenant no BackEnd
-- ==============================================================================
ALTER TABLE Usuario ADD IsSolicitarNovaSenha BIT DEFAULT(0)
GO