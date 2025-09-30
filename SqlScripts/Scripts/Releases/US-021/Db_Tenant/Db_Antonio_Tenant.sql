create table Projeto(
	Id int identity(1,1) primary key not null,
	Titulo varchar(100) not null,
	Descricao varchar(max) null,
	Situacao varchar(50) not null,
	DataCriacao date default(getdate()) not null,
	DataConclusao date null,
	DataInicio date null,
	EmpresaId int not null,
	UsuarioCriacaoId int not null,
	IsDeletado bit default(0) not null,
	DataDelecao date null,
	UsuarioDelecaoId int null,
	Versao int default(1) not null,
);
go

create table Coluna(
	Id int identity(1,1) primary key not null,
	Nome varchar(50) not null,
	Ordem int not null,
	ProjetoId int not null,
	EmpresaId int not null,
	UsuarioCriacaoId int not null,
	DataCriacao date default(getdate()) not null,
	IsDeletado bit default(0) not null,
	DataDelecao date null,
	UsuarioDelecaoId int null,
	Versao int default(1) not null,
);
go

alter table Coluna add constraint FK_IdProjeto foreign key (ProjetoId) references Projeto (Id)
go

create table Atividade(
	Id int identity(1,1) primary key not null,
	Titulo varchar(100) not null,
	Descricao varchar(max) null,
	AtividadePaiId int null,
	Pontuacao int null,
	Situacao varchar(50) null, 
	Ordem int null,
	ColunaId int null,
	ProjetoId int not null,
	EmpresaId int not null,
	UsuarioCriacaoId int not null,
	IsDeletado bit default(0) not null,
	DataDelecao date null,
	UsuarioDelecaoId int null,
	Versao int default(1) not null,
);
go

alter table Atividade add constraint FK_IdProjetoAtividade foreign key (ProjetoId) references Projeto (Id)
alter table Atividade add constraint FK_IdColuna foreign key (ColunaId) references Coluna (Id)
go

create table GerenteProjeto(
	Id int identity(1,1) primary key not null,
	EmpresaId int not null,
	EntidadeGerente varchar(40) not null,
	EntidadeId int not null,
	ProjetoId int not null,
	Versao int default(1) not null
);
go

alter table GerenteProjeto add constraint FK_IdProjetoGerente foreign key (ProjetoId) references Projeto (Id);
go