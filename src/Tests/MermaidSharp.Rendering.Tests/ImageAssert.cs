using Microsoft.VisualStudio.TestTools.UnitTesting;
using SkiaSharp;
using System.Linq;
using System.Xml.Linq;

namespace MermaidSharp.Rendering.Tests
{
    /// <summary>
    /// Provides assertions and helpers for the images produced by the rendering extensions.
    /// </summary>
    internal static class ImageAssert
    {
        private static readonly byte[] PngSignature = { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A };

        /// <summary>
        /// Asserts that the bytes are a PNG image that can be decoded, and returns it.
        /// </summary>
        /// <param name="bytes">Bytes to check.</param>
        /// <returns>The decoded image.</returns>
        public static SKBitmap IsPng(byte[] bytes)
        {
            Assert.IsNotNull(bytes);
            Assert.IsGreaterThan(PngSignature.Length, bytes.Length, "The image is empty.");
            CollectionAssert.AreEqual(PngSignature, bytes.Take(PngSignature.Length).ToArray(), "Not a PNG file.");

            var bitmap = SKBitmap.Decode(bytes);
            Assert.IsNotNull(bitmap, "The PNG image cannot be decoded.");
            return bitmap;
        }

        /// <summary>
        /// Counts the pixels of an image that have exactly the specified color.
        /// </summary>
        /// <param name="bitmap">Image to inspect.</param>
        /// <param name="color">Color to count.</param>
        /// <returns>The number of matching pixels.</returns>
        public static int CountPixels(SKBitmap bitmap, SKColor color)
        {
            var count = 0;
            for (var y = 0; y < bitmap.Height; y++)
            {
                for (var x = 0; x < bitmap.Width; x++)
                {
                    if (bitmap.GetPixel(x, y) == color)
                    {
                        count++;
                    }
                }
            }

            return count;
        }

        /// <summary>
        /// Asserts that the text is a well-formed SVG document, and returns it.
        /// </summary>
        /// <param name="svg">Text to check.</param>
        /// <returns>The parsed document.</returns>
        public static XDocument IsSvg(string svg)
        {
            Assert.IsFalse(string.IsNullOrEmpty(svg), "The SVG document is empty.");
            var document = XDocument.Parse(svg);
            Assert.AreEqual("svg", document.Root.Name.LocalName);
            return document;
        }

        /// <summary>
        /// Gets the concatenated text content of an SVG document.
        /// </summary>
        /// <param name="document">SVG document.</param>
        /// <returns>The text of every text element, one per line.</returns>
        public static string GetText(XDocument document)
        {
            var texts = document.Descendants().Where(e => e.Name.LocalName == "text").Select(e => e.Value.Trim());
            return string.Join("\n", texts);
        }
    }
}
