using DungeonHack.DirectX.ConstantBuffer;
using DungeonHack.Engine;
using DungeonHack.Lights;
using FunAndGamesWithSharpDX.DirectX;
using FunAndGamesWithSharpDX.Engine;
using FunAndGamesWithSharpDX.Entities;
using SharpDX;
using SharpDX.D3DCompiler;
using SharpDX.Direct3D11;
using Device = SharpDX.Direct3D11.Device;

namespace DungeonHack.DirectX
{
    public class LightShader : IShader
    {
        private Device _device;
        private DeviceContext _immediateContext;
        private DeviceContext[] _deferredContexts;
        private InputLayout _layout;

        private SamplerState _samplerState;
        private SamplerState _normalMapSamplerState;
        private SamplerState _displacementSamplerState;
        private InputElement[] _elements;
        private VertexShader _vertexShader;
        private PixelShader _pixelShader;
        private HullShader _hullShader;
        private DomainShader _domainShader;
        private ShaderResourceView[] _deferredDiffuseResources;
        private ShaderResourceView[] _deferredNormalResources;
        private ShaderResourceView[] _deferredSpecularResources;
        private ShaderResourceView[] _deferredDisplacementResources;
        private ShaderResourceView _immediateDiffuseResource;
        private ShaderResourceView _immediateNormalResource;
        private ShaderResourceView _immediateSpecularResource;
        private ShaderResourceView _immediateDisplacementResource;

        private ConstantBuffer<ConstantBufferPerObject> _immediateObjectConstantBuffer;
        private ConstantBuffer<ConstantBufferPerObject>[] _deferredObjectConstantBuffers;
        private ConstantBuffer<ConstantBufferPerFrame> _frameConstantBuffer;

        private ConstantBufferPerFrame _constantBufferPerFrame;
        private ConstantBufferPerObject _immediateConstantBufferPerObject;
        private ConstantBufferPerObject[] _deferredConstantBuffersPerObject;
        private SamplerState _specularMapSamplerState;

        // Pipeline mode per context: -1 unknown, 0 plain triangle list (VS/PS), 1 tessellated patches (VS/HS/DS/PS).
        private int[] _deferredPipelineMode;
        private int _immediatePipelineMode = -1;

        public LightShader(Renderer renderer)
        {
            _device = renderer.Device;
            _immediateContext = renderer.ImmediateContext;
            _deferredContexts = renderer.DeferredContexts;
        }

        public void Initialize()
        {
            _elements = Vertex.GetInputElements();

            var basePath = ConfigManager.ResourcePath;

            var fileName = basePath + @"\Shaders\LightTexture.hlsl";

            var bytecode = LoadShader(fileName, "vs", "LightVertexShader", "vs_5_0");
            _vertexShader = new VertexShader(_device, bytecode);

            _layout = new InputLayout(_device, bytecode, _elements);
            bytecode.Dispose();

            bytecode = LoadShader(fileName, "ps", "LightPixelShader", "ps_5_0");
            _pixelShader = new PixelShader(_device, bytecode);
            bytecode.Dispose();

            bytecode = LoadShader(fileName, "hs", "HS", "hs_5_0");
            _hullShader = new HullShader(_device, bytecode);
            bytecode.Dispose();

            bytecode = LoadShader(fileName, "ds", "DS", "ds_5_0");
            _domainShader = new DomainShader(_device, bytecode);
            bytecode.Dispose();

            _immediateObjectConstantBuffer = new ConstantBuffer<ConstantBufferPerObject>(_device, ResourceUsage.Dynamic, CpuAccessFlags.Write);
            _deferredObjectConstantBuffers = new ConstantBuffer<ConstantBufferPerObject>[_deferredContexts.Length];

            for (int i = 0; i < _deferredObjectConstantBuffers.Length; i++)
            {
                _deferredObjectConstantBuffers[i] = new ConstantBuffer<ConstantBufferPerObject>(_device, ResourceUsage.Dynamic, CpuAccessFlags.Write);
            }

            _frameConstantBuffer = new ConstantBuffer<ConstantBufferPerFrame>(_device);

            _constantBufferPerFrame = new ConstantBufferPerFrame();
            _immediateConstantBufferPerObject = new ConstantBufferPerObject();
            _deferredConstantBuffersPerObject = new ConstantBufferPerObject[_deferredContexts.Length];
            _deferredPipelineMode = new int[_deferredContexts.Length];
            for (int i = 0; i < _deferredPipelineMode.Length; i++) _deferredPipelineMode[i] = -1;
            _deferredDiffuseResources = new ShaderResourceView[_deferredContexts.Length];
            _deferredNormalResources = new ShaderResourceView[_deferredContexts.Length];
            _deferredSpecularResources = new ShaderResourceView[_deferredContexts.Length];
            _deferredDisplacementResources = new ShaderResourceView[_deferredContexts.Length];

            SamplerStateDescription samplerDesc = CreateSamplerStateDescription();

            _samplerState = new SamplerState(_device, samplerDesc);

            var normalMapSamplerDesc = CreateSamplerStateDescription();

            _normalMapSamplerState = new SamplerState(_device, normalMapSamplerDesc);

            var specularMapSamplerDesc = CreateSamplerStateDescription();

            _specularMapSamplerState = new SamplerState(_device, specularMapSamplerDesc);

            var displacementMapSamplerDesc = CreateSamplerStateDescription();

            _displacementSamplerState = new SamplerState(_device, displacementMapSamplerDesc);

            BindImmediateContext(_vertexShader, _pixelShader, _hullShader, _domainShader);

            _constantBufferPerFrame.gMaxTessDistance = 100;
            _constantBufferPerFrame.gMinTessDistance = 250;
            _constantBufferPerFrame.gMinTessFactor = 1;
            _constantBufferPerFrame.gMaxTessFactor = 27;

            BindDeferredContexts(_vertexShader, _pixelShader, _hullShader, _domainShader);
        }

        // Prefers the .cso produced at build time (see DungeonHack.Assets.targets); falls back to compiling the .hlsl.
        private static ShaderBytecode LoadShader(string hlslPath, string stage, string entryPoint, string profile)
        {
            var csoPath = System.IO.Path.ChangeExtension(hlslPath, "." + stage + ".cso");

            if (System.IO.File.Exists(csoPath) &&
                System.IO.File.GetLastWriteTimeUtc(csoPath) >= System.IO.File.GetLastWriteTimeUtc(hlslPath))
            {
                return new ShaderBytecode(System.IO.File.ReadAllBytes(csoPath));
            }

            return ShaderBytecode.CompileFromFile(hlslPath, entryPoint, profile, GetShaderFlags()).Bytecode;
        }

        private static ShaderFlags GetShaderFlags()
            {
        #if DEBUG
                return ShaderFlags.Debug | ShaderFlags.SkipOptimization;
        #else
                return ShaderFlags.OptimizationLevel3;
        #endif
            }

        private static SamplerStateDescription CreateSamplerStateDescription()
        {
            return new SamplerStateDescription
            {
                Filter = Filter.Anisotropic,
                AddressU = TextureAddressMode.Wrap,
                AddressV = TextureAddressMode.Wrap,
                AddressW = TextureAddressMode.Wrap,
                MipLodBias = 0.0f,
                MaximumAnisotropy = 16,
                ComparisonFunction = Comparison.Always,
                BorderColor = Colors.Black,
                MinimumLod = 0,
                MaximumLod = float.MaxValue
            };
        }

        private void BindImmediateContext(VertexShader vertexShader, PixelShader pixelShader, HullShader hullShader, DomainShader domainShader)
        {
            _immediateContext.InputAssembler.InputLayout = _layout;
            _immediateContext.InputAssembler.PrimitiveTopology = SharpDX.Direct3D.PrimitiveTopology.PatchListWith3ControlPoints;

            _immediateContext.VertexShader.SetConstantBuffer(0, _immediateObjectConstantBuffer.Buffer);
            _immediateContext.VertexShader.SetConstantBuffer(1, _frameConstantBuffer.Buffer);

            _immediateContext.PixelShader.SetConstantBuffer(0, _immediateObjectConstantBuffer.Buffer);
            _immediateContext.PixelShader.SetConstantBuffer(1, _frameConstantBuffer.Buffer);
            _immediateContext.PixelShader.SetSampler(0, _samplerState);
            _immediateContext.PixelShader.SetSampler(1, _normalMapSamplerState);
            _immediateContext.PixelShader.SetSampler(2, _specularMapSamplerState);

            _immediateContext.DomainShader.SetConstantBuffer(0, _immediateObjectConstantBuffer.Buffer);
            _immediateContext.DomainShader.SetConstantBuffer(1, _frameConstantBuffer.Buffer);
            _immediateContext.DomainShader.SetSampler(3, _displacementSamplerState);

            _immediateContext.HullShader.SetConstantBuffer(0, _immediateObjectConstantBuffer.Buffer);
            _immediateContext.HullShader.SetConstantBuffer(1, _frameConstantBuffer.Buffer);

            _immediateContext.VertexShader.Set(vertexShader);
            _immediateContext.PixelShader.Set(pixelShader);
            _immediateContext.HullShader.Set(hullShader);
            _immediateContext.DomainShader.Set(domainShader);
        }

        private void BindDeferredContexts(VertexShader vertexShader, PixelShader pixelShader, HullShader hullShader, DomainShader domainShader)
        {
            for (int i = 0; i < _deferredContexts.Length; i++)
            {
                _deferredContexts[i].InputAssembler.InputLayout = _layout;
                _deferredContexts[i].InputAssembler.PrimitiveTopology = SharpDX.Direct3D.PrimitiveTopology.PatchListWith3ControlPoints;
                _deferredContexts[i].VertexShader.SetConstantBuffer(0, _deferredObjectConstantBuffers[i].Buffer);
                _deferredContexts[i].VertexShader.SetConstantBuffer(1, _frameConstantBuffer.Buffer);
                _deferredContexts[i].PixelShader.SetConstantBuffer(0, _deferredObjectConstantBuffers[i].Buffer);
                _deferredContexts[i].PixelShader.SetConstantBuffer(1, _frameConstantBuffer.Buffer);
                _deferredContexts[i].PixelShader.SetSampler(0, _samplerState);
                _deferredContexts[i].PixelShader.SetSampler(1, _normalMapSamplerState);
                _deferredContexts[i].PixelShader.SetSampler(2, _specularMapSamplerState);
                _deferredContexts[i].DomainShader.SetConstantBuffer(0, _deferredObjectConstantBuffers[i].Buffer);
                _deferredContexts[i].DomainShader.SetConstantBuffer(1, _frameConstantBuffer.Buffer);
                _deferredContexts[i].DomainShader.SetSampler(3, _displacementSamplerState);
                _deferredContexts[i].HullShader.SetConstantBuffer(0, _deferredObjectConstantBuffers[i].Buffer);
                _deferredContexts[i].HullShader.SetConstantBuffer(1, _frameConstantBuffer.Buffer);
                _deferredContexts[i].VertexShader.Set(vertexShader);
                _deferredContexts[i].PixelShader.Set(pixelShader);
                _deferredContexts[i].HullShader.Set(hullShader);
                _deferredContexts[i].DomainShader.Set(domainShader);
            }
        }

        public void Render(int threadNumber, 
                            int indexCount, 
                            Matrix worldMatrix, 
                            Matrix viewMatrix, 
                            Matrix viewProjectionMatrix, 
                            Texture texture, 
                            Vector3 cameraPosition, 
                            Material material,
                            float blendAmount = 0.0f,
                            bool useDisplacementMap = true)
        {
            var constantBufferPerObject = _deferredConstantBuffersPerObject[threadNumber];
            constantBufferPerObject.WorldMatrix = worldMatrix;
            constantBufferPerObject.Material = material;
            constantBufferPerObject.BlendAmount = blendAmount;
            constantBufferPerObject.UseDisplacementMap = useDisplacementMap ? 1 : 0;

            _deferredConstantBuffersPerObject[threadNumber] = constantBufferPerObject;
            _deferredObjectConstantBuffers[threadNumber].UpdateValueDiscard(_deferredContexts[threadNumber], ref constantBufferPerObject);

            SetPipelineMode(_deferredContexts[threadNumber], ref _deferredPipelineMode[threadNumber], useDisplacementMap);
            SetDeferredResources(threadNumber, texture);

            _deferredContexts[threadNumber].DrawIndexed(indexCount, 0, 0);
        }

        public void RenderImmediateContext(int indexCount,
                            Matrix worldMatrix,
                            Matrix viewMatrix,
                            Matrix viewProjectionMatrix,
                            Texture texture,
                            Vector3 cameraPosition,
                            Material material)
        {
            _immediateConstantBufferPerObject.WorldMatrix = worldMatrix;
            _immediateConstantBufferPerObject.Material = material;
            _immediateConstantBufferPerObject.UseDisplacementMap = 1;

            _immediateObjectConstantBuffer.UpdateValueDiscard(_immediateContext, ref _immediateConstantBufferPerObject);

            SetPipelineMode(_immediateContext, ref _immediatePipelineMode, true);
            SetImmediateResources(texture);

            _immediateContext.DrawIndexed(indexCount, 0, 0);
        }

        // Only surfaces that use displacement need the HS/DS stages; everything else takes the plain VS/PS path.
        private void SetPipelineMode(DeviceContext context, ref int currentMode, bool tessellated)
        {
            int mode = tessellated ? 1 : 0;
            if (currentMode == mode)
                return;

            if (tessellated)
            {
                context.InputAssembler.PrimitiveTopology = SharpDX.Direct3D.PrimitiveTopology.PatchListWith3ControlPoints;
                context.HullShader.Set(_hullShader);
                context.DomainShader.Set(_domainShader);
            }
            else
            {
                context.InputAssembler.PrimitiveTopology = SharpDX.Direct3D.PrimitiveTopology.TriangleList;
                context.HullShader.Set(null);
                context.DomainShader.Set(null);
            }

            currentMode = mode;
        }

        private void SetDeferredResources(int threadNumber, Texture texture)
        {
            if (_deferredDiffuseResources[threadNumber] != texture.TextureData)
            {
                _deferredContexts[threadNumber].PixelShader.SetShaderResource(0, texture.TextureData);
                _deferredDiffuseResources[threadNumber] = texture.TextureData;
            }

            if (_deferredNormalResources[threadNumber] != texture.NormalMapData)
            {
                _deferredContexts[threadNumber].PixelShader.SetShaderResource(1, texture.NormalMapData);
                _deferredNormalResources[threadNumber] = texture.NormalMapData;
            }

            if (_deferredSpecularResources[threadNumber] != texture.SpecularMapData)
            {
                _deferredContexts[threadNumber].PixelShader.SetShaderResource(2, texture.SpecularMapData);
                _deferredSpecularResources[threadNumber] = texture.SpecularMapData;
            }

            if (_deferredDisplacementResources[threadNumber] != texture.DisplacementMapData)
            {
                _deferredContexts[threadNumber].DomainShader.SetShaderResource(0, texture.DisplacementMapData);
                _deferredDisplacementResources[threadNumber] = texture.DisplacementMapData;
            }
        }

        private void SetImmediateResources(Texture texture)
        {
            if (_immediateDiffuseResource != texture.TextureData)
            {
                _immediateContext.PixelShader.SetShaderResource(0, texture.TextureData);
                _immediateDiffuseResource = texture.TextureData;
            }

            if (_immediateNormalResource != texture.NormalMapData)
            {
                _immediateContext.PixelShader.SetShaderResource(1, texture.NormalMapData);
                _immediateNormalResource = texture.NormalMapData;
            }

            if (_immediateSpecularResource != texture.SpecularMapData)
            {
                _immediateContext.PixelShader.SetShaderResource(2, texture.SpecularMapData);
                _immediateSpecularResource = texture.SpecularMapData;
            }

            if (_immediateDisplacementResource != texture.DisplacementMapData)
            {
                _immediateContext.DomainShader.SetShaderResource(0, texture.DisplacementMapData);
                _immediateDisplacementResource = texture.DisplacementMapData;
            }
        }

        public void UpdateFrameConstantBuffers(ICamera camera)
        {
            _constantBufferPerFrame.CameraPosition = camera.EyeAt;
            _constantBufferPerFrame.ViewMatrix = camera.ViewMatrix;
            _constantBufferPerFrame.ViewProjectionMatrix = camera.RenderViewProjectionMatrix;
            _frameConstantBuffer.UpdateValue(_immediateContext, _constantBufferPerFrame);
            ResetResourceCache();

            for (int i=0; i< _deferredContexts.Length; i++)
            {
                _frameConstantBuffer.UpdateValue(_deferredContexts[i], _constantBufferPerFrame);
            }
        }

        private void ResetResourceCache()
        {
            _immediateDiffuseResource = null;
            _immediateNormalResource = null;
            _immediateSpecularResource = null;
            _immediateDisplacementResource = null;
            _immediatePipelineMode = -1;

            for (int i = 0; i < _deferredContexts.Length; i++)
            {
                _deferredDiffuseResources[i] = null;
                _deferredNormalResources[i] = null;
                _deferredSpecularResources[i] = null;
                _deferredDisplacementResources[i] = null;
                _deferredPipelineMode[i] = -1;
            }
        }

        public void UpdateLightsFrameConstantBuffers(DirectionalLight[] directionalLight, DungeonHack.Lights.PointLight[] pointLight, Spotlight[] spotLight, int activePointLights, int activeSpotLights)
        {
            _constantBufferPerFrame.NumPointLights = activePointLights;
            _constantBufferPerFrame.NumSpotLights = activeSpotLights;
            _constantBufferPerFrame.DirectionalLight = directionalLight;
            _constantBufferPerFrame.PointLight = pointLight;
            _constantBufferPerFrame.SpotLight = spotLight;
            _constantBufferPerFrame.FogStart = ConfigManager.FogStart;
            _constantBufferPerFrame.FogEnd = ConfigManager.FogEnd;
            _constantBufferPerFrame.UseNormalMap = ConfigManager.UseNormalMap;
            _constantBufferPerFrame.FogEnabled = ConfigManager.FogEnabled;
        }

        public void Dispose()
        {
            if (_layout != null)
                _layout.Dispose();

            if (_samplerState != null)
                _samplerState.Dispose();

            if (_normalMapSamplerState != null)
                _normalMapSamplerState.Dispose();

            if (_specularMapSamplerState != null)
                _specularMapSamplerState.Dispose();

            if (_displacementSamplerState != null)
                _displacementSamplerState.Dispose();

            if (_vertexShader != null)
                _vertexShader.Dispose();

            if (_pixelShader != null)
                _pixelShader.Dispose();

            if (_hullShader != null)
                _hullShader.Dispose();

            if (_domainShader != null)
                _domainShader.Dispose();

            if (_frameConstantBuffer != null)
                _frameConstantBuffer.Dispose();

            if (_immediateObjectConstantBuffer != null)
                _immediateObjectConstantBuffer.Dispose();

            if (_deferredObjectConstantBuffers != null)
            {
                for (int i = 0; i < _deferredObjectConstantBuffers.Length; i++)
                {
                    if (_deferredObjectConstantBuffers[i] != null)
                        _deferredObjectConstantBuffers[i].Dispose();
                }
            }
        }

     }
}
