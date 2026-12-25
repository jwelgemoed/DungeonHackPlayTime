using DungeonHack.DirectX;

namespace Caster.Entities
{
    public class Crown : StaticEntity
    {
        public Crown(float x, float y) : base(x, y, 0, 22, 64)
        {
            MapId = (int)Item_Type.Crown;
            SpriteId = new int[1, 1] { { SpriteIndex.GOLD_CROWN } };
        }

        public Crown(float x, float y, BufferFactory bufferFactory) : base(x, y, 0, bufferFactory, 22, 64)
        {
            MapId = (int)Item_Type.Crown;
            SpriteId = new int[1, 1] { { SpriteIndex.GOLD_CROWN } };
        }
    }
}
