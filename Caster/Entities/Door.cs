using DungeonHack.DirectX;

namespace Caster.Entities
{
    public class Door : StaticEntity
    {
        public int TextureId { get; set; }

        public Door(float x, float y) : base(x, y, 0, 64, 64)
        {
            MapId = (int)Item_Type.Door;
            TextureId = 49;
            SpriteId = new int[1, 1] { { SpriteIndex.DOG_FOOD } };
        }

        public Door(float x, float y, BufferFactory bufferfactory) : base(x, y, 0, bufferfactory, 64, 64)
        {
            MapId = (int)Item_Type.Door;
            TextureId = 49;
            SpriteId = new int[1, 1] { { SpriteIndex.DOG_FOOD } };
        }
    }
}
