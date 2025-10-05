DECLARE @PermissaoPaiId INT;
SELECT @PermissaoPaiId = Id FROM Permissao WHERE Codigo = 'SIS';

INSERT INTO Permissao (Codigo, PermissaoId, Descricao, TipoPermissao, IsApenasAdmin, Ordem) VALUES
('SIS.USUARIO', @PermissaoPaiId, 'Usuário', 'Cadastro', 0, 80);
GO

DECLARE @PermissaoPaiId INT;
SELECT @PermissaoPaiId = Id FROM Permissao WHERE Codigo = 'SIS.USUARIO';

INSERT INTO Permissao (Codigo, PermissaoId, Descricao, TipoPermissao, IsApenasAdmin, Ordem) VALUES
('SIS.USUARIO_C', @PermissaoPaiId, 'Criar Usuário', 'Crud', 0, 81);

INSERT INTO Permissao (Codigo, PermissaoId, Descricao, TipoPermissao, IsApenasAdmin, Ordem) VALUES
('SIS.USUARIO_R', @PermissaoPaiId, 'Ver Usuário', 'Crud', 0, 82);

INSERT INTO Permissao (Codigo, PermissaoId, Descricao, TipoPermissao, IsApenasAdmin, Ordem) VALUES
('SIS.USUARIO_U', @PermissaoPaiId, 'Editar Usuário', 'Crud', 0, 83);

INSERT INTO Permissao (Codigo, PermissaoId, Descricao, TipoPermissao, IsApenasAdmin, Ordem) VALUES
('SIS.USUARIO_D', @PermissaoPaiId, 'Deletar Usuário', 'Crud', 0, 84);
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
   AND P.Codigo IN ('SIS.USUARIO', 'SIS.USUARIO_C', 'SIS.USUARIO_R', 'SIS.USUARIO_U', 'SIS.USUARIO_D')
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

-- ==============================
-- Adicionando campos no Usuario
-- ==============================