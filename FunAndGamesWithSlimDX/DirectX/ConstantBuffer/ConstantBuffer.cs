using SharpDX;
using SharpDX.Direct3D11;
using System;
using System.Runtime.InteropServices;
using System.Threading;
using DungeonHack.Engine;

namespace DungeonHack.DirectX.ConstantBuffer
{
    public class ConstantBuffer<T> : IDisposable
    {
        private readonly DataStream _dataStream;
        
        public SharpDX.Direct3D11.Buffer Buffer { get; }

        public ConstantBuffer(Device device)
        {
            var size = Marshal.SizeOf(typeof(T));

            Buffer = new SharpDX.Direct3D11.Buffer(device, new BufferDescription
            {
                Usage = ResourceUsage.Default,
                BindFlags = BindFlags.ConstantBuffer,
                SizeInBytes = size,
                CpuAccessFlags = CpuAccessFlags.None,
                OptionFlags = ResourceOptionFlags.None,
                StructureByteStride = 0
            });

            _dataStream = new DataStream(size, true, true);

            Interlocked.Increment(ref GlobalItemCount.ConstantBufferCount);
        }

        public ConstantBuffer(Device device, ResourceUsage usage, CpuAccessFlags cpuAccessFlags)
        {
            var size = Marshal.SizeOf(typeof(T));

            Buffer = new SharpDX.Direct3D11.Buffer(device, new BufferDescription
            {
                Usage = usage,
                BindFlags = BindFlags.ConstantBuffer,
                SizeInBytes = size,
                CpuAccessFlags = cpuAccessFlags,
                OptionFlags = ResourceOptionFlags.None,
                StructureByteStride = 0
            });

            _dataStream = new DataStream(size, true, true);

            Interlocked.Increment(ref GlobalItemCount.ConstantBufferCount);
        }

        public void UpdateValue(DeviceContext context, T value)
        {
            // If no specific marshalling is needed, can use 
            // dataStream.Write(value) for better performance.
            Marshal.StructureToPtr(value, _dataStream.DataPointer, true);

            var dataBox = new DataBox(_dataStream.DataPointer, 0, 0);

            context.UpdateSubresource(dataBox, Buffer, 0);
        }

        public void Dispose()
        {
            if (_dataStream != null)
            {
                _dataStream.Dispose();
            }

            if (Buffer != null)
            {
                Buffer.Dispose();
            }

            Interlocked.Decrement(ref GlobalItemCount.ConstantBufferCount);
        }
    }
}
