using MermaidSharp.Rendering.Drawing;
using MermaidSharp.Rendering.Layout;
using SkiaSharp;
using System;
using System.IO;
using System.Text;

namespace MermaidSharp.Rendering.Renderers
{
    /// <summary>
    /// Represents the base class of the renderers that draw a diagram as a PNG or SVG image.
    /// </summary>
    /// <remarks>
    /// A renderer first computes the layout of the diagram, then draws it on a canvas whose origin is the top-left
    /// corner of the layout.
    /// </remarks>
    internal abstract class ADiagramRenderer
    {
        private const float TitleSpacing = 10f;
        private const float TitleLineHeightRatio = 1.3f;
        private const int PngQuality = 100;

        private readonly string _title;

        /// <summary>
        /// Initializes a new instance of the <see cref="ADiagramRenderer"/> class.
        /// </summary>
        /// <param name="title">Title drawn above the diagram, or an empty value for no title.</param>
        protected ADiagramRenderer(string title)
        {
            _title = title;
        }

        /// <summary>
        /// Renders the diagram as a PNG image.
        /// </summary>
        /// <param name="options">Rendering settings. Default settings are used when null.</param>
        /// <returns>The bytes of the PNG image.</returns>
        public byte[] ToPng(Options.RenderOptions options)
        {
            using (var stream = new MemoryStream())
            {
                WritePng(stream, options);
                return stream.ToArray();
            }
        }

        /// <summary>
        /// Renders the diagram as an SVG document.
        /// </summary>
        /// <param name="options">Rendering settings. Default settings are used when null.</param>
        /// <returns>The SVG document.</returns>
        public string ToSvg(Options.RenderOptions options)
        {
            using (var stream = new MemoryStream())
            {
                WriteSvg(stream, options);
                return Encoding.UTF8.GetString(stream.ToArray());
            }
        }

        /// <summary>
        /// Saves the diagram as a PNG file, replacing the file when it already exists.
        /// </summary>
        /// <param name="path">Path of the file to create.</param>
        /// <param name="options">Rendering settings. Default settings are used when null.</param>
        /// <exception cref="ArgumentNullException">Thrown when the path is null.</exception>
        public void SavePng(string path, Options.RenderOptions options)
        {
            // Renders in memory first so that a rendering error does not leave an empty file behind.
            var bytes = ToPng(options);
            File.WriteAllBytes(path ?? throw new ArgumentNullException(nameof(path)), bytes);
        }

        /// <summary>
        /// Saves the diagram as an SVG file, replacing the file when it already exists.
        /// </summary>
        /// <param name="path">Path of the file to create.</param>
        /// <param name="options">Rendering settings. Default settings are used when null.</param>
        /// <exception cref="ArgumentNullException">Thrown when the path is null.</exception>
        public void SaveSvg(string path, Options.RenderOptions options)
        {
            var svg = ToSvg(options);
            File.WriteAllText(path ?? throw new ArgumentNullException(nameof(path)), svg, new UTF8Encoding(false));
        }

        /// <summary>
        /// Writes the diagram as a PNG image to a stream.
        /// </summary>
        /// <param name="stream">Writable stream that receives the image.</param>
        /// <param name="options">Rendering settings. Default settings are used when null.</param>
        /// <exception cref="ArgumentNullException">Thrown when the stream is null.</exception>
        public void WritePng(Stream stream, Options.RenderOptions options)
        {
            if (stream == null)
            {
                throw new ArgumentNullException(nameof(stream));
            }

            using (var context = new RenderContext(options))
            {
                var layout = ComputeLayout(context);
                var size = ComputeImageSize(context, layout);
                var scale = context.Options.Scale;
                var width = Math.Max(1, (int)Math.Ceiling(size.Width * scale));
                var height = Math.Max(1, (int)Math.Ceiling(size.Height * scale));

                using (var bitmap = new SKBitmap(width, height))
                using (var canvas = new SKCanvas(bitmap))
                {
                    canvas.Scale(scale);
                    DrawImage(canvas, context, layout, size);
                    canvas.Flush();

                    using (var image = SKImage.FromBitmap(bitmap))
                    using (var data = image.Encode(SKEncodedImageFormat.Png, PngQuality))
                    {
                        data.SaveTo(stream);
                    }
                }
            }
        }

        /// <summary>
        /// Writes the diagram as an SVG image to a stream.
        /// </summary>
        /// <param name="stream">Writable stream that receives the image.</param>
        /// <param name="options">Rendering settings. Default settings are used when null.</param>
        /// <exception cref="ArgumentNullException">Thrown when the stream is null.</exception>
        public void WriteSvg(Stream stream, Options.RenderOptions options)
        {
            if (stream == null)
            {
                throw new ArgumentNullException(nameof(stream));
            }

            using (var context = new RenderContext(options))
            {
                var layout = ComputeLayout(context);
                var size = ComputeImageSize(context, layout);

                using (var managedStream = new SKManagedWStream(stream))
                {
                    using (var canvas = SKSvgCanvas.Create(SKRect.Create(size), managedStream))
                    {
                        DrawImage(canvas, context, layout, size);
                    }

                    managedStream.Flush();
                }
            }
        }

        /// <summary>
        /// Computes the layout of the diagram.
        /// </summary>
        /// <param name="context">Rendering context.</param>
        /// <returns>The computed layout.</returns>
        protected abstract GraphLayout ComputeLayout(RenderContext context);

        /// <summary>
        /// Draws the diagram on a canvas whose origin is the top-left corner of the layout.
        /// </summary>
        /// <param name="canvas">Canvas to draw on.</param>
        /// <param name="context">Rendering context.</param>
        /// <param name="layout">Layout computed by <see cref="ComputeLayout"/>.</param>
        protected abstract void Draw(SKCanvas canvas, RenderContext context, GraphLayout layout);

        private SKSize ComputeImageSize(RenderContext context, GraphLayout layout)
        {
            var padding = context.Options.Padding;
            var titleWidth = context.MeasureText(_title, context.TitleFont);
            return new SKSize(
                Math.Max(layout.Size.Width, titleWidth) + padding * 2,
                layout.Size.Height + GetTitleHeight(context) + padding * 2);
        }

        private float GetTitleHeight(RenderContext context)
        {
            if (string.IsNullOrWhiteSpace(_title))
            {
                return 0f;
            }

            return context.TitleFont.Size * TitleLineHeightRatio + TitleSpacing;
        }

        private void DrawImage(SKCanvas canvas, RenderContext context, GraphLayout layout, SKSize size)
        {
            var padding = context.Options.Padding;
            canvas.Clear(context.Background);

            var titleHeight = GetTitleHeight(context);
            if (titleHeight > 0f)
            {
                var titleCenterY = padding + (titleHeight - TitleSpacing) / 2;
                context.DrawText(canvas, _title, size.Width / 2, titleCenterY, SKTextAlign.Center, context.TitleFont);
            }

            canvas.Save();
            canvas.Translate((size.Width - layout.Size.Width) / 2, padding + titleHeight);
            Draw(canvas, context, layout);
            canvas.Restore();
        }
    }
}
