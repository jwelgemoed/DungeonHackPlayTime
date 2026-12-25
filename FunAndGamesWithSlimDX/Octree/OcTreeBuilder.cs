using DungeonHack.DirectX;
using DungeonHack.Entities;
using SharpDX;
using SharpDX.Direct3D11;
using System.Collections.Generic;
using System.Linq;

namespace DungeonHack.OcTree
{
    public class OcTreeBuilder
    {
        private const int DefaultMaxDepth = 2;
        private const int DefaultMaxPolygonsPerLeaf = 64;

        public int TreeDepth { get; private set; }

        public int NumberOfNodes { get; private set; }

        public IList<OcTreeNode> LeafNodeList { get; private set; }

        public int MaxDepth { get; }

        public int MaxPolygonsPerLeaf { get; }

        private readonly Device _device;
        private readonly BufferFactory _bufferFactory;

        public OcTreeBuilder(Device device) : this(device, DefaultMaxDepth, DefaultMaxPolygonsPerLeaf)
        {
        }

        public OcTreeBuilder(Device device, int maxDepth, int maxPolygonsPerLeaf)
        {
            _device = device;
            _bufferFactory = new BufferFactory(_device);
            MaxDepth = maxDepth;
            MaxPolygonsPerLeaf = maxPolygonsPerLeaf;
        }
        
        public OcTreeNode BuildTree(List<Polygon> polygons)
        {
            NumberOfNodes = 1;

            LeafNodeList = new List<OcTreeNode>();
           
            var minimumVector = new Vector3();
            var maximumVector = new Vector3();

            foreach (var polygon in polygons)
            {
                var minBox = polygon.BoundingBox.BoundingBox.Minimum;
                var maxBox = polygon.BoundingBox.BoundingBox.Maximum;

                if (minBox.X < minimumVector.X)
                {
                    minimumVector.X = minBox.X;
                }

                if (minBox.Z < minimumVector.Z)
                {
                    minimumVector.Z = minBox.Z;
                }

                if (minBox.Y < minimumVector.Y)
                {
                    minimumVector.Y = minBox.Y;
                }

                if (maxBox.X > maximumVector.X)
                {
                    maximumVector.X = maxBox.X;
                }

                if (maxBox.Z > maximumVector.Z)
                {
                    maximumVector.Z = maxBox.Z;
                }

                if (maxBox.Y > maximumVector.Y)
                {
                    maximumVector.Y = maxBox.Y;
                }
            }

            var rootNode = new OcTreeNode()
            {
                Id = NumberOfNodes,
                Polygons = polygons,
                BoundingBox = new AABoundingBox(new BoundingBox()
                {
                    Minimum = minimumVector,
                    Maximum = maximumVector
                }, _bufferFactory)
            };

            BuildOcTree(rootNode, polygons, 0);

            MarkLeaves(rootNode);

            return rootNode;
        }

        private void MarkLeaves(OcTreeNode node)
        {
            while (true)
            {
                if (node.Octant1 == null && node.Octant2 == null && node.Octant3 == null && node.Octant4 == null
                    && node.Octant5 == null && node.Octant6 == null && node.Octant7 == null && node.Octant8 == null)
                {
                    node.IsLeaf = true;

                    LeafNodeList.Add(node);
                    return;
                }

                if (node.Octant1 != null) MarkLeaves(node.Octant1);

                if (node.Octant2 != null) MarkLeaves(node.Octant2);

                if (node.Octant3 != null) MarkLeaves(node.Octant3);

                if (node.Octant4 != null) MarkLeaves(node.Octant4);

                if (node.Octant5 != null) MarkLeaves(node.Octant5);

                if (node.Octant6 != null) MarkLeaves(node.Octant6);

                if (node.Octant7 != null) MarkLeaves(node.Octant7);

                if (node.Octant8 != null)
                {
                    node = node.Octant8;
                    continue;
                }

                break;
            }
        }


        private void BuildOcTree(OcTreeNode node, IList<Polygon> polygons, int treeDepth)
        {
            TreeDepth = treeDepth;

            if (polygons.Count <= MaxPolygonsPerLeaf || treeDepth >= MaxDepth)
            {
                node.Polygons = polygons;
                return;
            }

            var min = node.BoundingBox.BoundingBox.Minimum ;
            var max = node.BoundingBox.BoundingBox.Maximum ;
            var halfMax = (node.BoundingBox.BoundingBox.Maximum - node.BoundingBox.BoundingBox.Minimum) / 2;

            var octantBounds = new[]
            {
                new BoundingBox(min, new Vector3(min.X + halfMax.X, min.Y + halfMax.Y, min.Z + halfMax.Z)),
                new BoundingBox(new Vector3(min.X + halfMax.X, min.Y, min.Z), new Vector3(max.X, min.Y + halfMax.Y, min.Z + halfMax.Z)),
                new BoundingBox(new Vector3(min.X + halfMax.X, min.Y, min.Z + halfMax.Z), new Vector3(max.X, min.Y + halfMax.Y, max.Z)),
                new BoundingBox(new Vector3(min.X, min.Y, min.Z + halfMax.Z), new Vector3(min.X + halfMax.X, min.Y + halfMax.Y, max.Z)),
                new BoundingBox(new Vector3(min.X, min.Y + halfMax.Y, min.Z), new Vector3(min.X + halfMax.X, max.Y, min.Z + halfMax.Z)),
                new BoundingBox(new Vector3(min.X + halfMax.X, min.Y + halfMax.Y, min.Z), new Vector3(max.X, max.Y, min.Z + halfMax.Z)),
                new BoundingBox(new Vector3(min.X + halfMax.X, min.Y + halfMax.Y, min.Z + halfMax.Z), new Vector3(max.X, max.Y, max.Z)),
                new BoundingBox(new Vector3(min.X, min.Y + halfMax.Y, min.Z + halfMax.Z), new Vector3(min.X + halfMax.X, max.Y, max.Z))
            };

            var octantPolygons = new List<Polygon>[8];
            var retainedPolygons = new List<Polygon>();

            for (var i = 0; i < octantPolygons.Length; i++)
            {
                octantPolygons[i] = new List<Polygon>();
            }

            foreach (var polygon in polygons)
            {
                var childIndex = GetContainingOctant(octantBounds, polygon);

                if (childIndex == -1)
                {
                    retainedPolygons.Add(polygon);
                }
                else
                {
                    octantPolygons[childIndex].Add(polygon);
                }
            }

            node.Polygons = retainedPolygons;

            //octant1
            node.Octant1 = CreateOCTreeNode(min, 
                                           new Vector3(min.X + halfMax.X, min.Y + halfMax.Y, min.Z + halfMax.Z), 
                                           node, octantPolygons[0], treeDepth);

            //octant2
            node.Octant2 = CreateOCTreeNode(new Vector3(min.X + halfMax.X, min.Y, min.Z),
                                           new Vector3(max.X, min.Y + halfMax.Y, min.Z + halfMax.Z), 
                                           node, octantPolygons[1], treeDepth);

            //octant3
            node.Octant3 = CreateOCTreeNode(new Vector3(min.X + halfMax.X, min.Y, min.Z + halfMax.Z),
                                           new Vector3(max.X, min.Y + halfMax.Y, max.Z),
                                           node, octantPolygons[2], treeDepth);

            //octant4
            node.Octant4 = CreateOCTreeNode(new Vector3(min.X, min.Y, min.Z + halfMax.Z),
                                           new Vector3(min.X + halfMax.X, min.Y + halfMax.Y, max.Z),
                                           node, octantPolygons[3], treeDepth);

            //octant5
            node.Octant5 = CreateOCTreeNode(new Vector3(min.X, min.Y + halfMax.Y, min.Z),
                                           new Vector3(min.X + halfMax.X, max.Y, min.Z + halfMax.Z),
                                           node, octantPolygons[4], treeDepth);

            //octant6
            node.Octant6 = CreateOCTreeNode(new Vector3(min.X + halfMax.X, min.Y + halfMax.Y, min.Z),
                                           new Vector3(max.X, max.Y, min.Z + halfMax.Z),
                                           node, octantPolygons[5], treeDepth);

            //octant7
            node.Octant7 = CreateOCTreeNode(new Vector3(min.X + halfMax.X, min.Y + halfMax.Y, min.Z + halfMax.Z),
                                           new Vector3(max.X, max.Y, max.Z),
                                           node, octantPolygons[6], treeDepth);

            //octant8
            node.Octant8 = CreateOCTreeNode(new Vector3(min.X, min.Y + halfMax.Y, min.Z + halfMax.Z),
                                           new Vector3(min.X + halfMax.X, max.Y, max.Z),
                                           node, octantPolygons[7], treeDepth);
        }

        private int GetContainingOctant(BoundingBox[] octantBounds, Polygon polygon)
        {
            for (var i = 0; i < octantBounds.Length; i++)
            {
                if (octantBounds[i].Contains(polygon.BoundingBox.BoundingBox) == ContainmentType.Contains)
                {
                    return i;
                }
            }

            return -1;
        }

        public OcTreeNode CreateOCTreeNode(Vector3 minimum, Vector3 maximum, OcTreeNode parent, IList<Polygon> polygons, int treeDepth)
        {
            if (!polygons.Any())
                return null;

            NumberOfNodes++;

            var node = new OcTreeNode
            {
                Id = NumberOfNodes,
                Parent = parent,
                BoundingBox = new AABoundingBox(new BoundingBox(minimum, maximum), new BufferFactory(_device))
            };

            BuildOcTree(node, polygons, treeDepth + 1);

            return node;
        }
    }
}
