# MermaidSharp.Rendering

MermaidSharp.Rendering is a .NET extension for MermaidSharp that exports diagrams to PNG and SVG images without
an external editor. The rendering is done natively in .NET:

- [Microsoft Automatic Graph Layout](https://github.com/microsoft/automatic-graph-layout) (MIT) computes the
  positions of the nodes and the routes of the links;
- [SkiaSharp](https://github.com/mono/SkiaSharp) (MIT) draws the image.

No browser, Node.js or network access is needed. The package targets .NET Framework 4.8, .NET 8 and .NET 10.

## Supported diagrams

| Diagram                     | PNG / SVG export |
|-----------------------------|------------------|
| `EntityRelationshipDiagram` | Yes              |
| `ClassDiagram`              | Yes              |
| Other diagram types         | Not yet          |

The image follows the colors of the Mermaid default theme, but it is drawn by MermaidSharp and is not a
pixel-perfect copy of the mermaid.js output. The Mermaid configuration of the diagram (theme, layout options) is
not applied to the image; use `RenderOptions` instead.

## Usage

```csharp
using MermaidSharp.Rendering;
using MermaidSharp.Rendering.Options;

// Save to a file.
diagram.SavePng("diagram.png");
diagram.SaveSvg("diagram.svg");

// Get the image in memory or write it to a stream.
byte[] png = diagram.ToPng();
string svg = diagram.ToSvg();
diagram.WritePng(responseStream);

// Customize the rendering.
var options = new RenderOptions
{
    Scale = 1,                 // Pixel density of the PNG image (2 by default).
    Padding = 30,              // Margin around the diagram, in logical pixels.
    FontFamily = "Segoe UI",   // A default system font is used when the font is not installed.
    FontSize = 13,
    Theme = new RenderTheme { NodeFillColor = "#E3F2FD", NodeBorderColor = "#1E88E5" }
};
diagram.SavePng("diagram.png", options);
```

## Platform notes

- Windows and macOS: SkiaSharp ships its native libraries, nothing else to install.
- Linux and Docker: the package uses fontconfig-enabled native assets. Install `libfontconfig1` and at least one
  font (for example the `fonts-dejavu-core` package) so system fonts can be discovered and text can be drawn.
