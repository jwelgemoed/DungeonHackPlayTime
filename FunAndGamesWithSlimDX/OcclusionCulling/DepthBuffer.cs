using DungeonHack.Entities;
using FunAndGamesWithSharpDX.Engine;
using SharpDX;
using System.Collections.Generic;
using DungeonHack.Engine;
using System;

namespace DungeonHack.OcclusionCulling
{
    public struct Triangle
    {
        public Vector3 Vector0;
        public Vector3 Vector1;
        public Vector3 Vector2;
        public int MinX, MaxX, MinY, MaxY;
    }

    public class DepthBuffer
    {
        public int Width { get; set; }
        public int Height { get; set; }

        public int MaxDepth { get; set; }

        private readonly List<Triangle>[] _triangles;
        private readonly float[][] _threadBuffers;
        private readonly object _shadowBufferSync;
        private float[] _shadowBuffer;
        private float[] _nextShadowBuffer;
        public float[] Buffer;
        public float[] ShadowBuffer
        {
            get
            {
                lock (_shadowBufferSync)
                {
                    return _shadowBuffer;
                }
            }
        }

        private readonly ICamera _camera;
        private readonly float _halfWidth;
        private readonly float _halfHeight;

        public DepthBuffer(ICamera camera, int numberOfThreads)
        {
            _camera = camera;
            Width = ConfigManager.ScreenWidth / 8;
            Height = ConfigManager.ScreenHeight / 8;
            MaxDepth = 1;
            Buffer = new float[Width * Height];
            _shadowBuffer = new float[Width * Height];
            _nextShadowBuffer = new float[Width * Height];
            _shadowBufferSync = new object();

            for (var i = 0; i < Buffer.Length; i++)
            {
                Buffer[i] = MaxDepth;
                _shadowBuffer[i] = MaxDepth;
                _nextShadowBuffer[i] = MaxDepth;
            }

            _halfWidth = Width / 2;
            _halfHeight = Height / 2;
            _triangles = new List<Triangle>[numberOfThreads];
            _threadBuffers = new float[numberOfThreads][];

            for (var i = 0; i < numberOfThreads; i++)
            {
                _triangles[i] = new List<Triangle>();
                _threadBuffers[i] = new float[Width * Height];
            }
        }

        public void ClearBuffer()
        {
            for (int i = 0; i < Buffer.Length; i++)
            {
                Buffer[i] = MaxDepth;
            }

            for (int thread = 0; thread < _threadBuffers.Length; thread++)
            {
                for (int i = 0; i < _threadBuffers[thread].Length; i++)
                {
                    _threadBuffers[thread][i] = MaxDepth;
                }
            }
        }

        public void ClearShadowBuffer()
        {
            for (int i = 0; i < _nextShadowBuffer.Length; i++)
            {
                _nextShadowBuffer[i] = MaxDepth;
            }

            lock (_shadowBufferSync)
            {
                SwapShadowBuffers();
            }
        }

        public void LockShadowBuffer()
        {
        }

        public void UnlockShadowBuffer()
        {
        }

        public void CopyBufferToShadow()
        {
            MergeThreadBuffers();

            Array.Copy(Buffer, _nextShadowBuffer, Buffer.Length);

            lock (_shadowBufferSync)
            {
                SwapShadowBuffers();
            }
        }

        private void SwapShadowBuffers()
        {
            var previousShadowBuffer = _shadowBuffer;
            _shadowBuffer = _nextShadowBuffer;
            _nextShadowBuffer = previousShadowBuffer;
        }

        public bool IsBoundingBoxOccluded(AABoundingBox box)
        {
            var shadowBuffer = ShadowBuffer;
            var rasterVecs = new Vector3[3];
            var triangle = new Triangle();
            int minx, maxx, miny, maxy;
            float ndcX, ndcY;
            int index;
            Vector4 camVec;

            for (var i = 0; i < 12; i++)
            {
                //Triangle
                maxx = maxy = 0;
                miny = Height;
                minx = Width;

                for (var j = 0; j < 3; j++)
                {
                    index = i * 3 + j;

                    camVec = Multiply(_camera.ViewProjectionMatrix, box.Vectors[box.Indexes[index]]);

                    if (Math.Abs(camVec.W) < float.Epsilon)
                    {
                        return false;
                    }

                    ndcX = camVec.X / camVec.W;
                    ndcY = camVec.Y / camVec.W;

                    rasterVecs[j].X = (int)((ndcX + 1) * _halfWidth);/// 2 * Width);
                    rasterVecs[j].Y = (int)((1 - ndcY) * _halfHeight);/// 2 * Height);
                    rasterVecs[j].Z = camVec.Z / camVec.W;

                    if (rasterVecs[j].X > maxx)
                    {
                        maxx = (int)rasterVecs[j].X;

                        if (maxx >= Width)
                        {
                            //maxx = Width;
                            return false;
                        }
                    }

                    if (rasterVecs[j].X < minx)
                    {
                        minx = (int)rasterVecs[j].X;

                        if (minx < 0)
                        {
                            //minx = 0;
                            return false;
                        }
                    }

                    if (rasterVecs[j].Y > maxy)
                    {
                        maxy = (int)rasterVecs[j].Y;

                        if (maxy > Height)
                        {
                            //maxy = Height;
                            return false;
                        }
                    }

                    if (rasterVecs[j].Y < miny)
                    {
                        miny = (int)rasterVecs[j].Y;

                        if (miny < 0)
                        {
                            //miny = 0;
                            return false;
                        }
                    }

                    //if (rasterVecs[j].Z < 0)
                    //{
                    //    return false;
                    //}
                }

                //minx = MathUtil.Clamp(minx, 0, Width - 1);
                //maxx = MathUtil.Clamp(maxx, 0, Width - 1);
                //miny = MathUtil.Clamp(miny, 0, Height - 1);
                //maxy = MathUtil.Clamp(maxy, 0, Height - 1);

                triangle.Vector0 = rasterVecs[0];
                triangle.Vector1 = rasterVecs[1];
                triangle.Vector2 = rasterVecs[2];
                triangle.MinX = minx;
                triangle.MaxX = maxx;
                triangle.MinY = miny;
                triangle.MaxY = maxy;

                Point v0 = new Point((int)triangle.Vector0.X, (int)triangle.Vector0.Y);
                Point v1 = new Point((int)triangle.Vector1.X, (int)triangle.Vector1.Y);
                Point v2 = new Point((int)triangle.Vector2.X, (int)triangle.Vector2.Y);

                int A01 = v0.Y - v1.Y; int B01 = v1.X - v0.X;
                int A12 = v1.Y - v2.Y; int B12 = v2.X - v1.X;
                int A20 = v2.Y - v0.Y; int B20 = v0.X - v2.X;

                Point p = new Point(triangle.MinX, triangle.MinY);
                int area = Orient2d(v0, v1, v2);
                int w0_row = Orient2d(v1, v2, p);
                int w1_row = Orient2d(v2, v0, p);
                int w2_row = Orient2d(v0, v1, p);

                for (int y = triangle.MinY; y < triangle.MaxY; y++)
                {
                    int w0 = w0_row;
                    int w1 = w1_row;
                    int w2 = w2_row;

                    for (int x = triangle.MinX; x < triangle.MaxX; x++)
                    {
                        if (w0 >= 0 && w1 >= 0 && w2 >= 0 && area > 0)
                        {
                            float interZ = (triangle.Vector0.Z * w0 + triangle.Vector1.Z * w1 + triangle.Vector2.Z * w2) / area;
                            int bufLocation = (y * Width) + x;

                            if (interZ > 0 && interZ < shadowBuffer[bufLocation])
                            {
                                return false;
                            }
                        }

                        w0 += A12;
                        w1 += A20;
                        w2 += A01;
                    }

                    w0_row += B12;
                    w1_row += B20;
                    w2_row += B01;
                }
            }

            return true;
        }

        public bool TransformPolygon(Vector4[] vectors, int threadNumber)
        {
            return TransformPolygon(vectors[0], vectors[1], vectors[2], threadNumber);
        }

        public bool TransformPolygon(Vector4 vector0, Vector4 vector1, Vector4 vector2, int threadNumber)
        {
            var rasterVector0 = new Vector3();
            var rasterVector1 = new Vector3();
            var rasterVector2 = new Vector3();
            int minx, maxx, miny, maxy;
            maxx = maxy = 0;
            miny = Height;
            minx = Width;

            if (!TryTransformRasterVector(vector0, ref rasterVector0, ref minx, ref maxx, ref miny, ref maxy))
                return false;

            if (!TryTransformRasterVector(vector1, ref rasterVector1, ref minx, ref maxx, ref miny, ref maxy))
                return false;

            if (!TryTransformRasterVector(vector2, ref rasterVector2, ref minx, ref maxx, ref miny, ref maxy))
                return false;

            Vector3 u = rasterVector1 - rasterVector0;
            Vector3 v = rasterVector2 - rasterVector0;

            if ((u.X * v.Y - u.Y * v.X) < 0)
            {
                return false;
            }

            Triangle triangle = new Triangle()
            {
                Vector0 = rasterVector0,
                Vector1 = rasterVector1,
                Vector2 = rasterVector2,
                MinX = minx,
                MaxX = maxx,
                MinY = miny,
                MaxY = maxy
            };

            _triangles[threadNumber].Add(triangle);

            return true;
        }

        private bool TryTransformRasterVector(Vector4 vector, ref Vector3 rasterVector, ref int minx, ref int maxx, ref int miny, ref int maxy)
        {
            var cameraVector = Multiply(_camera.ViewProjectionMatrix, vector);

            if (Math.Abs(cameraVector.W) < float.Epsilon)
            {
                return false;
            }

            var ndcVectorX = cameraVector.X / cameraVector.W;
            var ndcVectorY = cameraVector.Y / cameraVector.W;

            rasterVector.X = (ndcVectorX + 1) * _halfWidth;
            rasterVector.Y = (1 - ndcVectorY) * _halfHeight;
            rasterVector.Z = cameraVector.Z / cameraVector.W;

            if (rasterVector.X > maxx)
            {
                maxx = (int)rasterVector.X;

                if (maxx >= Width)
                {
                    maxx = Width;
                }
            }

            if (rasterVector.X < minx)
            {
                minx = (int)rasterVector.X;

                if (minx < 0)
                {
                    minx = 0;
                }
            }

            if (rasterVector.Y > maxy)
            {
                maxy = (int)rasterVector.Y;

                if (maxy > Height)
                {
                    maxy = Height;
                }
            }

            if (rasterVector.Y < miny)
            {
                miny = (int)rasterVector.Y;

                if (miny < 0)
                {
                    miny = 0;
                }
            }

            return rasterVector.Z >= 0;
        }

        public void RasterizeTriangles(int threadNumber)
        {
            int A01, B01, A12, B12, A20, B20;
            int w0_row, w1_row, w2_row, w0, w1, w2;
            float interZ;
            int bufLocation;

            foreach (var triangle in _triangles[threadNumber])
            {
                Point v0 = new Point((int)triangle.Vector0.X, (int)triangle.Vector0.Y);
                Point v1 = new Point((int)triangle.Vector1.X, (int)triangle.Vector1.Y);
                Point v2 = new Point((int)triangle.Vector2.X, (int)triangle.Vector2.Y);

                A01 = v0.Y - v1.Y; B01 = v1.X - v0.X;
                A12 = v1.Y - v2.Y; B12 = v2.X - v1.X;
                A20 = v2.Y - v0.Y; B20 = v0.X - v2.X;

                Point p = new Point(triangle.MinX, triangle.MinY);
                int area = Orient2d(v0, v1, v2);

                if (area <= 0)
                    continue;

                w0_row = Orient2d(v1, v2, p);
                w1_row = Orient2d(v2, v0, p);
                w2_row = Orient2d(v0, v1, p);

                for (int y = triangle.MinY; y < triangle.MaxY; y++)
                {
                    w0 = w0_row;
                    w1 = w1_row;
                    w2 = w2_row;

                    for (int x = triangle.MinX; x < triangle.MaxX; x++)
                    {
                        if ((w0 >= 0 && w1 >= 0 && w2 >= 0) && (area > 0))
                        {
                            interZ = (triangle.Vector0.Z * w0 + triangle.Vector1.Z * w1 + triangle.Vector2.Z * w2) / area;
                            bufLocation = y * Width + x;

                            if (interZ > 0 && interZ < _threadBuffers[threadNumber][bufLocation])
                            {
                                _threadBuffers[threadNumber][bufLocation] = interZ;
                            }
                        }

                        w0 += A12;
                        w1 += A20;
                        w2 += A01;
                    }

                    w0_row += B12;
                    w1_row += B20;
                    w2_row += B01;
                }
            };

            _triangles[threadNumber].Clear();
        }

        private void MergeThreadBuffers()
        {
            for (int i = 0; i < Buffer.Length; i++)
            {
                var depth = MaxDepth * 1.0f;

                for (int thread = 0; thread < _threadBuffers.Length; thread++)
                {
                    if (_threadBuffers[thread][i] < depth)
                    {
                        depth = _threadBuffers[thread][i];
                    }
                }

                Buffer[i] = depth;
            }
        }

        private static int Orient2d(Point a, Point b, Point c)
        {
            return (b.X - a.X) * (c.Y - a.Y) - (b.Y - a.Y) * (c.X - a.X);
        }

        public static Vector4 Multiply(Matrix m, Vector4 v)
        {
            Vector4 ret;
            ret.X = v.X * m[0, 0] + v.Y * m[1, 0] + v.Z * m[2, 0] + v.W * m[3, 0];
            ret.Y = v.X * m[0, 1] + v.Y * m[1, 1] + v.Z * m[2, 1] + v.W * m[3, 1];
            ret.Z = v.X * m[0, 2] + v.Y * m[1, 2] + v.Z * m[2, 2] + v.W * m[3, 2];
            ret.W = v.X * m[0, 3] + v.Y * m[1, 3] + v.Z * m[2, 3] + v.W * m[3, 3];
            return ret;
        }
    }
}