DECLARE @PermissaoPaiId INT
SELECT @PermissaoPaiId = Id FROM Permissao WHERE Codigo = 'MOV.PROJETO'

INSERT INTO Permissao (Codigo, PermissaoId, Descricao, TipoPermissao, Ordem) VALUES
('MOV.PROJETO_MOVER_ATIVIDADE', @PermissaoPaiId, 'Mover Atividades', 'Campo', 57)

INSERT INTO Permissao (Codigo, PermissaoId, Descricao, TipoPermissao, Ordem) VALUES
('MOV.PROJETO_EDITAR_ATIVIDADE', @PermissaoPaiId, 'Editar Atividades', 'Campo', 58)

INSERT INTO Permissao (Codigo, PermissaoId, Descricao, TipoPermissao, Ordem) VALUES
('MOV.PROJETO_EDITAR_COLUNA', @PermissaoPaiId, 'Editar Colunas', 'Campo', 59)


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
   AND P.Codigo IN ('MOV.PROJETO_MOVER_ATIVIDADE', 'MOV.PROJETO_EDITAR_ATIVIDADE', 'MOV.PROJETO_EDITAR_COLUNA')
   --Seta as permissões para grupos que já possuem uma permissão em específico
   AND EXISTS(SELECT TOP 1 1
				FROM Permissao P1
					 INNER JOIN PermissaoGrupo PG1 ON PG1.PermissaoId = P1.Id
					 INNER JOIN Grupo G1 ON PG1.GrupoId = G1.Id
			   WHERE G1.Id = G.Id
			     AND P1.Codigo = 'MOV.PROJETO') -- A permissão que o grupo já possui para referência
   and P.IsApenasAdmin = 0
ORDER BY E.Id, G.Id, P.Codigo
GO