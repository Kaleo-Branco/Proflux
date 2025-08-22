-- ==================================================================
-- Adiciona todas as permissão do projeto no sistema (CRUD) completo
-- ==================================================================
INSERT INTO Permissao (Codigo, PermissaoId, Descricao, TipoPermissao, EmpresaId, IsApenasAdmin, Ordem) VALUES
('MOV', null, 'Movimentos', 'Modulo', null, 0, 50)
GO

INSERT INTO Permissao (Codigo, PermissaoId, Descricao, TipoPermissao, EmpresaId, IsApenasAdmin, Ordem) VALUES
('MOV.PROJETO', 1, 'Projetos', 'Cadastro', null, 0, 52)
GO

INSERT INTO Permissao (Codigo, PermissaoId, Descricao, TipoPermissao, EmpresaId, IsApenasAdmin, Ordem) VALUES
('MOV.PROJETO_C', 2, 'Criar Projeto', 'Crud', null, 0, 53)
GO

INSERT INTO Permissao (Codigo, PermissaoId, Descricao, TipoPermissao, EmpresaId, IsApenasAdmin, Ordem) VALUES
('MOV.PROJETO_R', 2, 'Ver Projeto', 'Crud', null, 0, 54)
GO

INSERT INTO Permissao (Codigo, PermissaoId, Descricao, TipoPermissao, EmpresaId, IsApenasAdmin, Ordem) VALUES
('MOV.PROJETO_U', 2, 'Editar Projeto', 'Crud', null, 0, 55)
GO

INSERT INTO Permissao (Codigo, PermissaoId, Descricao, TipoPermissao, EmpresaId, IsApenasAdmin, Ordem) VALUES
('MOV.PROJETO_D', 2, 'Deletar Projeto', 'Crud', null, 0, 56)
GO

-- ===================================================================================
-- Injeta manualmente a primeira permissao MOV ( AJUSTAR CONFORME SEU BANCO ANTONIO )
-- ===================================================================================
INSERT INTO PermissaoGrupo(EmpresaId, GrupoId, PermissaoId) VALUES
(4, 1, 1)
GO

-- =======================================================================================
-- Script para adicionar as permissões de Projeto a todos os grupos que tem permissão MOV
-- =======================================================================================
INSERT INTO PermissaoGrupo(EmpresaId, GrupoId, PermissaoId)
SELECT E.Id as EmpresaId, G.Id as GrupoId, P.Id as PermissaoId
  FROM Permissao P,
	   Empresa E
	   INNER JOIN Grupo G ON G.EmpresaId = E.Id
 WHERE NOT EXISTS(SELECT TOP 1 1 FROM PermissaoGrupo PG WHERE PG.EmpresaId = E.Id AND PG.GrupoId = G.Id AND PG.PermissaoId = P.Id)
   -- Filtros para encontrar a permissão específica
   AND P.Codigo IN ('MOV.PROJETO', 'MOV.PROJETO_C', 'MOV.PROJETO_R', 'MOV.PROJETO_U', 'MOV.PROJETO_D')
   --Seta as permissões para grupos que já possuem uma permissão em específico
   AND EXISTS(SELECT TOP 1 1
				FROM Permissao P1
					 INNER JOIN PermissaoGrupo PG1 ON PG1.PermissaoId = P1.Id
					 INNER JOIN Grupo G1 ON PG1.GrupoId = G1.Id
			   WHERE G1.Id = G.Id
			     AND P1.Codigo = 'MOV') -- A permissão que o grupo já possui para referência
   and P.IsApenasAdmin = 0
ORDER BY E.Id, G.Id, P.Codigo
GO

-- ===================================================
-- Adicionando campo IsAdmin para permissões de Admin
-- ===================================================
ALTER TABLE Usuario ADD IsAdmin BIT DEFAULT(0)
GO