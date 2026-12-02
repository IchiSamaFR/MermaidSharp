# MermaidSharp.EntityFrameworkCore

MermaidSharp.EntityFrameworkCore is a .NET library that extends MermaidSharp to generate Mermaid entity relationship diagrams directly from your Entity Framework or Entity Framework Core models. Use it to visualize your database schema as Mermaid diagrams, which can be embedded in markdown or rendered in HTML with mermaid.js.

## Database column types

By default each column shows its CLR type (`String`, `Int32`, ...). With Entity Framework Core, set
`UseDatabaseColumnTypes` to show the column types of the database provider instead:

```csharp
var options = new EntityRelationshipDiagramOptions { UseDatabaseColumnTypes = true };
var mermaid = dbContext.ToMermaidEntityDiagram(options).CalculateDiagram();
```

| Provider   | `string` (max length 50) | `decimal` (10, 2) | `DateTime`                 |
|------------|--------------------------|-------------------|----------------------------|
| SQL Server | `nvarchar(50)`           | `decimal(10,2)`   | `datetime2`                |
| MySQL      | `varchar(50)`            | `decimal(10,2)`   | `datetime(6)`              |
| PostgreSQL | `character_varying(50)`  | `numeric(10,2)`   | `timestamp_with_time_zone` |
| Oracle     | `NVARCHAR2(50)`          | `DECIMAL(10,2)`   | `TIMESTAMP(7)`             |
| SQLite     | `TEXT`                   | `TEXT`            | `TEXT`                     |

The type configured with `HasColumnType` wins over the provider mapping. Character set and collation clauses are
removed and spaces are replaced by underscores, since Mermaid types cannot contain spaces. Columns without a
relational type (for example with the in-memory provider) keep their CLR type.
