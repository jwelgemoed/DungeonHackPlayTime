using DungeonHack.DirectX;

namespace Caster.Entities
{
    public class GoldKey : StaticEntity
    {
        public GoldKey(float x, float y) : base(x, y, 0, 27, 64)
        {
            MapId = (int)Item_Type.Gold_key;
            SpriteId = new int[1, 1] { { SpriteIndex.GOLD_KEY } };
        }

        public GoldKey(float x, float y, BufferFactory bufferFactory) : base(x, y, 0, bufferFactory, 27, 64)
        {
            MapId = (int)Item_Type.Gold_key;
            SpriteId = new int[1, 1] { { SpriteIndex.GOLD_KEY } };
        }
    }
}
