using DungeonHack.DirectX;

namespace Caster.Entities
{
    public class Jewels : StaticEntity
    {
        public Jewels(float x, float y) : base(x, y, 0, 29, 64)
        {
            MapId = (int)Item_Type.Jewels;
            SpriteId = new int[1, 1] { { SpriteIndex.TREASURE } };
        }

        public Jewels(float x, float y, BufferFactory bufferFactory) : base(x, y, 0, bufferFactory, 29, 64)
        {
            MapId = (int)Item_Type.Jewels;
            SpriteId = new int[1, 1] { { SpriteIndex.TREASURE } };
        }
    }
}
