using DungeonHack.Entities;
using DungeonHack.OcTree;
using FunAndGamesWithSharpDX.Engine;
using SharpDX;
using System.Collections.Generic;
using System.Linq;

namespace DungeonHack.CollisionDetection
{
    public class OcTreeCollisionDetector : ICollisionDetector
    {
        public ICamera Camera { get; set; }
        public OcTreeNode CurrentNode { get; set; }
        public OcTreeNode RootNode { get; set; }
        
        public Vector3[] HasCollided()
        {
            if (CurrentNode == null)
                return new Vector3[0];

            var collisionNormals = new List<Vector3>();
            var node = FindCurrentCameraNode() ?? CurrentNode;

            while (node != null)
            {
                collisionNormals.AddRange(node.Polygons
                    .Where(x => (x.PolygonType == PolygonType.Wall) && x.BoundingBox.CollidesWithCamera(Camera))
                    .Select(x => x.Normal));

                node = node.Parent;
            }

            return collisionNormals.ToArray();
        }

        private OcTreeNode FindCurrentCameraNode()
        {
            if (RootNode == null || Camera == null)
                return null;

            var node = RootNode;

            while (node != null && !node.IsLeaf)
            {
                var next = GetContainingChild(node);
                if (next == null)
                    return node;

                node = next;
            }

            return node;
        }

        private OcTreeNode GetContainingChild(OcTreeNode node)
        {
            if (node.Octant1 != null && node.Octant1.BoundingBox.ContainsOrIntersectsCamera(Camera)) return node.Octant1;
            if (node.Octant2 != null && node.Octant2.BoundingBox.ContainsOrIntersectsCamera(Camera)) return node.Octant2;
            if (node.Octant3 != null && node.Octant3.BoundingBox.ContainsOrIntersectsCamera(Camera)) return node.Octant3;
            if (node.Octant4 != null && node.Octant4.BoundingBox.ContainsOrIntersectsCamera(Camera)) return node.Octant4;
            if (node.Octant5 != null && node.Octant5.BoundingBox.ContainsOrIntersectsCamera(Camera)) return node.Octant5;
            if (node.Octant6 != null && node.Octant6.BoundingBox.ContainsOrIntersectsCamera(Camera)) return node.Octant6;
            if (node.Octant7 != null && node.Octant7.BoundingBox.ContainsOrIntersectsCamera(Camera)) return node.Octant7;
            if (node.Octant8 != null && node.Octant8.BoundingBox.ContainsOrIntersectsCamera(Camera)) return node.Octant8;

            return null;
        }
    }
}
