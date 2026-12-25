using DungeonHack.DirectX;

namespace Caster.Entities
{
    public class SmallGun : StaticEntity
    {
        public SmallGun(float x, float y) : base(x, y, 0, 45, 64)
        {
            MapId = (int)Item_Type.Small_gun;
            SpriteId = new int[1, 1] { { SpriteIndex.MACHINE_GUN } };
        }

        public SmallGun(float x, float y, BufferFactory bufferFactory) : base(x, y, 0, bufferFactory, 45, 64)
        {
            MapId = (int)Item_Type.Small_gun;
            SpriteId = new int[1, 1] { { SpriteIndex.MACHINE_GUN } };
        }
    }
}
