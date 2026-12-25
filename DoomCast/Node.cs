namespace DoomCast
{
    public class Node
    {
        public short PartitionLineX { get; set; }
        public short PartitionLineY { get; set; }
        public short ChangeInX { get; set; }    
        public short ChangeInY { get; set; }
        public required short[] RightBoundingBox { get; set; }
        public required short[] LeftBoundingBox { get; set; }
        public short RightChild { get; set; }
        public short LeftChild { get; set; }
    }
}
