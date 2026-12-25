using DungeonHack.DirectX;

namespace Caster.Entities
{
    public class Medkit : StaticEntity
    {
        public Medkit(float x, float y) : base(x, y, 0, 35, 64)
        {
            MapId = (int)Item_Type.First_aid_kit;
            SpriteId = new int[1, 1] { { SpriteIndex.MEDI_KIT } };
        }

        public Medkit(float x, float y, BufferFactory bufferFactory) : base(x, y, 0, bufferFactory, 35, 64)
        {
            MapId = (int)Item_Type.First_aid_kit;
            SpriteId = new int[1, 1] { { SpriteIndex.MEDI_KIT } };
        }
    }
}
