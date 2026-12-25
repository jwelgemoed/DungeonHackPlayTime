using DungeonHack.Lights;
using FunAndGamesWithSharpDX.DirectX;
using FunAndGamesWithSharpDX.Engine;
using FunAndGamesWithSharpDX.Entities;
using SharpDX;

namespace DungeonHack.DirectX
{
    public interface IShader
    {
        void Dispose();
        void Initialize();
        void Render(int threadNumber, int indexCount, Matrix worldMatrix, Matrix viewMatrix, Matrix viewProjectionMatrix, Texture texture, Vector3 cameraPosition, Material material, float blendAmount = 1.0f, bool useDisplacementMap = true);
        void RenderImmediateContext(int indexCount, Matrix worldMatrix, Matrix viewMatrix, Matrix viewProjectionMatrix, Texture texture, Vector3 cameraPosition, Material material);
        void UpdateLightsFrameConstantBuffers(DirectionalLight[] directionalLight, DungeonHack.Lights.PointLight[] pointLight, Spotlight[] spotLight, int activePointLights, int activeSpotLights);
        void UpdateFrameConstantBuffers(ICamera camera);
    }
}