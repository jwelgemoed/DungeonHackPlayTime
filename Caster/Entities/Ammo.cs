using DungeonHack.DirectX;

namespace Caster.Entities
{
    public class Ammo : StaticEntity
    {
        public Ammo(float x, float y) : base(x, y, 0, 14, 64)
        {
            MapId = (int)Item_Type.Ammo;
            SpriteId = new int[1, 1] { { SpriteIndex.AMMO } };
        }

        public Ammo(float x, float y, BufferFactory bufferFactory) : base(x, y, 0, bufferFactory, 14, 64)
        {
            MapId = (int)Item_Type.Ammo;
            SpriteId = new int[1, 1] { { SpriteIndex.AMMO } };
        }
    }
}
