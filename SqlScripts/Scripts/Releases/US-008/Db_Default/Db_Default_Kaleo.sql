USE [OrgaSys]
GO
-- Tabela Permissao
CREATE TABLE Permissao (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Codigo NVARCHAR(50) NOT NULL UNIQUE,
    PermissaoId INT NULL, -- PaiPermissao
    Descricao NVARCHAR(200) NOT NULL,
    TipoPermissao VARCHAR(50) NOT NULL,
    EmpresaId INT NULL,
    IsApenasAdmin BIT NOT NULL DEFAULT 0,
    Ordem INT NOT NULL DEFAULT 0,
    CONSTRAINT FK_Permissao_Permissao FOREIGN KEY (PermissaoId) REFERENCES Permissao(Id),
    CONSTRAINT FK_Permissao_Empresa FOREIGN KEY (EmpresaId) REFERENCES Empresa(Id)
);
GO
-- Tabela Grupo
CREATE TABLE Grupo (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Nome NVARCHAR(100) NOT NULL,
    IsAtivo BIT NOT NULL DEFAULT 1,
    IsDeletado BIT NOT NULL DEFAULT 0,
    DataDelecao DATETIME NULL,
    EmpresaId INT NOT NULL,
    IsGrupoSistema BIT NOT NULL DEFAULT 0,
    TipoGrupo VARCHAR(50) NOT NULL DEFAULT 0,
    CONSTRAINT FK_Grupo_Empresa FOREIGN KEY (EmpresaId) REFERENCES Empresa(Id)
);
GO
-- Tabela PermissaoGrupo
CREATE TABLE PermissaoGrupo (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    EmpresaId INT NOT NULL,
    PermissaoId INT NOT NULL,
    Valor NVARCHAR(255) NULL,
    GrupoId INT NOT NULL,
    CONSTRAINT FK_PermissaoGrupo_Empresa FOREIGN KEY (EmpresaId) REFERENCES Empresa(Id),
    CONSTRAINT FK_PermissaoGrupo_Permissao FOREIGN KEY (PermissaoId) REFERENCES Permissao(Id),
    CONSTRAINT FK_PermissaoGrupo_Grupo FOREIGN KEY (GrupoId) REFERENCES Grupo(Id)
);

-- Índices adicionais (conforme mappings)
CREATE INDEX IX_Permissao_Codigo ON Permissao(Codigo);
GO

-- Adicionar coluna Status na tabela Usuario
ALTER TABLE Usuario ADD [Status] VARCHAR(50) NULL
GO

-- ====================================================
-- Adicionando tabela de vinculo entre Usuario e Grupo
-- ====================================================

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[UsuarioGrupo](
	[UsuarioId] [int] NOT NULL,
	[GrupoId] [int] NOT NULL
) ON [PRIMARY]
GO

ALTER TABLE [dbo].[UsuarioGrupo]  WITH CHECK ADD  CONSTRAINT [FKF76CEC097110A019] FOREIGN KEY([UsuarioId])
REFERENCES [dbo].[Usuario] ([Id])
GO

ALTER TABLE [dbo].[UsuarioGrupo] CHECK CONSTRAINT [FKF76CEC097110A019]
GO

ALTER TABLE [dbo].[UsuarioGrupo]  WITH CHECK ADD  CONSTRAINT [FKF76CEC09F745F807] FOREIGN KEY([GrupoId])
REFERENCES [dbo].[Grupo] ([Id])
GO

ALTER TABLE [dbo].[UsuarioGrupo] CHECK CONSTRAINT [FKF76CEC09F745F807]
GO