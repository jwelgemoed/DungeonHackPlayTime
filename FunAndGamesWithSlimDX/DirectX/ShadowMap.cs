using SharpDX;
using SharpDX.Direct3D11;
using SharpDX.Mathematics.Interop;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DungeonHack.DirectX
{
    public class ShadowMap
    {
        private readonly Device _device;
        private readonly int _width;
        private readonly int _height;

        private DepthStencilView _depthStencilView;
        private RawViewportF _viewport;
        public ShaderResourceView DepthMapSrv { get; private set; }

        public ShadowMap(Device device, int width, int height)
        {
            _device = device;
            _width = width;
            _height = height;

            _viewport = new RawViewportF
            {
                X = 0,
                Y = 0,
                Width = width,
                Height = height,
                MinDepth = 0.0f,
                MaxDepth = 1.0f
            };

            var descriptor = new Texture2DDescription
            {
                Width = width,
                Height = height,
                MipLevels = 1,
                ArraySize = 1,
                Format = SharpDX.DXGI.Format.R24G8_Typeless,
                SampleDescription = new SharpDX.DXGI.SampleDescription(1, 0),
                Usage = ResourceUsage.Default,
                BindFlags = BindFlags.DepthStencil | BindFlags.ShaderResource,
                CpuAccessFlags = 0,
                OptionFlags = 0
            };

            var depthMap = new Texture2D(_device, descriptor);

            var depthStencilViewDescriptor = new DepthStencilViewDescription
            {
                Flags = 0,
                Format = SharpDX.DXGI.Format.D24_UNorm_S8_UInt,
                Dimension = DepthStencilViewDimension.Texture2D,
            };

            _depthStencilView = new DepthStencilView(_device, depthMap, depthStencilViewDescriptor);

            var shaderResourceViewDescriptor = new ShaderResourceViewDescription
            {
                Format = SharpDX.DXGI.Format.R24_UNorm_X8_Typeless,
                Dimension = SharpDX.Direct3D.ShaderResourceViewDimension.Texture2D
            };

            DepthMapSrv = new ShaderResourceView(_device, depthMap, shaderResourceViewDescriptor);
        }

        public void BindDsvAndSetNullRenderTarget(DeviceContext context)
        {
            context.Rasterizer.SetViewports(new RawViewportF[] { _viewport });
            context.OutputMerger.SetRenderTargets(_depthStencilView, (RenderTargetView) null);
            context.ClearDepthStencilView(_depthStencilView, DepthStencilClearFlags.Depth, 1.0f, 0);
        }
    }
}
