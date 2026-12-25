using DungeonHack.DirectX;
using DungeonHack.Sprites;

namespace Caster.Entities
{
    public class StaticEntity : Item
    {
        public StaticEntity(float x, float y, int itemState, int width, int height) : base(x, y, itemState, width, height)
        { }

        public StaticEntity(float x, float y, int itemState, BufferFactory bufferFactory, int width, int height) 
            : base(x, y, itemState, bufferFactory, width, height)
        { }

        public override int GetSpriteId(float playerx, float playery)
        {
            return SpriteId[ItemState, 0];
        }

        public override int GetSpriteId(int angle)
        {
            return SpriteId[ItemState, 0];
        }

    }
}
