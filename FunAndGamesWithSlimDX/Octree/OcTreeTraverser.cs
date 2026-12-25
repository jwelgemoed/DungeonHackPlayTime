using DungeonHack.Entities;
using FunAndGamesWithSharpDX.Engine;
using System.Collections.Generic;
using SharpDX;
using DungeonHack.OcTree;

namespace DungeonHack.Octree
{
    public class OcTreeTraverser
    {
        private readonly OcTreeNode _rootNode;
        private readonly Stack<OcTreeNode> _nodeStack;

        public OcTreeTraverser(OcTreeNode rootNode)
        {
            _rootNode = rootNode;
            _nodeStack = new Stack<OcTreeNode>();
        }

        public void PlaceItemInLeafNode(Item item)
        {
            _nodeStack.Clear();
            _nodeStack.Push(_rootNode);

            while (_nodeStack.Count > 0)
            {
                var node = _nodeStack.Pop();

                if (node.IsLeaf)
                {
                    if (item.LeafNodeOCTree != null)
                    {
                        item.LeafNodeOCTree.Polygons.Remove(item.Polygon);
                        item.LeafNodeOCTree = null;
                    }

                    node.Polygons.Add(item.Polygon);
                    item.LeafNodeOCTree = node;
                }
                else
                {
                    if (node.Octant1 != null && node.Octant1.BoundingBox.ContainsOrIntersectsItem(item.Polygon.BoundingBox))
                    {
                        _nodeStack.Push(node.Octant1);
                    }
                    if (node.Octant2 != null && node.Octant2.BoundingBox.ContainsOrIntersectsItem(item.Polygon.BoundingBox))
                    {
                        _nodeStack.Push(node.Octant2);
                    }
                    if (node.Octant3 != null && node.Octant3.BoundingBox.ContainsOrIntersectsItem(item.Polygon.BoundingBox))
                    {
                        _nodeStack.Push(node.Octant3);
                    }
                    if (node.Octant4 != null && node.Octant4.BoundingBox.ContainsOrIntersectsItem(item.Polygon.BoundingBox))
                    {
                        _nodeStack.Push(node.Octant4);
                    }
                    if (node.Octant5 != null && node.Octant5.BoundingBox.ContainsOrIntersectsItem(item.Polygon.BoundingBox))
                    {
                        _nodeStack.Push(node.Octant5);
                    }
                    if (node.Octant6 != null && node.Octant6.BoundingBox.ContainsOrIntersectsItem(item.Polygon.BoundingBox))
                    {
                        _nodeStack.Push(node.Octant6);
                    }
                    if (node.Octant7 != null && node.Octant7.BoundingBox.ContainsOrIntersectsItem(item.Polygon.BoundingBox))
                    {
                        _nodeStack.Push(node.Octant7);
                    }
                    if (node.Octant8 != null && node.Octant8.BoundingBox.ContainsOrIntersectsItem(item.Polygon.BoundingBox))
                    {
                        _nodeStack.Push(node.Octant8);
                    }
                }
            }
        }

        public OcTreeNode FindCurrentLeafNodeForBoundingSphere(BoundingSphere boundingSphere)
        {
            _nodeStack.Clear();
            _nodeStack.Push(_rootNode);
            OcTreeNode intersectingLeaf = null;

            while (_nodeStack.Count > 0)
            {
                var node = _nodeStack.Pop();

                if (node.IsLeaf)
                {
                    if (node.BoundingBox.BoundingBox.Contains(boundingSphere) == ContainmentType.Contains)
                    {
                        return node;
                    }

                    intersectingLeaf = intersectingLeaf ?? node;
                }
                else
                {
                    if (node.Octant1 != null && node.Octant1.BoundingBox.ContainsOrIntersectsBoundingSphere(boundingSphere))
                    {
                        _nodeStack.Push(node.Octant1);
                    }
                    if (node.Octant2 != null && node.Octant2.BoundingBox.ContainsOrIntersectsBoundingSphere(boundingSphere))
                    {
                        _nodeStack.Push(node.Octant2);
                    }
                    if (node.Octant3 != null && node.Octant3.BoundingBox.ContainsOrIntersectsBoundingSphere(boundingSphere))
                    {
                        _nodeStack.Push(node.Octant3);
                    }
                    if (node.Octant4 != null && node.Octant4.BoundingBox.ContainsOrIntersectsBoundingSphere(boundingSphere))
                    {
                        _nodeStack.Push(node.Octant4);
                    }
                    if (node.Octant5 != null && node.Octant5.BoundingBox.ContainsOrIntersectsBoundingSphere(boundingSphere))
                    {
                        _nodeStack.Push(node.Octant5);
                    }
                    if (node.Octant6 != null && node.Octant6.BoundingBox.ContainsOrIntersectsBoundingSphere(boundingSphere))
                    {
                        _nodeStack.Push(node.Octant6);
                    }
                    if (node.Octant7 != null && node.Octant7.BoundingBox.ContainsOrIntersectsBoundingSphere(boundingSphere))
                    {
                        _nodeStack.Push(node.Octant7);
                    }
                    if (node.Octant8 != null && node.Octant8.BoundingBox.ContainsOrIntersectsBoundingSphere(boundingSphere))
                    {
                        _nodeStack.Push(node.Octant8);
                    }
                }
            }

            return intersectingLeaf;
        }

        public OcTreeNode FindCurrentCameraLeafNode(ICamera camera)
        {
            _nodeStack.Clear();
            _nodeStack.Push(_rootNode);
            OcTreeNode intersectingLeaf = null;

            while (_nodeStack.Count > 0)
            {
                var node = _nodeStack.Pop();

                if (node.IsLeaf)
                {
                    if (node.BoundingBox.BoundingBox.Contains(camera.EyeAt) == ContainmentType.Contains)
                    {
                        return node;
                    }

                    intersectingLeaf = intersectingLeaf ?? node;
                }
                else
                {
                    if (node.Octant1 != null && node.Octant1.BoundingBox.ContainsOrIntersectsCamera(camera))
                    {
                        _nodeStack.Push(node.Octant1);
                    }
                    if (node.Octant2 != null && node.Octant2.BoundingBox.ContainsOrIntersectsCamera(camera))
                    {
                        _nodeStack.Push(node.Octant2);
                    }
                    if (node.Octant3 != null && node.Octant3.BoundingBox.ContainsOrIntersectsCamera(camera))
                    {
                        _nodeStack.Push(node.Octant3);
                    }
                    if (node.Octant4 != null && node.Octant4.BoundingBox.ContainsOrIntersectsCamera(camera))
                    {
                        _nodeStack.Push(node.Octant4);
                    }
                    if (node.Octant5 != null && node.Octant5.BoundingBox.ContainsOrIntersectsCamera(camera))
                    {
                        _nodeStack.Push(node.Octant5);
                    }
                    if (node.Octant6 != null && node.Octant6.BoundingBox.ContainsOrIntersectsCamera(camera))
                    {
                        _nodeStack.Push(node.Octant6);
                    }
                    if (node.Octant7 != null && node.Octant7.BoundingBox.ContainsOrIntersectsCamera(camera))
                    {
                        _nodeStack.Push(node.Octant7);
                    }
                    if (node.Octant8 != null && node.Octant8.BoundingBox.ContainsOrIntersectsCamera(camera))
                    {
                        _nodeStack.Push(node.Octant8);
                    }
                }
            }

            return intersectingLeaf;
        }
    }
}
