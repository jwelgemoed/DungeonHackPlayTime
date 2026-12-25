using DungeonHack.DirectX;

namespace Caster.Entities
{
    public class Table : StaticEntity
    {
        public Table(float x, float y) : base(x, y, 0, 52, 64)
        {
            MapId = (int)Item_Type.Table;
            SpriteId = new int[1, 1] { { SpriteIndex.TABLE } };
        }

        public Table(float x, float y, BufferFactory bufferFactory) : base(x, y, 0, bufferFactory, 52, 64)
        {
            MapId = (int)Item_Type.Table;
            SpriteId = new int[1, 1] { { SpriteIndex.TABLE } };
        }
    }
}
