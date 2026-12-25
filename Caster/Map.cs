namespace Caster
{
    public struct Map
    {
        public int CeilingTexture { get; set; }
        public int FloorTexture { get; set; }
        public int Texture { get; set; }
        public ushort Item { get; set; }
        public bool IsBlocking { get; set; }

        public bool IsDoor { get; set; }
    }
}
