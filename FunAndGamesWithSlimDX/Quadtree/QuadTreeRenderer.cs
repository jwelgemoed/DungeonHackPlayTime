using DungeonHack.OcclusionCulling;
using FunAndGamesWithSharpDX.Engine;
using System.Collections.Generic;
using System.Threading.Tasks;
using DungeonHack.Renderers;
using System.Threading;
using DungeonHack.Engine;

namespace DungeonHack.QuadTree
{
    public class QuadTreeRenderer
    {
        private readonly PolygonRenderer _renderer;
        private readonly Stack<QuadTreeNode>[] _nodeStack;
        private readonly int _threadCount;
        private readonly int _threadCountPerThread;
        private readonly Task[] _tasks;
        private readonly DepthBuffer _depthBuffer;
        private readonly RenderedItems _renderedItems;
        private readonly float _maxDistance;

        public int MeshesRendered;

        public QuadTreeRenderer(PolygonRenderer renderer, 
                                DepthBuffer depthBuffer, 
                                RenderedItems renderedItems)
        {
            _threadCount = 4;
            _threadCountPerThread = 4;
            _renderedItems = renderedItems;
            _renderer = renderer;
            _tasks = new Task[_threadCount];
            _nodeStack = new Stack<QuadTreeNode>[_threadCount * _threadCountPerThread];
            _depthBuffer = depthBuffer;
            _maxDistance = ConfigManager.ScreenFar;
            
            for (var i = 0; i < _threadCount * _threadCountPerThread; i++)
            {
                _nodeStack[i] = new Stack<QuadTreeNode>();
            }
        }

        public void DrawQuadTree(QuadTreeNode node, Frustrum frustrum, ICamera camera)
        {
            MeshesRendered = 0;

            if (ConfigManager.OcclussionCulling)
                _depthBuffer.LockShadowBuffer();

            for (var i = 0; i < _threadCount; i++)
            {
                var j = i;
                _tasks[i] = new Task(() =>
                {
                    switch (j)
                    {
                        case 0:
                            DrawQuadMultiThread(0, node.Octant1, frustrum, camera);
                            break;
                        case 1:
                            DrawQuadMultiThread(1, node.Octant2, frustrum, camera);
                            break;
                        case 2:
                            DrawQuadMultiThread(2, node.Octant3, frustrum, camera);
                            break;
                        case 3:
                            DrawQuadMultiThread(3, node.Octant4, frustrum, camera);
                            break;
                        default:
                            DrawQuadMultiThread(0, node, frustrum, camera);
                            break;
                    }
                });

                _tasks[i].Start();
            }

            Task.WaitAll(_tasks);

            if (ConfigManager.OcclussionCulling)
                _depthBuffer.UnlockShadowBuffer();

            var polygonsDrawn = 0;
            var thread = 0;

            _renderer.UpdateFrameConstantBuffers(camera);

            foreach(var list in _renderedItems.RenderedItemLists)
            {
                PolygonRenderer.SortForRendering(list);

                foreach (var polygon in list)
                {
                    _renderer.Render(thread, polygon, ref polygonsDrawn);
                    polygon.IsRenderedThisFrame = false;

                    //Render to minimap 
                    //Minimap.Render(polygon)
                }

                _renderer.FinalizeRender(thread);
                thread++;
            }

            _renderer.RenderAll();
        }

        private void DrawQuadMultiThread(int threadNumber, QuadTreeNode node, Frustrum frustrum, ICamera camera)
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
            _renderedItems.RenderedItemLists[threadCount].Clear();

            while (_nodeStack[threadCount].Count > 0)
            {
                var node = _nodeStack[threadCount].Pop();

                if (//!node.BoundingBox.ContainsOrIntersectsCamera(camera) &&
                    (frustrum.CheckBoundingBox(node.BoundingBox.BoundingBox) == 0
                        || node.BoundingBox.DistanceToCamera(camera) >= _maxDistance
                        || (ConfigManager.OcclussionCulling && _depthBuffer.IsBoundingBoxOccluded(node.BoundingBox))))
                {
                    continue;
                }

                if (node.IsLeaf)
                {
                    foreach (var polygon in node.Polygons)
                    {
                        if (polygon.IsRenderedThisFrame || frustrum.CheckBoundingBox(polygon.BoundingBox.BoundingBox) == 0)
                            continue;

                        polygon.IsRenderedThisFrame = true;
                        _renderedItems.RenderedItemLists[threadCount].Add(polygon);
                        Interlocked.Increment(ref MeshesRendered);
                    }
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
