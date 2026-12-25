using System;
using System.Drawing;
using SharpDX;
using SharpDX.DirectWrite;
using SharpDX.Direct3D11;
using FunAndGamesWithSharpDX.DirectX;

namespace FunAndGamesWithSharpDX.Engine
{
    public static class FontRenderer
    {
        private static SpriteTextRenderer.SharpDX.TextBlockRenderer _gpuTextBlockRenderer;
        private static SpriteTextRenderer.SharpDX.SpriteRenderer _gpuSpriteRenderer;
        private static object _lock = new object();

        // Software-side resources
        private static SoftwareRenderer _softwareRenderer;
        private static Graphics _gfx;
        private static Font _font;
        private static StringFormat _stringFormat;

        public static void Initialize(Device device, string fontName, FontWeight fontWeight, FontStyle fontStyle, FontStretch fontStretch, float fontSize)
        {
            if (device == null)
                return;

            // GPU path (existing)
            // create GPU sprite/text renderers via SpriteTextRenderer if needed
            _gpuSpriteRenderer = new SpriteTextRenderer.SharpDX.SpriteRenderer(device);
            _gpuTextBlockRenderer = new SpriteTextRenderer.SharpDX.TextBlockRenderer(_gpuSpriteRenderer, fontName, fontWeight, fontStyle, fontStretch, fontSize);
        }

        // Software-friendly initialize: accept software renderer instance (or device)
        public static void Initialize(object rendererOrDevice, string fontName, float fontSize)
        {
            if (rendererOrDevice == null)
                return;

            // GPU path
            if (rendererOrDevice is Device d)
            {
                Initialize(d, fontName, FontWeight.Normal, FontStyle.Normal, FontStretch.Normal, fontSize);
                return;
            }

            // Software renderer path
            if (rendererOrDevice is SoftwareRenderer sr)
            {
                _softwareRenderer = sr;
                _gfx = sr.GetBackBufferGraphics();
            }
            else
            {
                var t = rendererOrDevice.GetType();
                var m = t.GetMethod("GetBackBufferGraphics");
                if (m != null)
                {
                    _gfx = m.Invoke(rendererOrDevice, null) as Graphics;
                }
            }

            // Create a GDI+ font for drawing text in software mode
            try
            {
                _font = new Font(fontName ?? "Arial", fontSize);
            }
            catch
            {
                _font = new Font("Arial", fontSize);
            }

            _stringFormat = new StringFormat(StringFormat.GenericDefault);
        }

        public static void DrawText(string text, SharpDX.Vector2 position, Color4 color)
        {
            lock (_lock)
            {
                // GPU path
                if (_gpuTextBlockRenderer != null)
                {
                    _gpuTextBlockRenderer.DrawString(text, position, color);
                    return;
                }

                // Software path
                if (_gfx == null)
                {
                    if (_softwareRenderer != null)
                        _gfx = _softwareRenderer.GetBackBufferGraphics();
                }

                if (_gfx == null || string.IsNullOrEmpty(text))
                    return;

                var c = ToGdiColor(color);
                using (var brush = new SolidBrush(c))
                {
                    // Note: position is in pixels. DrawString uses float positions.
                    lock (_gfx)
                    {
                        _gfx.DrawString(text, _font, brush, position.X, position.Y, _stringFormat);
                    }
                }
            }
        }

        public static void FinalizeDraw()
        {
            if (_gpuSpriteRenderer != null)
                _gpuSpriteRenderer.Flush();
        }

        private static System.Drawing.Color ToGdiColor(Color4 c)
        {
            // Color4 components are float 0..1
            int a = (int)(Math.Max(0, Math.Min(1, c.Alpha)) * 255.0f);
            int r = (int)(Math.Max(0, Math.Min(1, c.Red)) * 255.0f);
            int g = (int)(Math.Max(0, Math.Min(1, c.Green)) * 255.0f);
            int b = (int)(Math.Max(0, Math.Min(1, c.Blue)) * 255.0f);
            return System.Drawing.Color.FromArgb(a, r, g, b);
        }
    }
}