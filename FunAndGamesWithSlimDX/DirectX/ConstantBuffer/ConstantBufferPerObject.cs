using FunAndGamesWithSharpDX.Entities;
using SharpDX;
using System.Runtime.InteropServices;

namespace DungeonHack.DirectX.ConstantBuffer
{
    [StructLayout(LayoutKind.Sequential)]
    public struct ConstantBufferPerObject
    {
        // Stored untransposed; the HLSL declares it row_major.
        public Matrix WorldMatrix;
        public Material Material;
        public float BlendAmount;
        public int UseDisplacementMap;
        public Vector2 Pad;

        public static readonly int Stride = Marshal.SizeOf(typeof(ConstantBufferPerObject));
    }
}
