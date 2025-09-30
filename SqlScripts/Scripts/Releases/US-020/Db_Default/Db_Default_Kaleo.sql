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
('SIS.EMPRESA_C', @PermissaoEmpresaId, 'Criar Empresa', 'Crud', 0, 62);

INSERT INTO Permissao (Codigo, PermissaoId, Descricao, TipoPermissao, IsApenasAdmin, Ordem) VALUES
('SIS.EMPRESA_R', @PermissaoEmpresaId, 'Ver Empresa', 'Crud', 0, 63);

INSERT INTO Permissao (Codigo, PermissaoId, Descricao, TipoPermissao, IsApenasAdmin, Ordem) VALUES
('SIS.EMPRESA_U', @PermissaoEmpresaId, 'Editar Empresa', 'Crud', 0, 64);

INSERT INTO Permissao (Codigo, PermissaoId, Descricao, TipoPermissao, IsApenasAdmin, Ordem) VALUES
('SIS.EMPRESA_D', @PermissaoEmpresaId, 'Deletar Empresa', 'Crud', 0, 65);

INSERT INTO Permissao (Codigo, PermissaoId, Descricao, TipoPermissao, IsApenasAdmin, Ordem) VALUES
('SIS.EMPRESA_CONFIG', @PermissaoEmpresaId, 'Configurações da Empresa', 'Campo', 0, 66);
GO

-- =================================================
-- Adicinando permissão de Grupo (CRUD)
-- =================================================

DECLARE @PermissaoSISId INT;
SELECT @PermissaoSISId = Id FROM Permissao WHERE Codigo = 'SIS';

INSERT INTO Permissao (Codigo, PermissaoId, Descricao, TipoPermissao, IsApenasAdmin, Ordem) VALUES
('SIS.GRUPO', @PermissaoSISId, 'Grupo', 'Cadastro', 0, 70);
GO

DECLARE @PermissaoGrupoId INT;
SELECT @PermissaoGrupoId = Id FROM Permissao WHERE Codigo = 'SIS.GRUPO';

INSERT INTO Permissao (Codigo, PermissaoId, Descricao, TipoPermissao, IsApenasAdmin, Ordem) VALUES
('SIS.GRUPO_C', @PermissaoGrupoId, 'Criar Grupo', 'Crud', 0, 72);

INSERT INTO Permissao (Codigo, PermissaoId, Descricao, TipoPermissao, IsApenasAdmin, Ordem) VALUES
('SIS.GRUPO_R', @PermissaoGrupoId, 'Ver Grupo', 'Crud', 0, 73);

INSERT INTO Permissao (Codigo, PermissaoId, Descricao, TipoPermissao, IsApenasAdmin, Ordem) VALUES
('SIS.GRUPO_U', @PermissaoGrupoId, 'Editar Grupo', 'Crud', 0, 74);

INSERT INTO Permissao (Codigo, PermissaoId, Descricao, TipoPermissao, IsApenasAdmin, Ordem) VALUES
('SIS.GRUPO_D', @PermissaoGrupoId, 'Deletar Grupo', 'Crud', 0, 75);

INSERT INTO Permissao (Codigo, PermissaoId, Descricao, TipoPermissao, IsApenasAdmin, Ordem) VALUES
('SIS.GRUPO_VINCULAR_USUARIO', @PermissaoGrupoId, 'Vincular Usuarios', 'Campo', 0, 76);

INSERT INTO Permissao (Codigo, PermissaoId, Descricao, TipoPermissao, IsApenasAdmin, Ordem) VALUES
('SIS.GRUPO_INATIVAR_ATIVAR', @PermissaoGrupoId, 'Inativar/Ativar Grupo', 'Campo', 0, 77);
GO

-- =======================================================================================
-- Script para adicionar as permissões de Grupo a todos os grupos que tem permissão SIS
-- =======================================================================================
INSERT INTO PermissaoGrupo(EmpresaId, GrupoId, PermissaoId)
SELECT E.Id as EmpresaId, G.Id as GrupoId, P.Id as PermissaoId
  FROM Permissao P,
	   Empresa E
	   INNER JOIN Grupo G ON G.EmpresaId = E.Id
 WHERE NOT EXISTS(SELECT TOP 1 1 FROM PermissaoGrupo PG WHERE PG.EmpresaId = E.Id AND PG.GrupoId = G.Id AND PG.PermissaoId = P.Id)
   -- Filtros para encontrar a permissão específica
   AND P.Codigo IN ('SIS.GRUPO', 'SIS.GRUPO_C', 'SIS.GRUPO_R', 'SIS.GRUPO_U', 'SIS.GRUPO_D', 'SIS.GRUPO_VINCULAR_USUARIO', 'SIS.GRUPO_INATIVAR_ATIVAR', 'SIS.EMPRESA_CONFIG',
   'SIS.EMPRESA', 'SIS.EMPRESA_C', 'SIS.EMPRESA_R', 'SIS.EMPRESA_U', 'SIS.EMPRESA_D', 'SIS.EMPRESA_CONFIG')
   --Seta as permissões para grupos que já possuem uma permissão em específico
   AND EXISTS(SELECT TOP 1 1
				FROM Permissao P1
					 INNER JOIN PermissaoGrupo PG1 ON PG1.PermissaoId = P1.Id
					 INNER JOIN Grupo G1 ON PG1.GrupoId = G1.Id
			   WHERE G1.Id = G.Id
			     AND P1.Codigo = 'SIS') -- A permissão que o grupo já possui para referência
   and P.IsApenasAdmin = 0
ORDER BY E.Id, G.Id, P.Codigo
GO