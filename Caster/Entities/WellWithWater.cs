using DungeonHack.DirectX;

namespace Caster.Entities
{
    public class WellWithWater : StaticEntity
    {
        public WellWithWater(float x, float y) : base(x, y, 0, 54, 64)
        {
            MapId = (int)Item_Type.Well_water;
            SpriteId = new int[1, 1] { { SpriteIndex.WELL_WITH_WATER } };
        }

        public WellWithWater(float x, float y, BufferFactory bufferFactory) : base(x, y, 0, bufferFactory, 54, 64)
        {
            MapId = (int)Item_Type.Well_water;
            SpriteId = new int[1, 1] { { SpriteIndex.WELL_WITH_WATER } };
        }
    }
}
