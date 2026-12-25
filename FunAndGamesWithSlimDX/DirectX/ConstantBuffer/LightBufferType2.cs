using SharpDX;
using System.Runtime.InteropServices;

namespace DungeonHack.DirectX.ConstantBuffer
{
    [StructLayout(LayoutKind.Sequential)]
    public struct LightBufferType2
    {
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 2)]
        public Vector4[] lightPosition;

        public static readonly int Stride = Marshal.SizeOf(typeof(MatrixBufferType));
    }
}
