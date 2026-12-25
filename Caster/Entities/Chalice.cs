using DungeonHack.DirectX;

namespace Caster.Entities
{
    public class Chalice : StaticEntity
    {
        public Chalice(float x, float y) : base(x, y, 0, 19, 64)
        {
            MapId = (int)Item_Type.Chalace;
            SpriteId = new int[1, 1] { { SpriteIndex.GOLD_CUP } };
        }

        public Chalice(float x, float y, BufferFactory bufferFactory) : base(x, y, 0, bufferFactory, 19, 64)
        {
            MapId = (int)Item_Type.Chalace;
            SpriteId = new int[1, 1] { { SpriteIndex.GOLD_CUP } };
        }
    }
}
