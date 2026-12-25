csharp FunAndGamesWithSoftRenderer\SoftwareRenderer.cs
using System;
using System.Drawing;
using System.Numerics;
using System.Threading;

namespace FunAndGamesWithSoftRenderer
{
    public class SoftwareRenderer : IDisposable
    {
        private readonly object _lock = new object();
        private IntPtr _targetHandle;
        private Bitmap _framebuffer;
        private float[,] _zBuffer;
        private Graphics _cachedGraphics;

        public static int Width { get; set; } = 800;
        public static int Height { get; set; } = 600;
        public static bool Use4XMSAA { get; set; }
        public static bool FullScreen { get; set; }

        public static float ScreenNear { get; set; } = 0.1f;
        public static float ScreenFar { get; set; } = 1000f;

        // Matrices - engine expects these
        public Matrix4x4 WorldMatrix { get; set; } = Matrix4x4.Identity;
        public Matrix4x4 ProjectionMatrix { get; set; } = Matrix4x4.Identity;
        public Matrix4x4 OrthoMatrix { get; set; } = Matrix4x4.Identity;

        // simple "SwapChain" facade so existing code calling Renderer.SwapChain.Present can be adapted
        public SoftwareSwapChain SwapChain { get; private set; }

        public SoftwareRenderer()
        {
            SwapChain = new SoftwareSwapChain(this);
            CreateBuffers();
        }

        public void Initialize(IntPtr formHandle, int numberOfRenderingThreads)
        {
            _targetHandle = formHandle;
            CreateBuffers();
        }

        private void CreateBuffers()
        {
            lock (_lock)
            {
                _framebuffer?.Dispose();
                _framebuffer = new Bitmap(Width, Height, System.Drawing.Imaging.PixelFormat.Format32bppArgb);
                _zBuffer = new float[Width, Height];
                ClearZBuffer();
            }
        }

        public void OnResize()
        {
            CreateBuffers();
        }

        public void Clear(Color clearColor)
        {
            lock (_lock)
            {
                using (var g = Graphics.FromImage(_framebuffer))
                {
                    g.Clear(clearColor);
                }
                ClearZBuffer();
            }
        }

        private void ClearZBuffer()
        {
            for (int x = 0; x < Width; x++)
                for (int y = 0; y < Height; y++)
                    _zBuffer[x, y] = float.MaxValue;
        }

        // Basic pixel setter with z-test
        public void SetPixel(int x, int y, Color color, float depth)
        {
            if (x < 0 || x >= Width || y < 0 || y >= Height) return;
            lock (_lock)
            {
                if (depth < _zBuffer[x, y])
                {
                    _zBuffer[x, y] = depth;
                    _framebuffer.SetPixel(x, y, color);
                }
            }
        }

        // Simplified triangle draw using GDI polygon fill (no z-test); replace with proper rasterizer gradually
        public void DrawTriangle(PointF p0, PointF p1, PointF p2, Color color)
        {
            lock (_lock)
            {
                using (var g = Graphics.FromImage(_framebuffer))
                using (var brush = new SolidBrush(color))
                {
                    g.FillPolygon(brush, new[] { p0, p1, p2 });
                }
            }
        }

        // Present the framebuffer to the HWND
        public void Present(int syncInterval = 0, object presentFlags = null)
        {
            lock (_lock)
            {
                // Safe to create Graphics from HWND here; keep it simple for now.
                using (var g = Graphics.FromHwnd(_targetHandle))
                {
                    g.DrawImageUnscaled(_framebuffer, 0, 0);
                }
            }
        }

        public void Dispose()
        {
            lock (_lock)
            {
                _framebuffer?.Dispose();
                _framebuffer = null;
                _zBuffer = null;
            }
        }

        // Optional helper so existing code that expects a SwapChain.Present(...) can keep compiling.
        public class SoftwareSwapChain
        {
            private readonly SoftwareRenderer _parent;
            public SoftwareSwapChain(SoftwareRenderer parent) { _parent = parent; }
            public void Present(int syncInterval, object flags) { _parent.Present(syncInterval, flags); }
        }
    }
}