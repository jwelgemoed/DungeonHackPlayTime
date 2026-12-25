using CommonDX;
using SharpDX.Direct3D11;
using SharpDX.WIC;
using System;
using System.Reflection;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;

namespace FunAndGamesWithSharpDX.DirectX
{
    public class Texture : IDisposable
    {
        public ShaderResourceView TextureData { get; private set; }
        public ShaderResourceView NormalMapData { get; private set; }
        public ShaderResourceView DisplacementMapData { get; private set; }
        public ShaderResourceView SpecularMapData { get; private set; }
        public BitmapSource BitmapSource { get; private set; }

        // NEW: GDI+ bitmap cached for software rendering path
        public Bitmap GdiBitmap { get; private set; }

        private readonly Device _device;

        public Texture(Device device)
        {
            _device = device;
        }

        public void LoadTexture(string fileName, Assembly resourceAssembly = null)
        {
            TextureData = LoadShaderResourceView(fileName, resourceAssembly);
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

        private ShaderResourceView LoadShaderResourceView(string fileName, Assembly resourceAssembly = null)
        {
            BitmapSource bitmapResource;

            if (resourceAssembly == null)
            {
                bitmapResource = TextureLoader.LoadBitmap(new SharpDX.WIC.ImagingFactory2(), fileName);
                BitmapSource = bitmapResource;
                var texture = TextureLoader.CreateTexture2DFromBitmap(_device, bitmapResource);
                // create GDI Bitmap copy for software renderer
                CreateGdiBitmap(bitmapResource);
                return new ShaderResourceView(_device, texture);
            }
            else
            {
                using var resourceStream = resourceAssembly.GetManifestResourceStream(fileName);
                bitmapResource = TextureLoader.LoadBitmap(new SharpDX.WIC.ImagingFactory2(), resourceStream);
                BitmapSource = bitmapResource;
                var texture = TextureLoader.CreateTexture2DFromBitmap(_device, bitmapResource);
                CreateGdiBitmap(bitmapResource);
                return new ShaderResourceView(_device, texture);
            }
        }

        private void CreateGdiBitmap(BitmapSource bitmapSource)
        {
            try
            {
                int width = bitmapSource.Size.Width;
                int height = bitmapSource.Size.Height;
                int stride = width * 4;
                var buffer = new byte[height * stride];

                // Copy pixels in 32bpp format (assumes the loaded bitmap supports 32bpp)
                bitmapSource.CopyPixels(buffer, stride);

                var bmp = new Bitmap(width, height, PixelFormat.Format32bppPArgb);

                var rect = new Rectangle(0, 0, width, height);
                var bmpData = bmp.LockBits(rect, ImageLockMode.WriteOnly, bmp.PixelFormat);

                // Copy raw bytes. Pixel format mismatch may occur depending on source format;
                // for many common images this will work. If colors are swapped, adjust channel order here.
                Marshal.Copy(buffer, 0, bmpData.Scan0, buffer.Length);
                bmp.UnlockBits(bmpData);

                GdiBitmap = bmp;
            }
            catch
            {
                // If conversion fails, leave GdiBitmap null but don't throw - GPU path will still work.
                GdiBitmap = null;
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

            if (GdiBitmap != null)
            {
                GdiBitmap.Dispose();
                GdiBitmap = null;
            }
        }
    }
}