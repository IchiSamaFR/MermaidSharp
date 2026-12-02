using MermaidSharp.Diagrams;
using MermaidSharp.Rendering.Options;
using MermaidSharp.Rendering.Renderers;
using System;
using System.IO;

namespace MermaidSharp.Rendering
{
    /// <summary>
    /// Provides methods that export an <see cref="EntityRelationshipDiagram"/> as a PNG or SVG image.
    /// </summary>
    public static class EntityRelationshipDiagramRenderExtension
    {
        /// <summary>
        /// Renders the diagram as a PNG image.
        /// </summary>
        /// <param name="diagram">Diagram to render.</param>
        /// <param name="options">Rendering settings. Default settings are used when null.</param>
        /// <returns>The bytes of the PNG image.</returns>
        /// <exception cref="ArgumentNullException">Thrown when the diagram is null.</exception>
        /// <exception cref="ArgumentException">Thrown when the options are not valid.</exception>
        public static byte[] ToPng(this EntityRelationshipDiagram diagram, RenderOptions options = null)
        {
            return new EntityRelationshipRenderer(diagram).ToPng(options);
        }

        /// <summary>
        /// Writes the diagram as a PNG image to a stream.
        /// </summary>
        /// <param name="diagram">Diagram to render.</param>
        /// <param name="stream">Writable stream that receives the image.</param>
        /// <param name="options">Rendering settings. Default settings are used when null.</param>
        /// <exception cref="ArgumentNullException">Thrown when the diagram or the stream is null.</exception>
        /// <exception cref="ArgumentException">Thrown when the options are not valid.</exception>
        public static void WritePng(this EntityRelationshipDiagram diagram, Stream stream, RenderOptions options = null)
        {
            new EntityRelationshipRenderer(diagram).WritePng(stream, options);
        }

        /// <summary>
        /// Saves the diagram as a PNG file, replacing the file when it already exists.
        /// </summary>
        /// <param name="diagram">Diagram to render.</param>
        /// <param name="path">Path of the file to create.</param>
        /// <param name="options">Rendering settings. Default settings are used when null.</param>
        /// <exception cref="ArgumentNullException">Thrown when the diagram or the path is null.</exception>
        /// <exception cref="ArgumentException">Thrown when the options are not valid.</exception>
        /// <exception cref="IOException">Thrown when the file cannot be written.</exception>
        public static void SavePng(this EntityRelationshipDiagram diagram, string path, RenderOptions options = null)
        {
            new EntityRelationshipRenderer(diagram).SavePng(path, options);
        }

        /// <summary>
        /// Renders the diagram as an SVG document.
        /// </summary>
        /// <param name="diagram">Diagram to render.</param>
        /// <param name="options">Rendering settings. Default settings are used when null.</param>
        /// <returns>The SVG document.</returns>
        /// <exception cref="ArgumentNullException">Thrown when the diagram is null.</exception>
        /// <exception cref="ArgumentException">Thrown when the options are not valid.</exception>
        public static string ToSvg(this EntityRelationshipDiagram diagram, RenderOptions options = null)
        {
            return new EntityRelationshipRenderer(diagram).ToSvg(options);
        }

        /// <summary>
        /// Writes the diagram as an SVG document to a stream.
        /// </summary>
        /// <param name="diagram">Diagram to render.</param>
        /// <param name="stream">Writable stream that receives the document.</param>
        /// <param name="options">Rendering settings. Default settings are used when null.</param>
        /// <exception cref="ArgumentNullException">Thrown when the diagram or the stream is null.</exception>
        /// <exception cref="ArgumentException">Thrown when the options are not valid.</exception>
        public static void WriteSvg(this EntityRelationshipDiagram diagram, Stream stream, RenderOptions options = null)
        {
            new EntityRelationshipRenderer(diagram).WriteSvg(stream, options);
        }

        /// <summary>
        /// Saves the diagram as an SVG file, replacing the file when it already exists.
        /// </summary>
        /// <param name="diagram">Diagram to render.</param>
        /// <param name="path">Path of the file to create.</param>
        /// <param name="options">Rendering settings. Default settings are used when null.</param>
        /// <exception cref="ArgumentNullException">Thrown when the diagram or the path is null.</exception>
        /// <exception cref="ArgumentException">Thrown when the options are not valid.</exception>
        /// <exception cref="IOException">Thrown when the file cannot be written.</exception>
        public static void SaveSvg(this EntityRelationshipDiagram diagram, string path, RenderOptions options = null)
        {
            new EntityRelationshipRenderer(diagram).SaveSvg(path, options);
        }
    }
}
