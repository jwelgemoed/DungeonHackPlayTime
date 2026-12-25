using SharpDX;
using System.Runtime.InteropServices;

namespace DungeonHack.DirectX.ConstantBuffer
{
    [StructLayout(LayoutKind.Sequential)]
    public struct LightBufferType
    {
        public Color4 AmbientColor;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 2)]
        public Color4[] DiffuseColors;

        public static readonly int Stride = Marshal.SizeOf(typeof(MatrixBufferType));
    }
}
