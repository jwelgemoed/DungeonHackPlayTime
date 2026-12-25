using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DungeonHack.DirectX;
using DungeonHack.Engine;
using DungeonHack.Entities;
using DungeonHack.OcclusionCulling;
using FunAndGamesWithSharpDX.DirectX;
using FunAndGamesWithSharpDX.Engine;
using SharpDX;
using SharpDX.Direct2D1;
using SharpDX.DXGI;
using SharpDX.Mathematics.Interop;

namespace DungeonHack.Automap
{
    public static class AutomapRenderer
    {
        private static SharpDX.Direct2D1.Device _device;

        private static SharpDX.Direct2D1.DeviceContext _deviceContext;

        private static Bitmap1 _target;
        private static SolidColorBrush _redBrush;
        private static SolidColorBrush _blueBrush;

        private static SharpDX.DirectWrite.Factory _factoryDW;
        private static Surface _surface;

        private static BitmapProperties1 _bitmapProperties1;

        private const float MaxDistanceFromCamera = 1000.0f;
        private static int _width;
        private static int _height;
        private static float _halfWidth;
        private static float _halfHeight;
        private static SolidColorBrush _backgroundBrush;
        private static SolidColorBrush _yellowBrush;
        private static Ellipse _playerEllipse;

        public static void RenderToScreen(Renderer2D renderer, List<Polygon> polygons, ICamera camera)
        {
            // Get all polygons within a certain radius of the camera.
            var polygonsToRender = polygons.Where(x => x.PolygonType == PolygonType.Floor &&
                                                       x.BoundingBox.DistanceToCamera(camera) <= MaxDistanceFromCamera);

            var position = camera.GetPosition();

            _deviceContext.Target = _target;
            _deviceContext.BeginDraw();
            _deviceContext.FillRectangle(new RawRectangleF(0, 0, _width, _height), _backgroundBrush);
            var scaleFactor = ConfigManager.AutomapZoomFactor;

            foreach (var polygon in polygonsToRender)
            {
                var pos2X = ((polygon.WorldVectors[1].X - position.X) / scaleFactor) + _halfWidth;
                var pos2Y = (-(polygon.WorldVectors[1].Z - position.Z) / scaleFactor) + _halfHeight;

                var pos4X = ((polygon.WorldVectors[5].X - position.X) / scaleFactor) + _halfWidth;
                var pos4Y = (-(polygon.WorldVectors[5].Z - position.Z) / scaleFactor) + _halfHeight;

                var left = pos2X;
                var top = pos2Y;

                var right = pos4X;
                var bottom = pos4Y;

                if (left < 0 || top < 0 || right > _width || bottom > _height)
                    continue;

                _deviceContext.FillRectangle(new RawRectangleF(left, top, right, bottom), _yellowBrush);
            }

            _deviceContext.FillEllipse(_playerEllipse, _blueBrush);

            var direction = Vector3.Normalize(camera.LookAt - camera.EyeAt);

            _deviceContext.DrawLine(new RawVector2(_halfWidth, _halfHeight),
                                    new RawVector2((direction.X * 50) + _halfWidth, (-direction.Z * 50) + _halfHeight),
                                    _yellowBrush);

            _deviceContext.EndDraw();
        }

        public static void Setup(Renderer renderer, int width, int height)
        {
            _width = width;
            _height = height;
            _halfWidth = width / 2;
            _halfHeight = height / 2;
            _device = new SharpDX.Direct2D1.Device(renderer.DXGIDevice);
            _deviceContext = new SharpDX.Direct2D1.DeviceContext(_device, DeviceContextOptions.None);
            _surface = renderer.DXGISwapChain.GetBackBuffer<Surface>(0);

            var factory = new SharpDX.Direct2D1.Factory(SharpDX.Direct2D1.FactoryType.MultiThreaded, DebugLevel.Information);

            _bitmapProperties1 = new BitmapProperties1(
                new PixelFormat(Format.R8G8B8A8_UNorm,
                        SharpDX.Direct2D1.AlphaMode.Premultiplied), 120, 120, BitmapOptions.Target | BitmapOptions.CannotDraw);

            _target = new Bitmap1(_deviceContext, _surface, _bitmapProperties1);

            _deviceContext.Target = _target;

            _redBrush = new SolidColorBrush(_deviceContext, new RawColor4(10, 0, 0, 10));
            _blueBrush = new SolidColorBrush(_deviceContext, new RawColor4(0, 0, 10, 10));
            _yellowBrush = new SolidColorBrush(_deviceContext, Color.Yellow);
            _backgroundBrush = new SolidColorBrush(_deviceContext, Color.CornflowerBlue);
            _backgroundBrush.Opacity = 0.25f;

            _playerEllipse = new Ellipse(new RawVector2(_width / 2, _height / 2), 10, 10);
        }
    }
}
