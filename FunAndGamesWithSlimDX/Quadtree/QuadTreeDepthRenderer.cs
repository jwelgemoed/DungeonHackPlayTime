using DungeonHack.Engine;
using DungeonHack.OcclusionCulling;
using DungeonHack.QuadTree;
using FunAndGamesWithSharpDX.Engine;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace DungeonHack.Quadtree
{
    public class QuadTreeDepthRenderer
    {
        private readonly Stack<QuadTreeNode>[] _nodeStack;
        private readonly int _threadCount;
        private readonly int _threadCountPerThread;
        private readonly DepthBuffer _depthBuffer;
        private readonly float _maxDistance;

        public QuadTreeDepthRenderer(DepthBuffer depthBuffer)
        {
            _threadCount = 4;
            _threadCountPerThread = 4;
            _nodeStack = new Stack<QuadTreeNode>[_threadCount * _threadCountPerThread];
            _depthBuffer = depthBuffer;
            _maxDistance = ConfigManager.ScreenFar;

            for (var i = 0; i < _threadCount * _threadCountPerThread; i++)
            {
                _nodeStack[i] = new Stack<QuadTreeNode>();
            }
        }

        public void DrawDepthQuadTree(QuadTreeNode node, Frustrum frustrum, ICamera camera)
        {
            _depthBuffer.ClearBuffer();

            DrawQuadMultiThread(0, node, frustrum, camera);

            _depthBuffer.CopyBufferToShadow();

            //for (int i = 0; i < _threadCount; i++)
            //{
            //    int j = i;
            //    _tasks[i] = new Task(() =>
            //    {
            //        switch (j)
            //        {
            //            case 0:
            //                DrawQuadMultiThread(0, node.Octant1, frustrum, camera);
            //                break;
            //            case 1:
            //                DrawQuadMultiThread(1, node.Octant2, frustrum, camera);
            //                break;
            //            case 2:
            //                DrawQuadMultiThread(2, node.Octant3, frustrum, camera);
            //                break;
            //            case 3:
            //                DrawQuadMultiThread(3, node.Octant4, frustrum, camera);
            //                break;
            //            default:
            //                DrawQuadMultiThread(0, node, frustrum, camera);
            //                break;
            //        }
            //    });

            //    _tasks[i].Start();
            //}

            //Task.WaitAll(_tasks);
        }

        private void DrawQuadMultiThread(int threadNumber, QuadTreeNode node,
                                            Frustrum frustrum, ICamera camera)
        {
            var tasks = new Task[_threadCountPerThread];
            var baseNumber = _threadCount * threadNumber;

            for (var i = 0; i < _threadCountPerThread; i++)
            {
                var j = i;
                tasks[i] = new Task(() =>
                {
                    switch (j)
                    {
                        case 0:
                            DrawQuadTreeIterative(baseNumber, node.Octant1, camera, frustrum);
                            break;
                        case 1:
                            DrawQuadTreeIterative(baseNumber + 1, node.Octant2, camera, frustrum);
                            break;
                        case 2:
                            DrawQuadTreeIterative(baseNumber + 2, node.Octant3, camera, frustrum);
                            break;
                        case 3:
                            DrawQuadTreeIterative(baseNumber + 3, node.Octant4, camera, frustrum);
                            break;
                        default:
                            DrawQuadTreeIterative(baseNumber, node, camera, frustrum);
                            break;
                    }
                });

                tasks[i].Start();
            }

            Task.WaitAll(tasks);
        }

        private void DrawQuadTreeIterative(int threadCount, QuadTreeNode root, ICamera camera, Frustrum frustrum)
        {
            _nodeStack[threadCount].Push(root);

            while (_nodeStack[threadCount].Count > 0)
            {
                var node = _nodeStack[threadCount].Pop();

                if (//!node.BoundingBox.ContainsOrIntersectsCamera(camera) &&
                    (frustrum.CheckBoundingBox(node.BoundingBox.BoundingBox) == 0
                    || node.BoundingBox.DistanceToCamera(camera) >= _maxDistance
                    || _depthBuffer.IsBoundingBoxOccluded(node.BoundingBox)))
                {
                    continue;
                }

                if (node.IsLeaf)
                {
                    foreach (var polygon in node.Polygons)
                    {
                        if (frustrum.CheckBoundingBox(polygon.BoundingBox.BoundingBox) == 0 || polygon.WorldVectors.Length != 6)
                            continue;

                        _depthBuffer.TransformPolygon(polygon.VertexData[0].Position, polygon.VertexData[1].Position, polygon.VertexData[2].Position, threadCount);
                        _depthBuffer.TransformPolygon(polygon.VertexData[3].Position, polygon.VertexData[4].Position, polygon.VertexData[5].Position, threadCount);
                    }

                    _depthBuffer.RasterizeTriangles(threadCount);
                }
                else
                {
                    if (node.Octant1 != null)
                    {
                        _nodeStack[threadCount].Push(node.Octant1);
                    }
                    if (node.Octant2 != null)
                    {
                        _nodeStack[threadCount].Push(node.Octant2);
                    }
                    if (node.Octant3 != null)
                    {
                        _nodeStack[threadCount].Push(node.Octant3);
                    }
                    if (node.Octant4 != null)
                    {
                        _nodeStack[threadCount].Push(node.Octant4);
                    }
                }
            }
        }
    }
}
