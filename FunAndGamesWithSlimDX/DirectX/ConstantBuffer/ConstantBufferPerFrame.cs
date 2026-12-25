using DungeonHack.Lights;
using SharpDX;
using System.Runtime.InteropServices;

namespace DungeonHack.DirectX.ConstantBuffer
{
    //Pointlight size = 80 = 272
    [StructLayout(LayoutKind.Sequential, Size = 1696)]//Size=832)]
    public struct ConstantBufferPerFrame
    {
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
        public DirectionalLight[] DirectionalLight;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 10)]
        public Spotlight[] SpotLight;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 10)]
        public DungeonHack.Lights.PointLight[] PointLight;
        public Vector3 CameraPosition;
        public float FogStart;
        public float FogEnd;
        public int UseNormalMap;
        public float gMaxTessDistance;
        public float gMinTessDistance;
        public float gMinTessFactor;
        public float gMaxTessFactor;
        public int FogEnabled;
        public float pad;
        public int NumPointLights;
        public int NumSpotLights;
        public Vector2 CountPad;
        // Untransposed; the HLSL declares these row_major.
        public Matrix ViewMatrix;
        public Matrix ViewProjectionMatrix;
    }
}
