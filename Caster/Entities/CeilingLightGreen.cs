using DungeonHack.DirectX;

namespace Caster.Entities
{
    public class CeilingLightGreen : StaticEntity
    {
        public CeilingLightGreen(float x, float y) : base(x, y, 0, 62, 64)
        {
            MapId = (int)Item_Type.Ceiling_light_green;
            SpriteId = new int[1, 1] { { SpriteIndex.LAMP_WITH_SHADOW } };
        }

        public CeilingLightGreen(float x, float y, BufferFactory bufferFactory) : base(x, y, 0, bufferFactory, 62, 64)
        {
            MapId = (int)Item_Type.Ceiling_light_green;
            SpriteId = new int[1, 1] { { SpriteIndex.LAMP_WITH_SHADOW } };
        }
    }
}
