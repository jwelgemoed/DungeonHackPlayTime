using DungeonHack.Engine;
using DungeonHack.OcclusionCulling;
using DungeonHack.OcTree;
using FunAndGamesWithSharpDX.Engine;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DungeonHack.Octree
{
    public class OcTreeDepthRenderer
    {
        private readonly Stack<OcTreeNode>[] _nodeStack;
        private readonly int _threadCount;
        private readonly int _threadCountPerThread;
        private readonly DepthBuffer _depthBuffer;
        private readonly float _maxDistance;

        public OcTreeDepthRenderer(DepthBuffer depthBuffer)
        {
            _threadCount = 8;
            _threadCountPerThread = 8;
            _nodeStack = new Stack<OcTreeNode>[_threadCount * _threadCountPerThread];
            _depthBuffer = depthBuffer;
            _maxDistance = ConfigManager.ScreenFar;

            for (var i = 0; i < _threadCount * _threadCountPerThread; i++)
            {
                _nodeStack[i] = new Stack<OcTreeNode>();
            }
        }

        public void DrawDepthOcTree(OcTreeNode node, Frustrum frustrum, ICamera camera)
        {
            _depthBuffer.ClearBuffer();

            DrawOcMultiThread(0, node, frustrum, camera);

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

        private void DrawOcMultiThread(int threadNumber, OcTreeNode node,
                                            Frustrum frustrum, ICamera camera)
        {
            var baseNumber = _threadCount * threadNumber;

            Parallel.For(0, _threadCountPerThread, i => DrawThreadOctant(baseNumber, i, node, camera, frustrum));
        }

        private void DrawThreadOctant(int baseNumber, int threadNumber, OcTreeNode node, ICamera camera, Frustrum frustrum)
        {
            switch (threadNumber)
            {
                case 0:
                    DrawOCTreeIterative(baseNumber, node.Octant1, camera, frustrum);
                    break;
                case 1:
                    DrawOCTreeIterative(baseNumber + 1, node.Octant2, camera, frustrum);
                    break;
                case 2:
                    DrawOCTreeIterative(baseNumber + 2, node.Octant3, camera, frustrum);
                    break;
                case 3:
                    DrawOCTreeIterative(baseNumber + 3, node.Octant4, camera, frustrum);
                    break;
                case 4:
                    DrawOCTreeIterative(baseNumber + 4, node.Octant5, camera, frustrum);
                    break;
                case 5:
                    DrawOCTreeIterative(baseNumber + 5, node.Octant6, camera, frustrum);
                    break;
                case 6:
                    DrawOCTreeIterative(baseNumber + 6, node.Octant7, camera, frustrum);
                    break;
                case 7:
                    DrawOCTreeIterative(baseNumber + 7, node.Octant8, camera, frustrum);
                    break;
                default:
                    DrawOCTreeIterative(baseNumber, node, camera, frustrum);
                    break;
            }
        }

        private void DrawOCTreeIterative(int threadCount, OcTreeNode root, ICamera camera, Frustrum frustrum)
        {
            if (root == null)
                return;

            _nodeStack[threadCount].Push(root);

            while (_nodeStack[threadCount].Count > 0)
            {
                var node = _nodeStack[threadCount].Pop();

                if (//!node.BoundingBox.ContainsOrIntersectsCamera(camera) &&
                    frustrum.CheckBoundingBox(node.BoundingBox.BoundingBox) == 0 || 
                    node.BoundingBox.DistanceToCamera(camera) >= _maxDistance || 
                    _depthBuffer.IsBoundingBoxOccluded(node.BoundingBox))
                {
                    continue;
                }

                if (node.IsLeaf)
                {
                    AddVisiblePolygonsToDepthBuffer(threadCount, node, frustrum);
                }
                else
                {
                    AddVisiblePolygonsToDepthBuffer(threadCount, node, frustrum);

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
                    if (node.Octant5 != null)
                    {
                        _nodeStack[threadCount].Push(node.Octant5);
                    }
                    if (node.Octant6 != null)
                    {
                        _nodeStack[threadCount].Push(node.Octant6);
                    }
                    if (node.Octant7 != null)
                    {
                        _nodeStack[threadCount].Push(node.Octant7);
                    }
                    if (node.Octant8 != null)
                    {
                        _nodeStack[threadCount].Push(node.Octant8);
                    }
                }
            }
        }

        private void AddVisiblePolygonsToDepthBuffer(int threadCount, OcTreeNode node, Frustrum frustrum)
        {
            if (node.Polygons == null || !node.Polygons.Any())
                return;

            foreach (var polygon in node.Polygons)
            {
                if (frustrum.CheckBoundingBox(polygon.BoundingBox.BoundingBox) == 0 || polygon.WorldVectors.Length != 6)
                    continue;

                _depthBuffer.TransformPolygon(polygon.VertexData[0].Position, polygon.VertexData[1].Position, polygon.VertexData[2].Position, threadCount);
                _depthBuffer.TransformPolygon(polygon.VertexData[3].Position, polygon.VertexData[4].Position, polygon.VertexData[5].Position, threadCount);
            };

            _depthBuffer.RasterizeTriangles(threadCount);
        }
    }
}
