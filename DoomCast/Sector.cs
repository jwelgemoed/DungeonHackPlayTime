namespace DoomCast
{
    public class Sector
    {
        public short FloorHeight { get; set; }
        public short CeilingHeight { get; set; }    
        public required char[] NameOfFloorTexture { get; set; }
        public required char[] NameOfCeilingTexture { get; set; }
        public short LightLevel { get; set; }
        public short Type { get; set; } 
        public short TagNumber { get; set; }
    }

    public enum SectorType
    {
        RandomLight = 1,
        BlinkHalfSecondLight = 2,
        BlinkOneSecondLight = 3,
        TwentyPercentDamageAndLightBlink = 4,
        TenPercentDamage = 5,
        FivePercentDamage = 7,
        LightOscillates = 8,
        Secret = 9,
        Door30Seconds = 10,
        End = 11,
        BlinkHalfSecondSynchronized = 12,
        BlinkOneSecondSynchronized = 13,
        Door300Seconds = 14,
        TwentyPercentDamage = 15,
        RandomLightFlicker = 16,
    }
}
