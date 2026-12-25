using DungeonHack.DirectX;

namespace Caster.Entities
{
    public class FloorLamp : StaticEntity
    {
        public FloorLamp(float x, float y) : base(x, y, 0, 37, 64)
        {
            MapId = (int)Item_Type.Floor_lamp;
            SpriteId = new int[1, 1] { { SpriteIndex.LAMP } };
        }

        public FloorLamp(float x, float y, BufferFactory bufferFactory) : base(x, y, 0, bufferFactory, 37, 64)
        {
            MapId = (int)Item_Type.Floor_lamp;
            SpriteId = new int[1, 1] { { SpriteIndex.LAMP } };
        }
    }
}
