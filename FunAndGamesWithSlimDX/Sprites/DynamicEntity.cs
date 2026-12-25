using DungeonHack.DirectX;
using DungeonHack.Sprites;
using SharpDX;
using System;

namespace Caster.Entities
{
    public abstract class DynamicEntity : Item
    { 
        public Vector3 Direction { get; set; }
        public float Speed { get; set; }
        
        public DynamicEntity(float x, float y, int itemState, Vector3 direction, int width, int height) : base(x, y, itemState, width, height)
        {
            Direction = direction;
        }

        public DynamicEntity(float x, float y, int itemState, Vector3 direction, BufferFactory bufferFactory, int width, int height) 
            : base(x, y, itemState, bufferFactory, width, height)
        {
            Direction = direction;
        }

        public override int GetSpriteId(float playerx, float playery)
        {
            float dx = playerx - X;
            float dy = playery - Y;
            //Possible range -180 to 180 degrees
            int angle = (int)(Math.Round(Math.Atan2(dy, dx) * 180 / Math.PI) + 180) / 45; //convert to degrees

            if (angle < 0)
            {
                angle = 0;
            }

            if (angle > 7)
            {
                angle = 7;
            }

            return SpriteId[ItemState, angle];
        }

        public override int GetSpriteId(int angle)
        {
            if (angle < 0)
            {
                angle = 0;
            }

            if (angle > 7)
            {
                angle = 7;
            }

            return SpriteId[ItemState, angle];
        }

    }
}
