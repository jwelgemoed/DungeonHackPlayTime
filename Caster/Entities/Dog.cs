using DungeonHack.DirectX;
using SharpDX;

namespace Caster.Entities
{
    public class Dog : DynamicEntity
    {
        public Dog(float x, float y, int itemState, Vector3 direction) : base(x, y, itemState, direction, 30, 64)
        {
            MapId = (int)Item_Type.Dog_1_Moving1;

            SpriteId = new int[5, 8] {
              { SpriteIndex.DOG, SpriteIndex.DOG + 1, SpriteIndex.DOG + 2, SpriteIndex.DOG + 3, SpriteIndex.DOG + 4, SpriteIndex.DOG + 5, SpriteIndex.DOG + 6, SpriteIndex.DOG + 7 },
              { SpriteIndex.DOG + 8, SpriteIndex.DOG + 9, SpriteIndex.DOG + 10, SpriteIndex.DOG + 11, SpriteIndex.DOG + 12, SpriteIndex.DOG + 13, SpriteIndex.DOG + 14, SpriteIndex.DOG + 15 },
              { SpriteIndex.DOG + 16, SpriteIndex.DOG + 17, SpriteIndex.DOG + 18, SpriteIndex.DOG + 19, SpriteIndex.DOG + 20, SpriteIndex.DOG + 21, SpriteIndex.DOG + 22, SpriteIndex.DOG + 23 },
              { SpriteIndex.DOG + 24, SpriteIndex.DOG + 25, SpriteIndex.DOG + 26, SpriteIndex.DOG + 27, SpriteIndex.DOG + 28, SpriteIndex.DOG + 29, SpriteIndex.DOG + 30, SpriteIndex.DOG + 31 },
              { SpriteIndex.DOG + 32, SpriteIndex.DOG + 33, SpriteIndex.DOG + 34, SpriteIndex.DOG + 35, SpriteIndex.DOG + 36, SpriteIndex.DOG + 37, SpriteIndex.DOG + 38, SpriteIndex.DOG + 39 }
            };
        }

        public Dog(float x, float y, int itemState, Vector3 direction, BufferFactory bufferFactory) : base(x, y, itemState, direction, bufferFactory, 30, 64)
        {
            MapId = (int)Item_Type.Dog_1_Moving1;

            SpriteId = new int[5, 8] {
              { SpriteIndex.DOG, SpriteIndex.DOG + 1, SpriteIndex.DOG + 2, SpriteIndex.DOG + 3, SpriteIndex.DOG + 4, SpriteIndex.DOG + 5, SpriteIndex.DOG + 6, SpriteIndex.DOG + 7 },
              { SpriteIndex.DOG + 8, SpriteIndex.DOG + 9, SpriteIndex.DOG + 10, SpriteIndex.DOG + 11, SpriteIndex.DOG + 12, SpriteIndex.DOG + 13, SpriteIndex.DOG + 14, SpriteIndex.DOG + 15 },
              { SpriteIndex.DOG + 16, SpriteIndex.DOG + 17, SpriteIndex.DOG + 18, SpriteIndex.DOG + 19, SpriteIndex.DOG + 20, SpriteIndex.DOG + 21, SpriteIndex.DOG + 22, SpriteIndex.DOG + 23 },
              { SpriteIndex.DOG + 24, SpriteIndex.DOG + 25, SpriteIndex.DOG + 26, SpriteIndex.DOG + 27, SpriteIndex.DOG + 28, SpriteIndex.DOG + 29, SpriteIndex.DOG + 30, SpriteIndex.DOG + 31 },
              { SpriteIndex.DOG + 32, SpriteIndex.DOG + 33, SpriteIndex.DOG + 34, SpriteIndex.DOG + 35, SpriteIndex.DOG + 36, SpriteIndex.DOG + 37, SpriteIndex.DOG + 38, SpriteIndex.DOG + 39 }
            };

        }
    }
}
