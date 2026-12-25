using DungeonHack.Engine;
using FunAndGamesWithSharpDX.DirectX;
using SharpDX.D3DCompiler;
using SharpDX.Direct3D11;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DungeonHack.DirectX
{
    public class PointLight
    {
        private readonly Device _device;
        private readonly DeviceContext _immediateContext;
        private readonly DeviceContext[] _deferredContexts;

        public PointLight(Renderer renderer)
        {
            _device = renderer.Device;
            _immediateContext = renderer.ImmediateContext;
            _deferredContexts = renderer.DeferredContexts;
        }

        public void Initialize()
        {
            var basePath = ConfigManager.ResourcePath;

            var fileName = basePath + @"\Shaders\GBufferVis.hlsl";

            var bytecode = ShaderBytecode.CompileFromFile(fileName, "LightVertexShader", "vs_5_0",
                GetShaderFlags());
            var vertexShader = new VertexShader(_device, bytecode);
        }

        private static ShaderFlags GetShaderFlags()
        {
#if DEBUG
            return ShaderFlags.Debug | ShaderFlags.SkipOptimization;
#else
            return ShaderFlags.OptimizationLevel3;
#endif
        }

        private void CreateSamplers()
        {

        }
    }
}
