--Antonio Montone 22/08/2025

if not exists(
	select 1 from INFORMATION_SCHEMA.COLUMNS
		where TABLE_NAME = 'Permissao' and COLLATION_NAME = 'ViewUrl'
)begin
	alter table Permissao add ViewUrl varchar(200) null
end
go

if not exists(
	select 1 from INFORMATION_SCHEMA.COLUMNS
		where TABLE_NAME = 'Permissao' and COLLATION_NAME = 'Icone'
)begin
	alter table Permissao add Icone varchar(200) null
end
go

update Permissao set ViewUrl = '/projeto' , Icone = 'PlusCircle' where Codigo = 'MOV.PROJETO'
update Permissao set Icone = 'Blocks' where Codigo = 'MOV'
go