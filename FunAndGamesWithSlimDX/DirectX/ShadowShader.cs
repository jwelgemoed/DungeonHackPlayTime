using DungeonHack.DirectX.ConstantBuffer;
using DungeonHack.Engine;
using SharpDX;
using SharpDX.D3DCompiler;
using SharpDX.Direct3D11;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace DungeonHack.DirectX
{
    public class ShadowShader : IDisposable
    {
        public const int NUMBER_OF_LIGHTS = 2;

        private VertexShader _vertexShader;
        private PixelShader _pixelShader;
        private InputLayout _inputLayout;
        private SamplerState _samplerStateWrap;
        private SamplerState _samplerStateClamp;

        private ConstantBuffer<MatrixBufferType> _matrixBufferType;
        private ConstantBuffer<LightBufferType> _lightBufferType;
        private ConstantBuffer<LightBufferType2> _lightBufferType2;

        private MatrixBufferType _constantBufferMatrixBufferType;
        private LightBufferType _constantBufferLightBufferType;
        private LightBufferType2 _constantBufferLightBufferType2;
        private bool disposedValue;

        public void Initialize(Device device)
        {
            var basePath = ConfigManager.ResourcePath;

            var fileName = basePath + @"\Shaders\Shadow.hlsl";

            var bytecode = ShaderBytecode.CompileFromFile(fileName, "ShadowVertexShader", "vs_5_0", GetShaderFlags());
            _vertexShader = new VertexShader(device, bytecode);

            var polygonLayout = new InputElement[3];

            polygonLayout[0].SemanticName = "POSITION";
            polygonLayout[0].SemanticIndex = 0;
            polygonLayout[0].Format = SharpDX.DXGI.Format.R32G32B32_Float;
            polygonLayout[0].Slot = 0;
            polygonLayout[0].AlignedByteOffset = 0;
            polygonLayout[0].Classification = InputClassification.PerVertexData;
            polygonLayout[0].InstanceDataStepRate = 0;

            polygonLayout[1].SemanticName = "TEXCOORD";
            polygonLayout[1].SemanticIndex = 0;
            polygonLayout[1].Format = SharpDX.DXGI.Format.R32G32_Float;
            polygonLayout[1].Slot = 0;
            polygonLayout[1].AlignedByteOffset = SharpDX.Direct3D11.InputElement.AppendAligned;
            polygonLayout[1].Classification = InputClassification.PerVertexData;
            polygonLayout[1].InstanceDataStepRate = 0;

            polygonLayout[2].SemanticName = "NORMAL";
            polygonLayout[2].SemanticIndex = 0;
            polygonLayout[2].Format = SharpDX.DXGI.Format.R32G32B32_Float;
            polygonLayout[2].Slot = 0;
            polygonLayout[2].AlignedByteOffset = InputElement.AppendAligned;
            polygonLayout[2].Classification = InputClassification.PerVertexData;
            polygonLayout[2].InstanceDataStepRate = 0;

            _inputLayout = new InputLayout(device, bytecode, polygonLayout);

            bytecode = ShaderBytecode.CompileFromFile(fileName, "ShadowPixelShader", "ps_5_0", GetShaderFlags());
            _pixelShader = new PixelShader(device, bytecode);
            
            bytecode.Dispose();

                CreateSamplerStates(device);
            }

            private static ShaderFlags GetShaderFlags()
            {
        #if DEBUG
                return ShaderFlags.Debug | ShaderFlags.SkipOptimization;
        #else
                return ShaderFlags.OptimizationLevel3;
        #endif
            }

            private void CreateSamplerStates(Device device)
            {
                _samplerStateWrap = new SamplerState(device,
                new SamplerStateDescription
                {
                    Filter = Filter.MinMagMipLinear,
                    AddressU = TextureAddressMode.Wrap,
                    AddressV = TextureAddressMode.Wrap,
                    AddressW = TextureAddressMode.Wrap,
                    MipLodBias = 0.0f,
                    MaximumAnisotropy = 1,
                    ComparisonFunction = Comparison.Always,
                    BorderColor = new SharpDX.Mathematics.Interop.RawColor4(0.0f, 0.0f, 0.0f, 0.0f),
                    MaximumLod = float.MaxValue   
                });

            _samplerStateClamp = new SamplerState(device,
                new SamplerStateDescription
                {
                    Filter = Filter.MinMagMipLinear,
                    AddressU = TextureAddressMode.Clamp,
                    AddressV = TextureAddressMode.Clamp,
                    AddressW = TextureAddressMode.Clamp,
                    MipLodBias = 0.0f,
                    MaximumAnisotropy = 1,
                    ComparisonFunction = Comparison.Always,
                    BorderColor = new SharpDX.Mathematics.Interop.RawColor4(0.0f, 0.0f, 0.0f, 0.0f),
                    MaximumLod = float.MaxValue
                });

            _matrixBufferType = new ConstantBuffer<MatrixBufferType>(device, ResourceUsage.Dynamic, CpuAccessFlags.Write);
            _constantBufferMatrixBufferType = new MatrixBufferType();

            _lightBufferType = new ConstantBuffer<LightBufferType>(device, ResourceUsage.Dynamic, CpuAccessFlags.Write);
            _constantBufferLightBufferType = new LightBufferType();

            _lightBufferType2 = new ConstantBuffer<LightBufferType2>(device, ResourceUsage.Dynamic, CpuAccessFlags.Write);
            _constantBufferLightBufferType2 = new LightBufferType2();

        }

        public void Render(DeviceContext deviceContext, int indexCount, Matrix worldMatrix, Matrix viewMatrix,
                            Matrix projectionMatrix, Matrix[] lightViewMatrices, Matrix[] lightProjectionMatrices,
                            ShaderResourceView texture, ShaderResourceView[] depthMapTextures, Vector3[] lightPositions,
                            Color4 ambientColor, Color4[] diffuseColors)
        {
            SetShaderParameters(deviceContext, worldMatrix, viewMatrix, projectionMatrix, lightViewMatrices, lightProjectionMatrices,
                                texture, depthMapTextures, lightPositions, ambientColor, diffuseColors);

            RenderShader(deviceContext, indexCount);
        }

        private void SetShaderParameters(DeviceContext deviceContext, Matrix worldMatrix, Matrix viewMatrix,
                                            Matrix projectionMatrix, Matrix[] lightViewMatrices, Matrix[] lightProjectionMatrices,
                                            ShaderResourceView texture, ShaderResourceView[] depthMapTextures,
                                            Vector3[] lightPositions, Color4 ambientColor, Color4[] diffuseColors)
        {
            _constantBufferMatrixBufferType.World = worldMatrix;
            _constantBufferMatrixBufferType.World.Transpose();
            _constantBufferMatrixBufferType.View = viewMatrix;
            _constantBufferMatrixBufferType.View.Transpose();
            _constantBufferMatrixBufferType.Projection = projectionMatrix;
            _constantBufferMatrixBufferType.Projection.Transpose();
            _constantBufferMatrixBufferType.LightView = lightViewMatrices;
            for (int i = 0; i < lightViewMatrices.Length; i++)
            {
                _constantBufferMatrixBufferType.LightView[i].Transpose();
            }
            _constantBufferMatrixBufferType.LightProjection = lightProjectionMatrices;
            for (int i = 0; i < lightProjectionMatrices.Length; i++)
            {
                _constantBufferMatrixBufferType.LightProjection[i].Transpose();
            }
            _matrixBufferType.UpdateValue(deviceContext, _constantBufferMatrixBufferType);

            deviceContext.VertexShader.SetConstantBuffer(0, _matrixBufferType.Buffer);

            deviceContext.PixelShader.SetShaderResource(0, texture);
            deviceContext.PixelShader.SetShaderResources(1, depthMapTextures);

            _constantBufferLightBufferType.AmbientColor = ambientColor;
            _constantBufferLightBufferType.DiffuseColors = diffuseColors;

            _lightBufferType.UpdateValue(deviceContext, _constantBufferLightBufferType);

            deviceContext.PixelShader.SetConstantBuffer(0, _lightBufferType.Buffer);

            _constantBufferLightBufferType2.lightPosition = lightPositions.Select(x => new Vector4(x.X, x.Y, x.Z, 0.0f)).ToArray();

            _lightBufferType2.UpdateValue(deviceContext, _constantBufferLightBufferType2);

            deviceContext.VertexShader.SetConstantBuffer(0, _lightBufferType2.Buffer);
        }        

        private void RenderShader(DeviceContext deviceContext, int indexCount)
        {
            deviceContext.InputAssembler.InputLayout = _inputLayout;

            deviceContext.VertexShader.Set(_vertexShader);
            deviceContext.PixelShader.Set(_pixelShader);

            deviceContext.DrawIndexed(indexCount, 0, 0);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (!disposedValue)
            {
                if (disposing)
                {
                    // TODO: dispose managed state (managed objects)
                }

                _matrixBufferType.Dispose();
                _lightBufferType.Dispose();
                _lightBufferType2.Dispose();
                _vertexShader.Dispose();
                _pixelShader.Dispose();
                _inputLayout.Dispose();
                _samplerStateClamp.Dispose();
                _samplerStateWrap.Dispose();
                
                disposedValue = true;
            }
        }

        // // TODO: override finalizer only if 'Dispose(bool disposing)' has code to free unmanaged resources
        // ~ShadowShader()
        // {
        //     // Do not change this code. Put cleanup code in 'Dispose(bool disposing)' method
        //     Dispose(disposing: false);
        // }

        public void Dispose()
        {
            // Do not change this code. Put cleanup code in 'Dispose(bool disposing)' method
            Dispose(disposing: true);
            GC.SuppressFinalize(this);
        }
    }
}
