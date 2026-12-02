# MermaidSharp
[![NuGet Version](https://img.shields.io/nuget/v/MermaidSharp)](https://www.nuget.org/packages/MermaidSharp)

> **Info:** This project is a fork of the original [MermaidDotNet](https://github.com/samsmithnz/MermaidDotNet) repository. All enhancements, fixes, and additions are based on the initial project.


MermaidSharp is a comprehensive .NET wrapper to create [Mermaid](https://mermaid.js.org/) diagrams with full syntax support, including flowcharts, entity relationship diagrams, class diagrams, git graphs, pie charts, quadrant charts, and XY charts. Diagrams can be inserted into markdown or directly displayed in HTML with mermaid.js.


## Features

- Flowcharts, Entity Relationship Diagrams, Class Diagrams
- Git Graphs, Pie Charts, Quadrant Charts, XY Charts
- Full Mermaid syntax support
- Targets .NET Framework 4.8, .NET 8 and .NET 10
- Sample apps (ASP.NET Core MVC, Blazor WebAssembly)

See the [Features](../../wiki/Features) page for a complete list.


## Getting Started

Install the NuGet package:

```
dotnet add package MermaidSharp
```

For advanced usage, prerequisites, and build instructions, see [Getting-Started](../../wiki/Getting-Started).

## Quick Example

```csharp
using MermaidSharp.Diagrams;
using MermaidSharp.Enums;
using MermaidSharp.Models;

var diagram = new FlowchartDiagram(FlowDirection.LeftRight);
diagram.Nodes.Add(new FlowNode("a", "Start"));
diagram.Nodes.Add(new FlowNode("b", "End"));
diagram.Links.Add(new FlowLink("a", "b"));

Console.WriteLine(diagram.CalculateDiagram());
// Output:
// flowchart LR
//     a[Start]
//     b[End]
//     a-->b
```

For complete examples of all diagram types, see [Basic-Usage](../../wiki/Basic-Usage).

## EntityFramework Integration

Auto-generate ERDs from your `DbContext`:

```csharp
using MermaidSharp.EntityFrameworkCore;
var diagram = myDbContext.ToMermaidEntityDiagram();
Console.WriteLine(diagram.CalculateDiagram());
```

To write the database column types (`nvarchar(50)`, `varchar(100)`, `character_varying(50)`, `NUMBER(10)`, ...)
instead of the CLR types (EF Core only), enable `UseDatabaseColumnTypes`:

```csharp
var options = new EntityRelationshipDiagramOptions { UseDatabaseColumnTypes = true };
var diagram = myDbContext.ToMermaidEntityDiagram(options);
```

The types come from the database provider of your `DbContext` (SQL Server, MySQL, PostgreSQL, Oracle, SQLite, ...),
so no extra package and no database connection are needed.

See [EntityFramework-Integration](../../wiki/EntityFramework-Integration) for options and details.

## AutoDiagram (Reflection)

Generate diagrams automatically from .NET types using reflection:

```csharp
using MermaidSharp.AutoDiagram.Diagrams;
var diagram = typeof(MyClass).ToMermaidClassDiagram();
Console.WriteLine(diagram.CalculateDiagram());
```

See [AutoDiagram](../../wiki/AutoDiagram) for more options and flowchart generation.

## Image Export (PNG / SVG)

Export entity-relationship and class diagrams to PNG or SVG images with the `MermaidSharp.Rendering` package.
The rendering is done natively in .NET (Microsoft Automatic Graph Layout + SkiaSharp): no browser, Node.js or
network access is needed.

```csharp
using MermaidSharp.Rendering;
using MermaidSharp.Rendering.Options;

diagram.SavePng("diagram.png");
byte[] png = diagram.ToPng(new RenderOptions { Scale = 1 });
string svg = diagram.ToSvg();
```

The image follows the Mermaid default theme but is not a pixel-perfect copy of the mermaid.js output.
See [the package README](src/MermaidSharp.Rendering/README.md) for the options and the supported diagrams.

## Wiki & Documentation

- [Getting Started](../../wiki/Getting-Started) — Prerequisites, installation, build instructions
- [Features](../../wiki/Features) — Overview of all supported diagram types
- [Basic Usage](../../wiki/Basic-Usage) — Complete examples for each diagram type
- [AutoDiagram](../../wiki/AutoDiagram) — Auto-generate diagrams from .NET types using reflection
- [EntityFramework Integration](../../wiki/EntityFramework-Integration) — Auto-generate ERDs from a `DbContext`
- [Sample Projects](../../wiki/Sample-Projects) — MVC and Blazor WebAssembly sample applications
- [Contributing](../../wiki/Contributing) — Coding standards, testing, and contribution guidelines

## License

MermaidSharp is released under the [MIT License](LICENSE). It is a fork of [MermaidDotNet](https://github.com/samsmithnz/MermaidDotNet) by Sam Smith, also MIT-licensed.
