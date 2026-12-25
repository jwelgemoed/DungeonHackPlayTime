using DungeonHack.DirectX;
using SharpDX;

namespace Caster.Entities
{
    public class Guard : DynamicEntity
    {
        public Guard(float x, float y, int itemState, Vector3 direction) : base(x, y, itemState, direction, 22, 64)
        {
            MapId = 108;

            SpriteId = new int[5, 8] {
              { SpriteIndex.GUARD, SpriteIndex.GUARD + 1, SpriteIndex.GUARD + 2, SpriteIndex.GUARD + 3, SpriteIndex.GUARD + 4, SpriteIndex.GUARD + 5, SpriteIndex.GUARD + 6, SpriteIndex.GUARD + 7 },
              { SpriteIndex.GUARD + 8, SpriteIndex.GUARD + 9, SpriteIndex.GUARD + 10, SpriteIndex.GUARD + 11, SpriteIndex.GUARD + 12, SpriteIndex.GUARD + 13, SpriteIndex.GUARD + 14, SpriteIndex.GUARD + 15 },
              { SpriteIndex.GUARD + 16, SpriteIndex.GUARD + 17, SpriteIndex.GUARD + 18, SpriteIndex.GUARD + 19, SpriteIndex.GUARD + 20, SpriteIndex.GUARD + 21, SpriteIndex.GUARD + 22, SpriteIndex.GUARD + 23 },
              { SpriteIndex.GUARD + 24, SpriteIndex.GUARD + 25, SpriteIndex.GUARD + 26, SpriteIndex.GUARD + 27, SpriteIndex.GUARD + 28, SpriteIndex.GUARD + 29, SpriteIndex.GUARD + 30, SpriteIndex.GUARD + 31 },
              { SpriteIndex.GUARD + 32, SpriteIndex.GUARD + 33, SpriteIndex.GUARD + 34, SpriteIndex.GUARD + 35, SpriteIndex.GUARD + 36, SpriteIndex.GUARD + 37, SpriteIndex.GUARD + 38, SpriteIndex.GUARD + 39 }
            };

        }

        public Guard(float x, float y, int itemState, Vector3 direction, BufferFactory bufferFactory) : base(x, y, itemState, direction, bufferFactory, 22, 64)
        {
            MapId = 108;

            SpriteId = new int[5, 8] {
              { SpriteIndex.GUARD, SpriteIndex.GUARD + 1, SpriteIndex.GUARD + 2, SpriteIndex.GUARD + 3, SpriteIndex.GUARD + 4, SpriteIndex.GUARD + 5, SpriteIndex.GUARD + 6, SpriteIndex.GUARD + 7 },
              { SpriteIndex.GUARD + 8, SpriteIndex.GUARD + 9, SpriteIndex.GUARD + 10, SpriteIndex.GUARD + 11, SpriteIndex.GUARD + 12, SpriteIndex.GUARD + 13, SpriteIndex.GUARD + 14, SpriteIndex.GUARD + 15 },
              { SpriteIndex.GUARD + 16, SpriteIndex.GUARD + 17, SpriteIndex.GUARD + 18, SpriteIndex.GUARD + 19, SpriteIndex.GUARD + 20, SpriteIndex.GUARD + 21, SpriteIndex.GUARD + 22, SpriteIndex.GUARD + 23 },
              { SpriteIndex.GUARD + 24, SpriteIndex.GUARD + 25, SpriteIndex.GUARD + 26, SpriteIndex.GUARD + 27, SpriteIndex.GUARD + 28, SpriteIndex.GUARD + 29, SpriteIndex.GUARD + 30, SpriteIndex.GUARD + 31 },
              { SpriteIndex.GUARD + 32, SpriteIndex.GUARD + 33, SpriteIndex.GUARD + 34, SpriteIndex.GUARD + 35, SpriteIndex.GUARD + 36, SpriteIndex.GUARD + 37, SpriteIndex.GUARD + 38, SpriteIndex.GUARD + 39 }
            };

        }
    }
}
