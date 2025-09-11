-- =================================================
-- Adicionar campo de usuário responsável do grupo!
-- =================================================
ALTER TABLE Grupo ADD UsuarioResponsavelId INT NULL

-- =================================================
-- Adicinando permissão de Sistema e Empresa (CRUD)
-- =================================================
INSERT INTO Permissao (Codigo, PermissaoId, Descricao, TipoPermissao, IsApenasAdmin, Ordem) VALUES
('SIS', null, 'Sistema', 'Campo', 0, 60);
GO

DECLARE @PermissaoSISId INT;
SELECT @PermissaoSISId = Id FROM Permissao WHERE Codigo = 'SIS';

INSERT INTO Permissao (Codigo, PermissaoId, Descricao, TipoPermissao, IsApenasAdmin, Ordem) VALUES
('SIS.EMPRESA', @PermissaoSISId, 'Empresa', 'Cadastro', 0, 62);
GO

DECLARE @PermissaoEmpresaId INT;
SELECT @PermissaoEmpresaId = Id FROM Permissao WHERE Codigo = 'SIS.EMPRESA';

INSERT INTO Permissao (Codigo, PermissaoId, Descricao, TipoPermissao, IsApenasAdmin, Ordem) VALUES
('SIS.EMPRESA.C', @PermissaoEmpresaId, 'Criar Empresa', 'Crud', 0, 62);

INSERT INTO Permissao (Codigo, PermissaoId, Descricao, TipoPermissao, IsApenasAdmin, Ordem) VALUES
('SIS.EMPRESA.R', @PermissaoEmpresaId, 'Ver Empresa', 'Crud', 0, 63);

INSERT INTO Permissao (Codigo, PermissaoId, Descricao, TipoPermissao, IsApenasAdmin, Ordem) VALUES
('SIS.EMPRESA.U', @PermissaoEmpresaId, 'Editar Empresa', 'Crud', 0, 64);

INSERT INTO Permissao (Codigo, PermissaoId, Descricao, TipoPermissao, IsApenasAdmin, Ordem) VALUES
('SIS.EMPRESA.D', @PermissaoEmpresaId, 'Deletar Empresa', 'Crud', 0, 65);
GO