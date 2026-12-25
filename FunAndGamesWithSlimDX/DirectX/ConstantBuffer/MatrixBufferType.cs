using SharpDX;
using System.Runtime.InteropServices;

namespace DungeonHack.DirectX.ConstantBuffer
{
    [StructLayout(LayoutKind.Sequential)]
    public struct MatrixBufferType
    {
        public Matrix World;
        public Matrix View;
        public Matrix Projection;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 2)]
        public Matrix[] LightView;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 2)]
        public Matrix[] LightProjection;

        public static readonly int Stride = Marshal.SizeOf(typeof(MatrixBufferType));
    }
}
