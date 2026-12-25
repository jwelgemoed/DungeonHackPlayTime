namespace DoomCast
{
    public class SideDef
    {
        public short XOffset {  get; set; }
        public short YOffset { get; set; }
        public required char[] UpperTextureName { get; set; }
        public required char[] LowerTextureName { get; set; }
        public required char[] MiddleTextureName { get; set; }
        public short SectorNumber { get; set; } 

    }
}
