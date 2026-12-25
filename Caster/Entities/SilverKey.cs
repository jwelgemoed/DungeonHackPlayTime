using DungeonHack.DirectX;

namespace Caster.Entities
{
    public class SilverKey : StaticEntity
    {
        public SilverKey(float x, float y) : base(x, y, 0, 25, 64)
        {
            MapId = (int)Item_Type.Silver_key;
            SpriteId = new int[1, 1] { { SpriteIndex.SILVER_KEY } };
        }

        public SilverKey(float x, float y, BufferFactory bufferFactory) : base(x, y, 0, bufferFactory, 25, 64)
        {
            MapId = (int)Item_Type.Silver_key;
            SpriteId = new int[1, 1] { { SpriteIndex.SILVER_KEY } };
        }
    }
}
