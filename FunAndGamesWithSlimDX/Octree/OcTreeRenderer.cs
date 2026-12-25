using DungeonHack.OcclusionCulling;
using FunAndGamesWithSharpDX.Engine;
using System.Collections.Generic;
using System.Threading.Tasks;
using DungeonHack.Renderers;
using System.Threading;
using DungeonHack.Engine;
using DungeonHack.Entities;
using SharpDX;
using System;
using System.Linq;

namespace DungeonHack.OcTree
{
    public class OcTreeRenderer
    {
        private readonly PolygonRenderer _renderer;
        private readonly Stack<OcTreeNode>[] _nodeStack;
        private readonly int _threadCount;
        private readonly int _threadCountPerThread;
        private readonly DepthBuffer _depthBuffer;
        private readonly RenderedItems _renderedItems;
        private readonly float _maxDistance;
        private readonly HashSet<Polygon> _renderedPolygons;

        public int MeshesRendered;

        public OcTreeRenderer(PolygonRenderer renderer, 
                                DepthBuffer depthBuffer, 
                                RenderedItems renderedItems,
                                int threadCount)
        {
            _threadCount = Math.Max(1, threadCount);
            _threadCountPerThread = 1;
            _renderedItems = renderedItems;
            _renderer = renderer;
            _nodeStack = new Stack<OcTreeNode>[_threadCount * _threadCountPerThread];
            _depthBuffer = depthBuffer;
            _maxDistance = ConfigManager.ScreenFar;
            _renderedPolygons = new HashSet<Polygon>();
            
            for (var i = 0; i < _threadCount * _threadCountPerThread; i++)
            {
                _nodeStack[i] = new Stack<OcTreeNode>();
            }
        }

        public void DrawOcTree(OcTreeNode node, Frustrum frustrum, ICamera camera)
        {
            MeshesRendered = 0;

            if (ConfigManager.OcclussionCulling)
                _depthBuffer.LockShadowBuffer();

            Parallel.For(0, _threadCount, i => DrawThreadOctant(i, node, frustrum, camera));

            if (ConfigManager.OcclussionCulling)
                _depthBuffer.UnlockShadowBuffer();

            var polygonsDrawn = 0;
            var thread = 0;

            _renderer.UpdateFrameConstantBuffers(camera);

            _renderedPolygons.Clear();

            foreach (var list in _renderedItems.RenderedItemLists)
            {
                foreach (var polygon in list
                    .OrderBy(polygon => polygon.MaterialIndex)
                    .ThenBy(polygon => polygon.TextureIndex)
                    .ThenBy(polygon => polygon.PolygonType))
                {
                    if (!_renderedPolygons.Add(polygon))
                        continue;

                    _renderer.Render(thread, polygon, ref polygonsDrawn);

                    //Render to minimap 
                    //Minimap.Render(polygon)
                }

                thread++;
            }

            for (int i = 0; i < _threadCount; i++)
            {
                _renderer.FinalizeRender(i);
            }

            _renderer.RenderAll();
        }

        public void DrawOcQuadTree(OcTreeNode node, Frustrum frustrum, ICamera camera)
        {
            DrawOcTree(node, frustrum, camera);
        }

        public void DrawOcTreeWithDynamic(OcTreeNode node, Frustrum frustrum, ICamera camera,
            Func<int, int> dynamicPolygonRenderFunc)
        //List<List<Polygon>> itemsToRender)
        {
            MeshesRendered = 0;

            if (ConfigManager.OcclussionCulling)
                _depthBuffer.LockShadowBuffer();

            Parallel.For(0, _threadCount, i => DrawThreadOctant(i, node, frustrum, camera));

            if (ConfigManager.OcclussionCulling)
                _depthBuffer.UnlockShadowBuffer();

            var polygonsDrawn = 0;
            var thread = 0;

            _renderer.UpdateFrameConstantBuffers(camera);

            _renderedPolygons.Clear();

            foreach (var list in _renderedItems.RenderedItemLists)
            {
                foreach (var polygon in list
                    .OrderBy(polygon => polygon.MaterialIndex)
                    .ThenBy(polygon => polygon.TextureIndex)
                    .ThenBy(polygon => polygon.PolygonType))
                {
                    if (!_renderedPolygons.Add(polygon))
                        continue;

                    _renderer.Render(thread, polygon, ref polygonsDrawn);

                    //Render to minimap 
                    //Minimap.Render(polygon)
                }

                thread++;
            }

            _renderer.TurnOnBlendState();

            if (dynamicPolygonRenderFunc != null)
            {
                polygonsDrawn = dynamicPolygonRenderFunc.Invoke(_threadCount);
            }

            //polygonsDrawn = DrawDynamicPolygons(_renderer, camera, itemsToRender, polygonsDrawn);

            _renderer.TurnOffBlendState();

            for (int i = 0; i < _threadCount; i++)
            {
                _renderer.FinalizeRender(i);
            }

            _renderer.RenderAll();
        }

        public void DrawOcQuadTreeWithDynamic(OcTreeNode node, Frustrum frustrum, ICamera camera,
            Func<int, int> dynamicPolygonRenderFunc)
        {
            DrawOcTreeWithDynamic(node, frustrum, camera, dynamicPolygonRenderFunc);
        }

        private int DrawDynamicPolygons(PolygonRenderer renderer, ICamera camera, List<List<Polygon>> itemsToRender, int polygonsDrawn)
        {
            foreach (var polygons in itemsToRender)
                foreach (var polygon in polygons)
                {
                    //orient polygon to always look towards camera;
                    var vector = Vector3.TransformCoordinate(polygon.OriginVector, polygon.WorldMatrix);
                    var oldWorldMatrix = polygon.WorldMatrix;
                    var cameraPosition = camera.GetPosition();

                    var angle = Math.Atan2(vector.X - cameraPosition.X, vector.Z - cameraPosition.Z) * (180.0 / Math.PI);

                    // Convert rotation into radians.
                    var rotation = (float)angle * 0.0174532925f;
                    polygon.RotationMatrix = Matrix.RotationY(rotation);
                    //polygon.WorldMatrix = Matrix.LookAtRH(vector, camera.EyeAt, Vector3.Up) * oldWorldMatrix;
                    // polygon.RotationMatrix = Matrix.LookAtRH(vector, camera.EyeAt, Vector3.Up); ;
                    polygon.RecalculateWorldMatrix();
                    //polygon.RecalculateWorldMatrix();

                    renderer.RenderWithSpriteTextures(_threadCount - 1, polygon, ref polygonsDrawn);
                    polygon.WorldMatrix = oldWorldMatrix;
                }

            return polygonsDrawn;
        }

        private void DrawOCMultiThread(int threadNumber, OcTreeNode node, Frustrum frustrum, ICamera camera)
        {
            var baseNumber = _threadCount * threadNumber;

            Parallel.For(0, 1, i => DrawOcTreeIterative(baseNumber, node, frustrum, camera));
        }

        private void DrawThreadOctant(int threadNumber, OcTreeNode node, Frustrum frustrum, ICamera camera)
        {
            switch (threadNumber)
            {
                case 0:
                    DrawRootAndChildOctant(0, node, node.Octant1, frustrum, camera);
                    break;
                case 1:
                    DrawOcTreeIterative(1, node.Octant2, frustrum, camera);
                    break;
                case 2:
                    DrawOcTreeIterative(2, node.Octant3, frustrum, camera);
                    break;
                case 3:
                    DrawOcTreeIterative(3, node.Octant4, frustrum, camera);
                    break;
                case 4:
                    DrawOcTreeIterative(4, node.Octant5, frustrum, camera);
                    break;
                case 5:
                    DrawOcTreeIterative(5, node.Octant6, frustrum, camera);
                    break;
                case 6:
                    DrawOcTreeIterative(6, node.Octant7, frustrum, camera);
                    break;
                case 7:
                    DrawOcTreeIterative(7, node.Octant8, frustrum, camera);
                    break;
                default:
                    DrawOcTreeIterative(0, node, frustrum, camera);
                    break;
            }
        }

        private void DrawRootAndChildOctant(int threadCount, OcTreeNode root, OcTreeNode childOctant, Frustrum frustrum, ICamera camera)
        {
            _renderedItems.RenderedItemLists[threadCount].Clear();

            if (root == null)
                return;

            if (frustrum.CheckBoundingBox(root.BoundingBox.BoundingBox) == 0
                || (ConfigManager.OcclussionCulling && _depthBuffer.IsBoundingBoxOccluded(root.BoundingBox)))
            {
                return;
            }

            AddVisiblePolygons(threadCount, root, frustrum);
            DrawOcTreeIterative(threadCount, childOctant, frustrum, camera, false);
        }

        private void DrawOcTreeIterative(int threadCount, OcTreeNode root, Frustrum frustrum, ICamera camera, bool clearRenderedItems = true)
        {
            if (root == null)
                return;

            if (clearRenderedItems)
                _renderedItems.RenderedItemLists[threadCount].Clear();

            _nodeStack[threadCount].Clear();
            _nodeStack[threadCount].Push(root);

            while (_nodeStack[threadCount].Count > 0)
            {
                var node = _nodeStack[threadCount].Pop();

                if (//!node.BoundingBox.ContainsOrIntersectsCamera(camera) &&
                    (frustrum.CheckBoundingBox(node.BoundingBox.BoundingBox) == 0
                       // || 
                       // node.BoundingBox.DistanceToCamera(camera) >= _maxDistance
                        || (ConfigManager.OcclussionCulling && _depthBuffer.IsBoundingBoxOccluded(node.BoundingBox))))
                {
                    continue;
                }

                if (node.IsLeaf)
                {
                    AddVisiblePolygons(threadCount, node, frustrum);
                }
                else
                {
                    AddVisiblePolygons(threadCount, node, frustrum);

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

        private void AddVisiblePolygons(int threadCount, OcTreeNode node, Frustrum frustrum)
        {
            if (node.Polygons == null || !node.Polygons.Any())
                return;

            foreach (var polygon in node.Polygons)
            {
                if (polygon.PolygonType != PolygonType.Wall && frustrum.CheckBoundingBox(polygon.BoundingBox.BoundingBox) == 0)
                    continue;

                _renderedItems.RenderedItemLists[threadCount].Add(polygon);
                Interlocked.Increment(ref MeshesRendered);
            }
        }
     }
}
