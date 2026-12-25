using DungeonHack.DirectX;

namespace Caster.Entities
{
    public class DogFood : StaticEntity
    {
        public DogFood(float x, float y) : base(x, y, 0, 16, 64)
        {
            MapId = (int)Item_Type.Dog_food;
            SpriteId = new int[1, 1] { { SpriteIndex.DOG_FOOD } };
        }

        public DogFood(float x, float y, BufferFactory bufferFactory) : base(x, y, 0, bufferFactory, 16, 64)
        {
            MapId = (int)Item_Type.Dog_food;
            SpriteId = new int[1, 1] { { SpriteIndex.DOG_FOOD } };
        }
    }
}
