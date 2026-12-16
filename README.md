# Cardinalidade com Entity Framework 6

Aplicação console de estudo em C# (.NET Framework 4.5.2) que mapeia relacionamentos 1:N e N:N com Entity Framework 6 (Code First) e SQL Server LocalDB.

> 🇺🇸 English version below.

## Funcionalidades

- Relacionamento **1:N** entre `Sacolao` e `Fruta`, configurado via Fluent API com chave estrangeira e exclusão em cascata.
- Relacionamento **N:N** entre `Professor` e `Aluno`, com tabela de junção `ProfessorAluno` (`refProfessorId`, `refAlunoId`) definida em `OnModelCreating`.
- Migrations do EF6 que criam o esquema no banco.
- `Program.cs` consulta professores com `Include("Aluno")` e achata os alunos com `SelectMany`; há trechos comentados de inserção e limpeza de dados usados durante os testes.

## Tecnologias

C# · .NET Framework 4.5.2 · Entity Framework 6.4.4 · SQL Server LocalDB

## Como rodar

1. Abra `Cardinalidade (.NET Framework)/Cardinalidade (.NET Framework).sln` no Visual Studio e restaure os pacotes NuGet.
2. Ajuste a connection string `DatabaseContext` em `App.config` se necessário (o padrão usa `(localdb)\ProjectsV13`, banco `BdTest`).
3. No Package Manager Console, rode `Update-Database` para aplicar as migrations.
4. Pressione F5.

## Estrutura

- `DbContext.cs` — `DataBaseContext` com o mapeamento Fluent API.
- `TesteClass.cs` — entidades `Fruta`, `Sacolao`, `Aluno`, `Professor` (e `Disciplina`, rascunho de N:N com entidade explícita, não mapeado).
- `Migrations/` — migrations geradas pelo EF6.

---

## 🇺🇸 English

Study console app in C# (.NET Framework 4.5.2) that maps one-to-many (`Sacolao` → `Fruta`, cascade delete) and many-to-many (`Professor` ↔ `Aluno`, join table `ProfessorAluno`) relationships with Entity Framework 6 Code First on SQL Server LocalDB.

**How to run:** open the `.sln` in Visual Studio, restore NuGet packages, adjust the `DatabaseContext` connection string in `App.config` if needed, run `Update-Database` in the Package Manager Console, then press F5.
