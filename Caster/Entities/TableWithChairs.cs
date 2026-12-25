using DungeonHack.DirectX;

namespace Caster.Entities
{
    public class TableWithChairs : StaticEntity
    {
        public TableWithChairs(float x, float y) : base(x, y, 0, 55, 64)
        {
            MapId = (int)Item_Type.Table_with_chairs;
            SpriteId = new int[1, 1] { { SpriteIndex.TABLEANDCHAIRS } };
        }

        public TableWithChairs(float x, float y, BufferFactory bufferFactory) : base(x, y, 0, bufferFactory, 55, 64)
        {
            MapId = (int)Item_Type.Table_with_chairs;
            SpriteId = new int[1, 1] { { SpriteIndex.TABLEANDCHAIRS } };
        }
    }
}
