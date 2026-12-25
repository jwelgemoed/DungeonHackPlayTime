using System;
using System.Threading;
using DungeonHack.DirectX;
using DungeonHack.Engine;
using FunAndGamesWithSharpDX.Entities;
using SharpDX;
using SharpDX.Direct3D11;
using Buffer = SharpDX.Direct3D11.Buffer;

namespace DungeonHack.Entities
{
    public class Polygon : IDisposable
    {
        public Buffer VertexBuffer { get; set; }

        public Buffer IndexBuffer { get; set; }

        public Vertex[] VertexData;

        public Vector3[] WorldVectors;

        public Vector3 OriginVector;

        public Vector3 Direction;

        public short[] IndexData;

        public Model[] Model;

        public Vector3 Normal => VertexData[0].Normal;

        public AABoundingBox BoundingBox { get; set; }

        public int TextureIndex { get; set; }
        public int MaterialIndex { get; set; }

        public Matrix ScaleMatrix { get; set; }
        public Matrix TranslationMatrix { get; set; }
        public Matrix RotationMatrix { get; set; }
        public Matrix WorldMatrix { get; set; }

        public PolygonType PolygonType { get; set; }

        public bool IsRenderedThisFrame { get; set; }

        public Polygon()
        {
            ScaleMatrix = Matrix.Identity;
            TranslationMatrix = Matrix.Identity;
            RotationMatrix = Matrix.Identity;
            WorldMatrix = Matrix.Identity;
        }

        public void TransformToWorld()
        {
            //RecalculateWorldMatrix();

            WorldVectors = new Vector3[VertexData.Length];

            for (int i = 0; i < WorldVectors.Length; i++)
            {
                var vector = new Vector3(VertexData[i].Position.X, VertexData[i].Position.Y, VertexData[i].Position.Z);

                var vertex = Vector3.TransformCoordinate(vector, WorldMatrix);

                WorldVectors[i] = vertex;

                VertexData[i].Position = new Vector4(vertex.X, vertex.Y, vertex.Z, 1.0f);

                VertexData[i].Normal = Vector3.TransformNormal(
                    VertexData[i].Normal
                    , WorldMatrix);
            }

            var minimumVector = Vector3.TransformCoordinate(BoundingBox.BoundingBox.Minimum, WorldMatrix);
            var maximumVector = Vector3.TransformCoordinate(BoundingBox.BoundingBox.Maximum, WorldMatrix);


            BoundingBox = new AABoundingBox(new BoundingBox(minimumVector, maximumVector), null);
        }

        public void RecalculateWorldMatrix()
        {
            WorldMatrix = ScaleMatrix * RotationMatrix * TranslationMatrix;
            //WorldMatrix = WorldMatrix * TranslationMatrix;
        }

        public void Dispose()
        {
            if (VertexBuffer != null)
            {
                VertexBuffer.Dispose();
                Interlocked.Decrement(ref GlobalItemCount.VertexBufferCount);
            }

            if (IndexBuffer != null)
            {
                IndexBuffer.Dispose();
                Interlocked.Decrement(ref GlobalItemCount.IndexBufferCount);
            }

            BoundingBox?.Dispose();
        }
    }
}
