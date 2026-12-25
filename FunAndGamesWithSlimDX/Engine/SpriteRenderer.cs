using System;
using SharpDX.Direct3D11;
using SpriteTextRenderer;

namespace FunAndGamesWithSharpDX.Engine
{
    public static class SpriteRenderer
    {
        private static SpriteTextRenderer.SharpDX.SpriteRenderer _gpuSpriteRenderer;

        public static void Initialize(Device device)
        {
            if (device == null)
                return;

            _gpuSpriteRenderer = new SpriteTextRenderer.SharpDX.SpriteRenderer(device);
        }

        public static void Initialize(object rendererOrDevice)
        {
            if (rendererOrDevice == null)
                return;

            if (rendererOrDevice is Device d)
            {
                Initialize(d);
                return;
            }

            var t = rendererOrDevice.GetType();
            var m = t.GetProperty("Device");
            if (m != null)
            {
                Initialize(m.GetValue(rendererOrDevice) as Device);
            }
        }

        public static void Draw(SharpDX.Direct3D11.ShaderResourceView texture, SharpDX.Vector2 position, SharpDX.Vector2 size)
        {
            if (_gpuSpriteRenderer != null)
            {
                _gpuSpriteRenderer.Draw(texture, position, size, CoordinateType.Absolute);
                return;
            }

        }

        public static void Draw(DirectX.Texture texture, SharpDX.Vector2 position, SharpDX.Vector2 size)
        {
            if (texture == null)
                return;

            if (_gpuSpriteRenderer != null && texture.TextureData != null)
            {
                _gpuSpriteRenderer.Draw(texture.TextureData, position, size, CoordinateType.Absolute);
            }
        }

        public static void FinalizeDraw()
        {
            if (_gpuSpriteRenderer != null)
                _gpuSpriteRenderer.Flush();
        }

        public static void Dispose()
        {
            if (_gpuSpriteRenderer != null)
            {
                _gpuSpriteRenderer.Dispose();
                _gpuSpriteRenderer = null;
            }

        }
    }
}