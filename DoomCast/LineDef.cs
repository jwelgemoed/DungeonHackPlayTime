namespace DoomCast
{
    public class LineDef
    {
        public short StartVertex { get; set; }
        public short EndVertex { get; set; }
        public short Flags { get; set; }
        public byte SpecialType { get; set; }   
        public byte Argument1 { get; set; }
        public byte Argument2 { get; set; }
        public byte Argument3 { get; set; }
        public byte Argument4 { get; set; }
        public byte Argument5 { get; set; }
        public short RightSideDef { get; set; }
        public short LeftSideDef { get; set; }
    }

    public enum LineDefFlags
    {
        BlocksPlayersAndMonsters = 1,
        BlocksMonsters = 2,
        TwoSided = 4,
        UnpeggedUpperTexture = 8,
        UnpeggedLowerTexture = 16,
        Secret = 32,
        BlocksSounds = 64,
        NeverShowOnAutomap = 128,
        AlwaysShowOnAutomap = 256,
        CanBeActivedMoreThanOnce = 512,
        ActivatedByPlayer = 1024,
        ActivatedByMonster = 2048,
        ActivatedByProjectile = 3072,
        ActivatedWhenBumpedByPlayer = 4096,
        ActivatedWhenCrossedByProjectile = 5120,
        ActivatedWhenUsedByPlayer = 6144,
        ActivatedByPlayersAndMonsters = 8192,
        BlocksEverything = 32768
    }
}
