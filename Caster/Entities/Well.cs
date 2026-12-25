using DungeonHack.DirectX;

namespace Caster.Entities
{
    public class Well : StaticEntity
    {
        public Well(float x, float y) : base(x, y, 0, 54, 64)
        {
            MapId = (int)Item_Type.Well;
            SpriteId = new int[1, 1] { { SpriteIndex.WELL_WITHOUT_WATER } };
        }

        public Well(float x, float y, BufferFactory bufferFactory) : base(x, y, 0, bufferFactory, 54, 64)
        {
            MapId = (int)Item_Type.Well;
            SpriteId = new int[1, 1] { { SpriteIndex.WELL_WITHOUT_WATER } };
        }
    }
}
