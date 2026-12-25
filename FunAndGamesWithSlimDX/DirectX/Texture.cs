using CommonDX;
using SharpDX.Direct3D11;
using SharpDX.WIC;
using System;
using System.Reflection;

namespace FunAndGamesWithSharpDX.DirectX
{
    public class Texture : IDisposable
    {
        public ShaderResourceView TextureData { get; private set; }
        public ShaderResourceView NormalMapData { get; private set; }
        public ShaderResourceView DisplacementMapData { get; private set; }
        public ShaderResourceView SpecularMapData { get; private set; }
        public BitmapSource BitmapSource { get; private set; }

        private readonly Device _device;

        public Texture(Device device)
        {
            _device = device;
        }

        public void LoadTexture(string fileName, Assembly resourceAssembly = null)
        {
            TextureData = LoadShaderResourceView(fileName, resourceAssembly, true);        
        }

        public void LoadNormalMap(string fileName, Assembly resourceAssembly = null)
        {
            NormalMapData = LoadShaderResourceView(fileName, resourceAssembly);
        }

        public void LoadDisplacementMap(string fileName, Assembly resourceAssembly = null)
        {
            DisplacementMapData = LoadShaderResourceView(fileName, resourceAssembly);
        }

        public void LoadSpecularMap(string fileName, Assembly resourceAssembly = null)
        {
            SpecularMapData = LoadShaderResourceView(fileName, resourceAssembly);
        }

        private ShaderResourceView LoadShaderResourceView(string fileName, Assembly resourceAssembly = null, bool srgb = false)
        {
            BitmapSource bitmapResource;

            if (resourceAssembly == null)
            {
                bitmapResource = TextureLoader.LoadBitmap(new SharpDX.WIC.ImagingFactory2(), fileName);
                BitmapSource = bitmapResource;
                var texture = TextureLoader.CreateTexture2DFromBitmap(_device, bitmapResource, srgb);
                return new ShaderResourceView(_device, texture);
            }
            else
            {
                using (var resourceStream = resourceAssembly.GetManifestResourceStream(fileName))
                {
                    bitmapResource = TextureLoader.LoadBitmap(new SharpDX.WIC.ImagingFactory2(), resourceStream);
                    BitmapSource = bitmapResource;
                    var texture = TextureLoader.CreateTexture2DFromBitmap(_device, bitmapResource, srgb);
                    return new ShaderResourceView(_device, texture);
                }
            }
        }
        public void Dispose()
        {
            if (TextureData != null)
                TextureData.Dispose();

            if (NormalMapData != null)
                NormalMapData.Dispose();

            if (DisplacementMapData != null)
                DisplacementMapData.Dispose();

            if (SpecularMapData != null)
                SpecularMapData.Dispose();
        }
    }
}
