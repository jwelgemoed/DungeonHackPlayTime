using System.Threading;
using DungeonHack.Engine;
using FunAndGamesWithSharpDX.Entities;
using SharpDX;
using SharpDX.Direct3D11;

namespace DungeonHack.DirectX
{
    public class BufferFactory
    {
        private readonly Device _device;

        public BufferFactory(Device device)
        {
            _device = device;
        }

        public Buffer GetVertexBuffer(Vertex[] vertexData)
        {
            Interlocked.Increment(ref GlobalItemCount.VertexBufferCount);

            using (var vertices = new DataStream(Vertex.SizeOf * vertexData.Length, true, true))
            {
                vertices.WriteRange(vertexData);
                vertices.Position = 0;

                return new Buffer(_device, vertices, Vertex.SizeOf * vertexData.Length
                        , ResourceUsage.Default, BindFlags.VertexBuffer, CpuAccessFlags.None, ResourceOptionFlags.None, Vertex.SizeOf);
            }
        }

        public Buffer GetIndexBuffer(short[] indexData)
        {
            Interlocked.Increment(ref GlobalItemCount.IndexBufferCount);

            var bufferSize = sizeof(short) * indexData.Length;
            using (var indexStream = new DataStream(bufferSize, true, true))
            {
                indexStream.WriteRange(indexData);
                indexStream.Position = 0;

                return new Buffer(_device, indexStream, bufferSize,
                                                               ResourceUsage.Default, BindFlags.IndexBuffer,
                                                               CpuAccessFlags.None, ResourceOptionFlags.None, 0);
            }
        }
    }
}
