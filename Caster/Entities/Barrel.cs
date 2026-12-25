using DungeonHack.DirectX;

namespace Caster.Entities
{
    public class Barrel : StaticEntity
    {
        public Barrel(float x, float y) : base(x, y, 0, 46, 64)
        {
            MapId = (int)Item_Type.Barrel;
            SpriteId = new int[1, 1] { { SpriteIndex.WOODEN_BARREL } };
        }

        public Barrel(float x, float y, BufferFactory bufferFactory) : base(x, y, 0, bufferFactory, 46, 64)
        {
            MapId = (int)Item_Type.Barrel;
            SpriteId = new int[1, 1] { { SpriteIndex.WOODEN_BARREL } };
        }
    }
}
