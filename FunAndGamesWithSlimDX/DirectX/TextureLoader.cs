// Copyright (c) 2010-2013 SharpDX - Alexandre Mutel
// 
// Permission is hereby granted, free of charge, to any person obtaining a copy
// of this software and associated documentation files (the "Software"), to deal
// in the Software without restriction, including without limitation the rights
// to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
// copies of the Software, and to permit persons to whom the Software is
// furnished to do so, subject to the following conditions:
// 
// The above copyright notice and this permission notice shall be included in
// all copies or substantial portions of the Software.
// 
// THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
// IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
// FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
// AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
// LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
// OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN
// THE SOFTWARE.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CommonDX
{
    public class TextureLoader
    {
        /// <summary>
        /// Loads a bitmap using WIC.
        /// </summary>
        /// <param name="deviceManager"></param>
        /// <param name="filename"></param>
        /// <returns></returns>
        public static SharpDX.WIC.BitmapSource LoadBitmap(SharpDX.WIC.ImagingFactory2 factory, string filename)
        {
            var bitmapDecoder = new SharpDX.WIC.BitmapDecoder(
                factory,
                filename,
                SharpDX.WIC.DecodeOptions.CacheOnDemand
                );

            var formatConverter = new SharpDX.WIC.FormatConverter(factory);

            formatConverter.Initialize(
                bitmapDecoder.GetFrame(0),
                SharpDX.WIC.PixelFormat.Format32bppRGBA,
                SharpDX.WIC.BitmapDitherType.None,
                null,
                0.0,
                SharpDX.WIC.BitmapPaletteType.Custom);

            return formatConverter;
        }

        /// <summary>
        /// Loads a bitmap using WIC.
        /// </summary>
        /// <param name="deviceManager"></param>
        /// <param name="filename"></param>
        /// <returns></returns>
        public static SharpDX.WIC.BitmapSource LoadBitmap(SharpDX.WIC.ImagingFactory2 factory, Stream stream)
        {
            var bitmapDecoder = new SharpDX.WIC.BitmapDecoder(
                factory,
                stream,
                SharpDX.WIC.DecodeOptions.CacheOnDemand
                );

            var formatConverter = new SharpDX.WIC.FormatConverter(factory);

            formatConverter.Initialize(
                bitmapDecoder.GetFrame(0),
                SharpDX.WIC.PixelFormat.Format32bppRGBA,
                SharpDX.WIC.BitmapDitherType.None,
                null,
                0.0,
                SharpDX.WIC.BitmapPaletteType.Custom) ;

            return formatConverter;
        }

        /// <summary>
        /// Creates a <see cref="SharpDX.Direct3D11.Texture2D"/> from a WIC <see cref="SharpDX.WIC.BitmapSource"/>
        /// </summary>
        /// <param name="device">The Direct3D11 device</param>
        /// <param name="bitmapSource">The WIC bitmap source</param>
        /// <returns>A Texture2D</returns>
        public static SharpDX.Direct3D11.Texture2D CreateTexture2DFromBitmap(SharpDX.Direct3D11.Device device, SharpDX.WIC.BitmapSource bitmapSource, bool srgb = false)
        {
            int width = bitmapSource.Size.Width;
            int height = bitmapSource.Size.Height;
            int stride = width * 4;

            var level0 = new byte[height * stride];
            using (var buffer = new SharpDX.DataStream(level0.Length, true, true))
            {
                bitmapSource.CopyPixels(stride, buffer);
                buffer.Position = 0;
                buffer.ReadRange(level0, 0, level0.Length);
            }

            var levels = BuildMipChain(level0, width, height, srgb);
            var handles = new System.Runtime.InteropServices.GCHandle[levels.Count];
            try
            {
                var rects = new SharpDX.DataRectangle[levels.Count];
                int w = width;
                for (int i = 0; i < levels.Count; i++)
                {
                    handles[i] = System.Runtime.InteropServices.GCHandle.Alloc(levels[i], System.Runtime.InteropServices.GCHandleType.Pinned);
                    rects[i] = new SharpDX.DataRectangle(handles[i].AddrOfPinnedObject(), w * 4);
                    w = Math.Max(1, w / 2);
                }

                return new SharpDX.Direct3D11.Texture2D(device, new SharpDX.Direct3D11.Texture2DDescription()
                {
                    Width = width,
                    Height = height,
                    ArraySize = 1,
                    BindFlags = SharpDX.Direct3D11.BindFlags.ShaderResource,
                    Usage = SharpDX.Direct3D11.ResourceUsage.Immutable,
                    CpuAccessFlags = SharpDX.Direct3D11.CpuAccessFlags.None,
                    Format = srgb ? SharpDX.DXGI.Format.R8G8B8A8_UNorm_SRgb : SharpDX.DXGI.Format.R8G8B8A8_UNorm,
                    MipLevels = levels.Count,
                    OptionFlags = SharpDX.Direct3D11.ResourceOptionFlags.None,
                    SampleDescription = new SharpDX.DXGI.SampleDescription(1, 0),
                }, rects);
            }
            finally
            {
                foreach (var handle in handles)
                {
                    if (handle.IsAllocated)
                        handle.Free();
                }
            }
        }

        private static readonly float[] SrgbToLinear = BuildSrgbToLinear();

        private static float[] BuildSrgbToLinear()
        {
            var table = new float[256];
            for (int i = 0; i < 256; i++)
            {
                float c = i / 255f;
                table[i] = c <= 0.04045f ? c / 12.92f : (float)Math.Pow((c + 0.055f) / 1.055f, 2.4);
            }
            return table;
        }

        private static byte LinearToSrgb(float l)
        {
            l = Math.Max(0f, Math.Min(1f, l));
            float c = l <= 0.0031308f ? l * 12.92f : 1.055f * (float)Math.Pow(l, 1 / 2.4) - 0.055f;
            return (byte)(c * 255f + 0.5f);
        }

        // Box-filtered mip chain down to 1x1. sRGB colour is averaged in linear space; alpha is always linear.
        private static List<byte[]> BuildMipChain(byte[] level0, int width, int height, bool srgb)
        {
            var chain = new List<byte[]> { level0 };
            byte[] src = level0;
            int sw = width, sh = height;

            while (sw > 1 || sh > 1)
            {
                int dw = Math.Max(1, sw / 2), dh = Math.Max(1, sh / 2);
                var dst = new byte[dw * dh * 4];

                for (int y = 0; y < dh; y++)
                {
                    int y0 = Math.Min(sh - 1, y * 2), y1 = Math.Min(sh - 1, y * 2 + 1);
                    for (int x = 0; x < dw; x++)
                    {
                        int x0 = Math.Min(sw - 1, x * 2), x1 = Math.Min(sw - 1, x * 2 + 1);
                        int[] idx = { (y0 * sw + x0) * 4, (y0 * sw + x1) * 4, (y1 * sw + x0) * 4, (y1 * sw + x1) * 4 };
                        int d = (y * dw + x) * 4;

                        for (int c = 0; c < 4; c++)
                        {
                            float sum = 0;
                            foreach (var i in idx)
                                sum += (srgb && c < 3) ? SrgbToLinear[src[i + c]] : src[i + c] / 255f;
                            float avg = sum / 4f;
                            dst[d + c] = (srgb && c < 3) ? LinearToSrgb(avg) : (byte)(avg * 255f + 0.5f);
                        }
                    }
                }

                chain.Add(dst);
                src = dst;
                sw = dw;
                sh = dh;
            }

            return chain;
        }
    }
}
