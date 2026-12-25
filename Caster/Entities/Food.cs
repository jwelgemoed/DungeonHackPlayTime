using DungeonHack.DirectX;

namespace Caster.Entities
{
    public class Food : StaticEntity
    {
        public Food(float x, float y) : base(x, y, 0, 31, 64)
        {
            MapId = (int)Item_Type.Food;
            SpriteId = new int[1, 1] { { SpriteIndex.CHICKEN_LEG } };
        }

        public Food(float x, float y, BufferFactory bufferFactory) : base(x, y, 0, bufferFactory, 31, 64)
        {
            MapId = (int)Item_Type.Food;
            SpriteId = new int[1, 1] { { SpriteIndex.CHICKEN_LEG } };
        }
    }
}
