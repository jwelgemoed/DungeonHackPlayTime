using DungeonHack.DirectX;

namespace Caster.Entities
{
    public class SecretDoor : StaticEntity
    {
        public SecretDoor(float x, float y) : base(x, y, 0, 64, 64)
        {
            MapId = (int)Item_Type.Secret_door;
            SpriteId = new int[1, 1] { { SpriteIndex.DOG_FOOD } };
        }

        public SecretDoor(float x, float y, BufferFactory bufferFactory) : base(x, y, 0, bufferFactory, 64, 64)
        {
            MapId = (int)Item_Type.Secret_door;
            SpriteId = new int[1, 1] { { SpriteIndex.DOG_FOOD } };
        }
    }
}