namespace Conway
{
    public class Cell
    {
        public int X;
        public int Y;
        public int NeighbourCount;

        public int Alive;

        public bool Check;

        public long GenerationsAlive;

        public void UpdateNeighbourCount(Cell[,] cellMap, int Width, int Height)
        {
            int leftPos = (X - 1 < 0 ? X + Width - 1 : X - 1) % Width;
            int rightPos = (X + 1) % Width;
            int topPos = (Y - 1 < 0 ? Y + Height - 1 : Y - 1) % Height;
            int bottomPos = (Y + 1) % Height;

            NeighbourCount = cellMap[leftPos, topPos].Alive + cellMap[X, topPos].Alive + cellMap[rightPos, topPos].Alive +
                                     cellMap[leftPos, Y].Alive + cellMap[rightPos, Y].Alive +
                                     cellMap[leftPos, bottomPos].Alive + cellMap[X, bottomPos].Alive + cellMap[rightPos, bottomPos].Alive;
        }
    }
}
