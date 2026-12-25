using DungeonHack.DataDictionaries;
using FunAndGamesWithSharpDX.DirectX;
using SharpDX;
using SharpDX.Direct2D1;
using SharpDX.DXGI;
using SharpDX.Mathematics.Interop;

namespace DungeonHack.Sprites
{
    public static class ItemSpriteRenderer
    {
        private static RenderTarget _renderTarget;

        private static SharpDX.Direct2D1.Device _device;

        private static SharpDX.Direct2D1.DeviceContext _deviceContext;

        private static Bitmap1 _target;
        private static SolidColorBrush _redBrush;
        private static SharpDX.DirectWrite.Factory _factoryDW;
        private static Surface _surface;

        private static BitmapProperties1 _bitmapProperties1;
        private static byte[] _buffer;
        private static Bitmap _backBufferBmp;

        public static void BeginRender()
        {
            _deviceContext.Target = _target;
            _deviceContext.BeginDraw();
        }

        public static void EndRender()
        {
            _deviceContext.EndDraw();
        }

        public static void RenderToScreen(Item item, Vector3 currentPosition, RawRectangleF size, TextureDictionary textures)
        {
            //foreach (var item in items)
            {
                var texture = textures.GetTexture(item.GetSpriteId(currentPosition.X, currentPosition.Z));

                var bitmap = Bitmap1.FromWicBitmap(_deviceContext, texture.BitmapSource);

                _deviceContext.DrawBitmap(bitmap, size, 1.0f, BitmapInterpolationMode.Linear);
            }

            // _deviceContext.FillRectangle(new SharpDX.Mathematics.Interop.RawRectangleF(0, 0, 100, 100), _redBrush);
            //_deviceContext.DrawBitmap(_backBufferBmp, 1.0f, BitmapInterpolationMode.Linear);

            //SpriteRenderer.Draw(new ShaderResourceView(renderer.Device, texture2d),
            //    new SharpDX.Vector2(0, 0), new SharpDX.Vector2(DepthBuffer.Width, DepthBuffer.Height));

        }

        public static void Setup(Renderer renderer)
        {
            _device = new SharpDX.Direct2D1.Device(renderer.DXGIDevice);
            _deviceContext = new SharpDX.Direct2D1.DeviceContext(_device, DeviceContextOptions.None);
            _surface = renderer.DXGISwapChain.GetBackBuffer<Surface>(0);

            var factory = new SharpDX.Direct2D1.Factory(SharpDX.Direct2D1.FactoryType.MultiThreaded, DebugLevel.Information);

            _renderTarget = new RenderTarget(factory, _surface,
                new RenderTargetProperties(
                    new PixelFormat(Format.R8G8B8A8_UNorm, SharpDX.Direct2D1.AlphaMode.Premultiplied)));

            _bitmapProperties1 = new BitmapProperties1(
                new PixelFormat(Format.R8G8B8A8_UNorm,
                        SharpDX.Direct2D1.AlphaMode.Premultiplied), 120, 120, BitmapOptions.Target | BitmapOptions.CannotDraw);

            _target = new Bitmap1(_deviceContext, _surface, _bitmapProperties1);

            _deviceContext.Target = _target;

            _redBrush = new SolidColorBrush(_deviceContext, new RawColor4(10, 0, 0, 10));

            _factoryDW = new SharpDX.DirectWrite.Factory();

            //_buffer = new byte[DepthBuffer.Width * DepthBuffer.Height * 4];
            //_backBufferBmp = new Bitmap(_deviceContext, new SharpDX.Size2(DepthBuffer.Width, DepthBuffer.Height),
            //    new BitmapProperties(_deviceContext.PixelFormat));
        }
    }
}
