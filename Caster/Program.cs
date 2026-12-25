using Caster.Entities;
using DungeonHack;
using DungeonHack.DirectX;
using DungeonHack.OcTree;
using DungeonHack.QuadTree;
using DungeonHack.Sprites;
using FunAndGamesWithSharpDX.Engine;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Caster
{
    class Program
    {
        static void Main(string[] args)
        {
            var casterEngine = new CasterEngine();

            var mapLoader = new MapLoader();

            //ExtractAllSprites();
            // ExtractAllPictures();
            // ExtractAllTextures();

            //mapLoader.PrintMapToFile();

            int level = 1;

            //mapLoader.PrintMapNames2(level);

            //casterEngine.Initialize(640, 480);
            //casterEngine.Setup(level, 640, 480);
            //casterEngine.Run();
            InitWolfRunner(level);
        }
    
        private static void ExtractAllTextures()
        {
            var spriteLoader = new SpriteLoader();

            var headers = spriteLoader.LoadVSwapHeader(out var spriteStart, out var _);

            int textureCounter = 1;

            for (uint i = 0; i < spriteStart; i++)
            {
                if (i % 2 != 0)
                {
                    continue;
                }

                var texture = spriteLoader.ExtractTexture(i, headers, spriteStart);

                var picture = new Picture()
                {
                    Width = 64,
                    Height = 64,
                    Textels = texture
                };

                VGAToPPM.WritePng(picture, $"c:\\temp\\Wolf3dTextures\\texture-{textureCounter}.png", ComposeType.Transpose);
                textureCounter++;
            }
        }

        private static void ExtractAllSprites()
        {
            var spriteLoader = new SpriteLoader();

            var headers = spriteLoader.LoadVSwapHeader(out var spriteStart, out var soundStart);

            uint spriteCounter = 1;

            var sprite = spriteLoader.ExtractSprite(spriteCounter, headers, spriteStart, soundStart);

            var picture = new Picture()
            {
                Width = 64,
                Height = 64,
                Textels = sprite
            };

            VGAToPPM.WritePng(picture, $"c:\\temp\\Wolf3dSprites\\sprite-{spriteCounter}.png", ComposeType.Flipped);
        }

        private static void ExtractAllPictures()
        {
            var picLoader = new PicLoader();

            picLoader.PrintPicTable();

            for (uint i = 3; i < 134; i++)
            {
                try
                {
                    var picture = picLoader.ExtractPicture(i);

                    VGAToPPM.WritePng(picture, $"c:\\temp\\Wolf3dPics\\picture-{i}.png", ComposeType.Woven);
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }
        }


        private static void InitWolfRunner(int level)
        {
            var _mapLoader = new MapLoader();
            var worldMap = _mapLoader.GetMap(level);

            var mapWidth = worldMap.GetLength(0);
            var mapHeight = worldMap.GetLength(1);

            var startingPosition = new ushort[] { 19, 20, 21, 22 };

            float startPositionX = 0;
            float startPositionY = 0;

            var _items = new List<Item>();

            var wolfRunner = new WolfRunner(new Camera() { Height = 12.0f, RestrictMovementPlaneXZ = true });

            wolfRunner.Initialize();

            BufferFactory bufferFactory = new BufferFactory(wolfRunner.Device);


            for (int i = 0; i < mapWidth; i++)
            {
                for (int j = 0; j < mapHeight; j++)
                {
                    if (startingPosition.Contains(worldMap[i, j].Item))
                    {
                        startPositionX = i + 0.5f;
                        startPositionY = j + 0.5f;
                    }
                }
            }

            var nonBlockingList = new int[] {
                        0x6D,
                        0x6C,
                        0x6F,
                        0x76,
                        0x8B,
                        0x6E,
                        0x6A,
                        0x0A,
                        0x8F,
                        0x8E,
                        0x71,
                        0x8D,
                        0x00,
                        0x72,
                        0x75,
                        0x64 };


            //translate worldmap to available textures
            for (var x = 0; x < mapWidth; x++)
            {
                for (var y = 0; y < mapHeight; y++)
                {
                    if (nonBlockingList.Contains(worldMap[x, y].Texture))
                    {
                        worldMap[x, y].IsBlocking = false;
                        worldMap[x, y].Texture = 0;
                    }
                    //Doors
                    else if (worldMap[x, y].Texture >= 90 && worldMap[x, y].Texture <= 95)
                    {
                        worldMap[x, y].IsBlocking = false;
                        worldMap[x, y].Texture = 50;
                        worldMap[x, y].IsDoor = true;
                        //_items.Add(new Door(x + 0.5f, y + 0.5f));
                    }
                    else
                    {
                        worldMap[x, y].IsBlocking = true;
                        worldMap[x, y].Texture = worldMap[x, y].Texture % 54;
                    }
                }
            }

            GlobalVertexList globalVertexList = new GlobalVertexList();
            MapPolygonBuilder builder = new MapPolygonBuilder(worldMap, mapWidth, mapHeight,
                wolfRunner.Device, wolfRunner.Shader, bufferFactory, globalVertexList);
            var meshList = builder.GeneratePolygons();

            _items = builder.GenerateItems(bufferFactory).ToList();

            wolfRunner.Meshes = meshList.ToList();
            wolfRunner._items = _items;

            var quadTreeBuilder = new QuadTreeBuilder(wolfRunner.Device);
            var quadtreeNode = quadTreeBuilder.BuildTree(wolfRunner.Meshes);
            wolfRunner.QuadTreeNode = quadtreeNode;
            wolfRunner.QuadTreeLeafNodes = quadTreeBuilder.LeafNodeList;

            var ocTreeBuilder = new OcTreeBuilder(wolfRunner.Device);
            var ocTreeNode = ocTreeBuilder.BuildTree(wolfRunner.Meshes);
            wolfRunner.OcTreeNode = ocTreeNode;
            wolfRunner.OcTreeLeafNodes = ocTreeBuilder.LeafNodeList;

            wolfRunner.StartingPositionX = startPositionX;
            wolfRunner.StartingPositionY = startPositionY;
            wolfRunner.InitializeScene();

            wolfRunner.Start();
            wolfRunner.Run();

        }

    }
}
