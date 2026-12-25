using DungeonHack.DirectX.ConstantBuffer;
using FunAndGamesWithSharpDX.Engine;
using FunAndGamesWithSharpDX.Entities;
using SharpDX;
using SharpDX.Direct3D11;
using SharpDX.DXGI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace DungeonHack.DirectX
{
    public class GBuffer : IDisposable
    {
        private readonly SharpDX.Direct3D11.Device _device;
        private readonly ICamera _camera;

        // Texture formats
        private const Format depthStencilTextureFormat = Format.R24G8_Typeless;
        private const Format basicColorTextureFormat = Format.R8G8B8A8_UNorm;
        private const Format normalTextureFormat = Format.R11G11B10_Float;
        private const Format specPowTextureFormat = Format.R8G8B8A8_UNorm;

        // Render view formats
        private const Format depthStencilRenderViewFormat = Format.D24_UNorm_S8_UInt;
        private const Format basicColorRenderViewFormat = Format.R8G8B8A8_UNorm;
        private const Format normalRenderViewFormat = Format.R11G11B10_Float;
        private const Format specPowRenderViewFormat = Format.R8G8B8A8_UNorm;

        // Resource view formats
        private const Format depthStencilResourceViewFormat = Format.R24_UNorm_X8_Typeless;
        private const Format basicColorResourceViewFormat = Format.R8G8B8A8_UNorm;
        private const Format normalResourceViewFormat = Format.R11G11B10_Float;
        private const Format specPowResourceViewFormat = Format.R8G8B8A8_UNorm;

        private SharpDX.Direct3D11.Buffer _gBufferUnpackCB;
        private BufferUnpackConstantBuffer _bufferUnpackConstantBuffer;
        private Texture2D _depthStencilRT;
        public Texture2D ColorSpecIntensityRT { get; private set; }
        private Texture2D _normalRT;
        private Texture2D _specPowerRT;

        public DepthStencilView DepthStencilDSV { get; private set; }
        public DepthStencilView DepthStencilReadOnlyDSV { get; private set; }

        private RenderTargetView _colorSpecIntensintyRTV;
        private RenderTargetView _normalRTV;
        private RenderTargetView _specPowerRTV;

        public ShaderResourceView DepthView { get; private set; }
        public ShaderResourceView ColorView { get; private set; }
        public ShaderResourceView NormalView { get; private set; }
        public ShaderResourceView SpecPowerView { get; private set; }

        private DepthStencilState _depthStencilState;
        private DataStream _dataStream;

        public GBuffer(SharpDX.Direct3D11.Device device, ICamera camera)
        {
            _device = device;
            _camera = camera;
        }

        public void Init(uint width, uint height)
        {
            var dtd = new Texture2DDescription()
            {
                Width = (int)width,
                Height = (int)height,
                MipLevels = 1,
                ArraySize = 1,
                Format = Format.Unknown,
                SampleDescription = new SampleDescription(1, 0),
                Usage = ResourceUsage.Default,
                BindFlags = BindFlags.DepthStencil | BindFlags.ShaderResource,
                CpuAccessFlags = CpuAccessFlags.None,
                OptionFlags = ResourceOptionFlags.None
            };

            dtd.Format = depthStencilTextureFormat;
            _depthStencilRT = new Texture2D(_device, dtd);

            dtd.BindFlags = BindFlags.RenderTarget | BindFlags.ShaderResource;
            dtd.Format = basicColorTextureFormat;
            ColorSpecIntensityRT = new Texture2D(_device, dtd);

            dtd.Format = normalTextureFormat;
            _normalRT = new Texture2D(_device, dtd);

            dtd.Format = specPowTextureFormat;
            _specPowerRT = new Texture2D(_device, dtd);

            var dsvd = new DepthStencilViewDescription()
            {
                Format = depthStencilRenderViewFormat,
                Dimension = DepthStencilViewDimension.Texture2D,
                Flags = DepthStencilViewFlags.None
            };

            DepthStencilDSV = new DepthStencilView(_device, _depthStencilRT, dsvd);

            dsvd.Flags = DepthStencilViewFlags.ReadOnlyDepth | DepthStencilViewFlags.ReadOnlyStencil;
            DepthStencilReadOnlyDSV = new DepthStencilView(_device, _depthStencilRT, dsvd);

            var rtsvd = new RenderTargetViewDescription()
            {
                Format = basicColorRenderViewFormat,
                Dimension = RenderTargetViewDimension.Texture2D
            };

            _colorSpecIntensintyRTV = new RenderTargetView(_device, ColorSpecIntensityRT, rtsvd);

            rtsvd.Format = normalRenderViewFormat;
            _normalRTV = new RenderTargetView(_device, _normalRT, rtsvd);

            rtsvd.Format = specPowRenderViewFormat;
            _specPowerRTV = new RenderTargetView(_device, _specPowerRT, rtsvd);

            var dsrvd = new ShaderResourceViewDescription()
            {
                Format = depthStencilResourceViewFormat,
                Dimension = SharpDX.Direct3D.ShaderResourceViewDimension.Texture2D,
            };

            dsrvd.Texture2D.MipLevels = 1;
            DepthView = new ShaderResourceView(_device, _depthStencilRT, dsrvd);

            dsrvd.Format = basicColorResourceViewFormat;
            ColorView = new ShaderResourceView(_device, ColorSpecIntensityRT, dsrvd);

            dsrvd.Format = normalResourceViewFormat;
            NormalView = new ShaderResourceView(_device, _normalRT, dsrvd);

            dsrvd.Format = specPowResourceViewFormat;
            SpecPowerView = new ShaderResourceView(_device, _specPowerRT, dsrvd);

            var stencilMarkOp = new DepthStencilOperationDescription()
            {
                Comparison = Comparison.Always,
                DepthFailOperation = StencilOperation.Replace,
                FailOperation = StencilOperation.Replace,
                PassOperation = StencilOperation.Replace
            };

            var descDepth = new DepthStencilStateDescription()
            {
                IsDepthEnabled = true,
                DepthWriteMask = DepthWriteMask.All,
                DepthComparison = Comparison.Less,
                IsStencilEnabled = true,
                StencilReadMask = 0xff,
                StencilWriteMask = 0xff,
                FrontFace = stencilMarkOp,
                BackFace = stencilMarkOp
            };

            _depthStencilState = new DepthStencilState(_device, descDepth);

            _bufferUnpackConstantBuffer = new BufferUnpackConstantBuffer();

            var bufferSize = Marshal.SizeOf(typeof(BufferUnpackConstantBuffer));
            var cbDesc = new BufferDescription()
            {
                Usage = ResourceUsage.Dynamic,
                BindFlags = BindFlags.ConstantBuffer,
                CpuAccessFlags = CpuAccessFlags.Write,
                SizeInBytes = bufferSize
            };

            _gBufferUnpackCB = new SharpDX.Direct3D11.Buffer(_device, cbDesc);
            _dataStream = new DataStream(bufferSize, true, true);
        }

        public void PreRender(DeviceContext context)
        {
            context.ClearDepthStencilView(DepthStencilDSV, DepthStencilClearFlags.Depth | DepthStencilClearFlags.Stencil, 1.0f, 0);

            context.ClearRenderTargetView(_colorSpecIntensintyRTV, Colors.Black);
            context.ClearRenderTargetView(_normalRTV, Colors.Black);
            context.ClearRenderTargetView(_specPowerRTV, Colors.Black);

            context.OutputMerger.SetRenderTargets(DepthStencilDSV
                , new RenderTargetView[3] { _colorSpecIntensintyRTV, _normalRTV, _specPowerRTV });

            context.OutputMerger.SetDepthStencilState(_depthStencilState, 1);
        }

        public void PostRender(DeviceContext context)
        {
            context.InputAssembler.PrimitiveTopology = SharpDX.Direct3D.PrimitiveTopology.TriangleList;
            context.OutputMerger.SetRenderTargets(DepthStencilReadOnlyDSV, new RenderTargetView[3] { null, null, null });
        }

        public void PrepareForUnpack(DeviceContext context)
        {
            // If no specific marshalling is needed, can use 
            // dataStream.Write(value) for better performance.
            var proj = _camera.ProjectionMatrix;

            _bufferUnpackConstantBuffer.Perspectives = new Vector4()
            {
                X = 1.0f / proj[0, 0],
                Y = 1.0f / proj[1, 1],
                Z = proj[3, 2],
                W = -proj[2, 2]
            };

            var matInv = _camera.ViewMatrix;
            matInv.Invert();
            matInv.Transpose();

            _bufferUnpackConstantBuffer.ViewInv = matInv;
            
            Marshal.StructureToPtr(_bufferUnpackConstantBuffer, _dataStream.DataPointer, true);

            var dataBox = new DataBox(_dataStream.DataPointer, 0, 0);

            context.UpdateSubresource(dataBox, _gBufferUnpackCB, 0);
        }


        #region IDisposable Support
        private bool disposedValue = false; // To detect redundant calls

        protected virtual void Dispose(bool disposing)
        {
            if (!disposedValue)
            {
                if (disposing)
                {
                    _gBufferUnpackCB?.Dispose();
                    _depthStencilRT?.Dispose();
                    ColorSpecIntensityRT?.Dispose();
                    _normalRT?.Dispose();
                    _specPowerRT?.Dispose();

                    DepthStencilDSV?.Dispose();
                    DepthStencilReadOnlyDSV?.Dispose();

                    _colorSpecIntensintyRTV?.Dispose();
                    _normalRTV?.Dispose();
                    _specPowerRTV?.Dispose();

                    DepthView?.Dispose();
                    ColorView?.Dispose();
                    NormalView?.Dispose();
                    SpecPowerView?.Dispose();

                    _depthStencilState?.Dispose();
                }

                // TODO: free unmanaged resources (unmanaged objects) and override a finalizer below.
                // TODO: set large fields to null.

                disposedValue = true;
            }
        }

        // TODO: override a finalizer only if Dispose(bool disposing) above has code to free unmanaged resources.
        // ~GBuffer()
        // {
        //   // Do not change this code. Put cleanup code in Dispose(bool disposing) above.
        //   Dispose(false);
        // }

        // This code added to correctly implement the disposable pattern.
        public void Dispose()
        {
            // Do not change this code. Put cleanup code in Dispose(bool disposing) above.
            Dispose(true);
            // TODO: uncomment the following line if the finalizer is overridden above.
            // GC.SuppressFinalize(this);
        }
        #endregion
    }
}
