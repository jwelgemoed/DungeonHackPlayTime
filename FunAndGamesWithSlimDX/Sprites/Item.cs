using DungeonHack.DirectX;
using DungeonHack.Entities;
using System;
using System.Collections.Generic;

namespace DungeonHack.Sprites
{
    public class Item
    {
        public float X { get; set; }
        public float Y { get; set; }
        public int ItemState { get; set; }
        public int Width { get; }
        public int Height { get; }
        public int MapId { get; set; }
        public int[,] SpriteId { get; set; }
        public double DistanceToPlayer { get; set; }

        public AABoundingBox BoundingBox { get; set; }

        public List<Polygon> Polygons { get; set; }

        public Item(float x, float y, int itemState, int width, int height)
        {
            X = x;
            Y = y;
            ItemState = itemState;
            Width = width;
            Height = height;
        }

        public Item(float x, float y, int itemState, BufferFactory bufferFactory, int width, int height)
        {
            X = x;
            Y = y;
            ItemState = itemState;
            BoundingBox = new AABoundingBox(new SharpDX.BoundingBox(
                new SharpDX.Vector3(x - 32, 0, y - 32),
                new SharpDX.Vector3(x + 32, 64, y + 32)
                ), bufferFactory);
            Width = width;
            Height = height;
        }

        public virtual int GetSpriteId(float playerx, float playery)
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

        public virtual int GetSpriteId(int angle)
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
