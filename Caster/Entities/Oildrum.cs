using DungeonHack.DirectX;

namespace Caster.Entities
{
    public class Oildrum : StaticEntity
    {
        public Oildrum(float x, float y) : base(x, y, 0, 41, 64)
        {
            MapId = (int)Item_Type.Oil_drum;
            SpriteId = new int[1, 1] { { SpriteIndex.GREEN_BARREL } };
        }

        public Oildrum(float x, float y, BufferFactory bufferFactory) : base(x, y, 0, bufferFactory, 41, 64)
        {
            MapId = (int)Item_Type.Oil_drum;
            SpriteId = new int[1, 1] { { SpriteIndex.GREEN_BARREL } };
        }
    }
}
