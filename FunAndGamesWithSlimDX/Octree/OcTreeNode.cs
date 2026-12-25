using DungeonHack.Entities;
using System.Collections.Generic;

namespace DungeonHack.OcTree
{
    public class OcTreeNode
    {
        public int Id { get; set; }

        public AABoundingBox BoundingBox { get; set; }

        public IList<Polygon> Polygons { get; set; }

        public OcTreeNode Parent { get; set; }

        public OcTreeNode Octant1 { get; set; }

        public OcTreeNode Octant2 { get; set; }

        public OcTreeNode Octant3 { get; set; }

        public OcTreeNode Octant4 { get; set; }

        public OcTreeNode Octant5 { get; set; }

        public OcTreeNode Octant6 { get; set; }

        public OcTreeNode Octant7 { get; set; }

        public OcTreeNode Octant8 { get; set; }


        public bool IsLeaf { get; internal set; }
    }
}
