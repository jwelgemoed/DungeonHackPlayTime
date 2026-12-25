csharp FunAndGamesWithSharpDX\DirectX\Renderer.cs
using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;

namespace DungeonHack.DirectX
{
    /// <summary>
    /// Software-backed renderer shim.
    /// Provides the same public surface as the original Renderer used by Engine,
    /// but uses an in-memory Bitmap/Graphics backbuffer and a simple Present implementation.
    /// This is a minimal, incremental replacement: convert SpriteRenderer/FontRenderer later
    /// to accept a Graphics/Bitmap instead of a GPU Device.
    /// </summary>
    public class SoftwareRenderer : IDisposable
    {
        // Public fields kept for compatibility. Replace usages progressively.
        public object RenderTarget; // placeholder for compatibility
        public SoftwareSwapChain SwapChain;
        public object Device; // placeholder for compatibility (was SharpDX Device)
        public object DXGIDevice;
        public object DXGISwapChain;
        public object ImmediateContext;
        public object[] DeferredContexts;
        public object[] CommandLists;
        public object DepthStencilView;
        public bool Check4XMSAAQualitySupport => false;

        public static int Width { get; set; } = 800;
        public static int Height { get; set; } = 600;
        public static bool Use4XMSAA { get; set; }
        public static bool FullScreen { get; set; }
        public static float ScreenNear { get; set; }
        public static float ScreenFar { get; set; }

        // Software backbuffer
        private Bitmap _backBuffer;
        private Graphics _backBufferGraphics;
        private BufferedGraphicsContext _bufferedContext;
        private BufferedGraphics _bufferedGraphics;
        private IntPtr _hwnd;
        private Control _presentControl;
        private bool _isDisposed;

        // For thread-safety in Present
        private readonly object _presentLock = new object();

        public Renderer()
        {
        }

        public void Initialize(IntPtr formHandle, int numberOfRenderingThreads)
        {
            _hwnd = formHandle;
            _presentControl = Control.FromHandle(formHandle);
            if (_presentControl == null)
                throw new InvalidOperationException("Cannot get Control from provided window handle.");

            Width = Width <= 0 ? _presentControl.ClientSize.Width : Width;
            Height = Height <= 0 ? _presentControl.ClientSize.Height : Height;

            CreateBackBuffer();
            SwapChain = new SoftwareSwapChain(this);
        }

        private void CreateBackBuffer()
        {
            DisposeBackBuffer();

            _backBuffer = new Bitmap(Width, Height, PixelFormat.Format32bppPArgb);
            _backBufferGraphics = Graphics.FromImage(_backBuffer);
            _backBufferGraphics.CompositingMode = System.Drawing.Drawing2D.CompositingMode.SourceOver;
            _bufferedContext = BufferedGraphicsManager.Current;
            _bufferedContext.MaximumBuffer = new Size(Width + 1, Height + 1);
            _bufferedGraphics = _bufferedContext.Allocate(_backBufferGraphics, _presentControl.ClientRectangle);
        }

        public void OnResize()
        {
            Width = _presentControl.ClientSize.Width;
            Height = _presentControl.ClientSize.Height;
            CreateBackBuffer();
        }

        /// <summary>
        /// Clear the software backbuffer to the requested color.
        /// Call before DrawScene draws into the backbuffer.
        /// </summary>
        public void Clear(System.Drawing.Color color)
        {
            if (_backBufferGraphics == null)
                return;

            lock (_presentLock)
            {
                _backBufferGraphics.Clear(color);
            }
        }

        // Minimal compatibility methods to match original Renderer surface
        public void TurnZBufferOff()
        {
            // No-op for software renderer (Z handling will be done in your rasterizer)
        }

        public void TurnZBufferOn()
        {
            // No-op
        }

        public void SetRasterizerState(object fillMode, object cullMode)
        {
            // No-op for now
        }

        public void SetBlendState(object[] contexts, bool blendState)
        {
            // No-op for now
        }

        public void TurnOnBlendState()
        {
            // No-op
        }

        public void TurnOffBlendState()
        {
            // No-op
        }

        public float AspectRatio()
        {
            return Width == 0 ? 1.0f : (float)Width / Height;
        }

        // Proper IDisposable implementation (CA1063)
        protected virtual void Dispose(bool disposing)
        {
            if (_isDisposed) return;

            if (disposing)
            {
                _bufferedGraphics?.Dispose();
                _bufferedContext = null;
                _backBufferGraphics?.Dispose();
                _backBuffer?.Dispose();
                // SwapChain does not hold unmanaged resources beyond this Renderer
                SwapChain = null;
            }

            _isDisposed = true;
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        ~Renderer()
        {
            Dispose(false);
        }

        private void DisposeBackBuffer()
        {
            _bufferedGraphics?.Dispose();
            _backBufferGraphics?.Dispose();
            _backBuffer?.Dispose();

            _bufferedGraphics = null;
            _backBufferGraphics = null;
            _backBuffer = null;
        }

        /// <summary>
        /// Internal method used by SoftwareSwapChain.Present to blit backbuffer to the window.
        /// </summary>
        internal void PresentBackBuffer()
        {
            if (_presentControl == null || _backBuffer == null)
                return;

            try
            {
                lock (_presentLock)
                {
                    // draw the backbuffer onto the control using the control's graphics
                    // use BeginInvoke to ensure we present on the UI thread if called from another thread
                    if (_presentControl.InvokeRequired)
                    {
                        _presentControl.BeginInvoke((Action)(() =>
                        {
                            using (var g = _presentControl.CreateGraphics())
                            {
                                g.DrawImageUnscaled(_backBuffer, 0, 0);
                            }
                        }));
                    }
                    else
                    {
                        using (var g = _presentControl.CreateGraphics())
                        {
                            g.DrawImageUnscaled(_backBuffer, 0, 0);
                        }
                    }
                }
            }
            catch (Exception)
            {
                // swallow exceptions during present; callers should handle fatal cases
            }
        }

        // Utility: provide access to the backbuffer for drawing operations (rasterizer, sprites, fonts)
        public Bitmap GetBackBufferBitmap() => _backBuffer;
        public Graphics GetBackBufferGraphics() => _backBufferGraphics;
    }

    /// <summary>
    /// Minimal swap chain abstraction for compatibility with existing code that calls Present.
    /// </summary>
    public class SoftwareSwapChain
    {
        private readonly Renderer _renderer;

        public SoftwareSwapChain(Renderer renderer)
        {
            _renderer = renderer;
        }

        /// <summary>
        /// Present the software backbuffer to the window.
        /// The parameters mirror the original Present call signature used in the codebase.
        /// </summary>
        public void Present(int syncInterval, object flags)
        {
            _renderer.PresentBackBuffer();
        }
    }
}