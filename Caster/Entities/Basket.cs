using DungeonHack.DirectX;

namespace Caster.Entities
{
    public class Basket : StaticEntity
    {
        public Basket(float x, float y) : base(x, y, 0, 24, 64)
        {
            MapId = (int)Item_Type.Basket;
            SpriteId = new int[1, 1] { { SpriteIndex.BASKET } };
        }

        public Basket(float x, float y, BufferFactory bufferFactory) : base(x, y, 0, bufferFactory, 24, 64)
        {
            MapId = (int)Item_Type.Basket;
            SpriteId = new int[1, 1] { { SpriteIndex.BASKET } };
        }
    }
}
