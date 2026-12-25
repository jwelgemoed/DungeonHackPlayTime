namespace DoomCast
{
    public class Thing
    {
        public short X { get; set; }
        public short Y { get; set; }
        public short Angle { get; set; }
        public short DoomEdThingType { get; set; }    
        public short Flags { get; set; }
    }

    public enum ThingFlags
    {
        SkillLevel1And2 = 1,
        SkillLevel3 = 2,
        SkillLevel4And5 = 4,
        ThingIsDeaf = 8,
        ThingNotInSinglePlayer = 16,
    }
}
