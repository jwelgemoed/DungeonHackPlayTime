using SharpDX;
using System.Runtime.InteropServices;

namespace DungeonHack.DirectX.ConstantBuffer
{
    [StructLayout(LayoutKind.Sequential)]
    public struct BufferUnpackConstantBuffer
    {
        public Vector4 Perspectives { get; set; }

        public Matrix ViewInv { get; set; }
    }
}
