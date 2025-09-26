-- ===========================================
-- Criando código de validão de email e senha
-- ===========================================
ALTER TABLE Usuario ADD CodigoConfirmacaoSenha INT NULL
ALTER TABLE Usuario ADD DataExpiracaoCodigoConfirmacaoSenha DATETIME NULL