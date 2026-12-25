using DungeonHack.Builders;
using DungeonHack.Entities;
using FunAndGamesWithSharpDX.Entities;
using SharpDX;
using System.Collections.Generic;
using DungeonHack.DirectX;
using DungeonHack;
using DungeonHack.Sprites;
using SharpDX.Direct3D11;
using System;
using Caster;
using Caster.Entities;
using System.Linq;
using Item = DungeonHack.Sprites.Item;

namespace Caster
{
    public class MapPolygonBuilder
    {
        private Map[,] _map;
        private int _baseSize = 64;
        private GlobalVertexList _globalVertexList;
        private Device _device;
        private LightShader _lightShader;
        private BufferFactory _bufferFactory;
        private List<int> _indexUpdateList;
        private int _sizeX;
        private int _sizeY;

        public MapPolygonBuilder(Map[,] map, 
            int sizeX, int sizeY,
            Device device, LightShader shader, BufferFactory bufferFactory, GlobalVertexList globalVertexList)
        {
            _sizeX = sizeX;
            _sizeY = sizeY;
            _map = map;
            _globalVertexList = globalVertexList;
            _device = device;
            _lightShader = shader;
            _bufferFactory = bufferFactory;
            _indexUpdateList = new List<int>();
        }

        public IEnumerable<Item> GenerateItems(BufferFactory bufferFactory)
        {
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

            var items = new List<Item>();

            //translate worldmap to available textures
            for (var x = 0; x < _sizeX; x++)
            {
                for (var y = 0; y < _sizeY; y++)
                {
                    var itemx = (x + 0.5f) * 65;
                    var itemy = (y + 0.5f) * 65;

                    Item item = null;

                    switch (_map[x, y].Item)
                    {
                        case (int)Item_Type.Ammo:
                            item = new Ammo(itemx, itemy, bufferFactory);
                            break;
                        case (int)Item_Type.Barrel:
                            item = new Barrel(itemx, itemy, bufferFactory);
                            break;
                        case (int)Item_Type.Basket:
                            item = new Basket(itemx, itemy, bufferFactory);
                            break;
                        case (int)Item_Type.Ceiling_light_green:
                            item = new CeilingLightGreen(itemx, itemy, bufferFactory);
                            break;
                        case (int)Item_Type.Chalace:
                            item = new Chalice(itemx, itemy, bufferFactory);
                            break;
                        case (int)Item_Type.Cross:
                            item = new Cross(itemx, itemy, bufferFactory);
                            break;
                        case (int)Item_Type.Crown:
                            item = new Crown(itemx, itemy, bufferFactory);
                            break;
                        case (int)Item_Type.Dog_1_Moving1:
                        case (int)Item_Type.Dog_1_Moving2:
                        case (int)Item_Type.Dog_1_Moving3:
                        case (int)Item_Type.Dog_1_Moving4:
                        case (int)Item_Type.Dog_3_Moving1:
                        case (int)Item_Type.Dog_3_Moving2:
                        case (int)Item_Type.Dog_3_Moving3:
                        case (int)Item_Type.Dog_3_Moving4:
                        case (int)Item_Type.Dog_4_Moving1:
                        case (int)Item_Type.Dog_4_Moving2:
                        case (int)Item_Type.Dog_4_Moving3:
                        case (int)Item_Type.Dog_4_Moving4:
                            item = new Dog(itemx, itemy, 0, new Vector3(1, 0, 0), bufferFactory);
                            break;
                        case (int)Item_Type.Dog_food:
                            item = new DogFood(itemx, itemy, bufferFactory);
                            break;
                        case (int)Item_Type.First_aid_kit:
                            item = new Medkit(itemx, itemy, bufferFactory);
                            break;
                        case (int)Item_Type.Floor_lamp:
                            item = new FloorLamp(itemx, itemy, bufferFactory);
                            break;
                        case (int)Item_Type.Food:
                            item = new Food(itemx, itemy, bufferFactory);
                            break;
                        case (int)Item_Type.Gold_key:
                            item = new GoldKey(itemx, itemy, bufferFactory);
                            break;
                        case (int)Item_Type.Jewels:
                            item = new Jewels(itemx, itemy, bufferFactory);
                            break;
                        case (int)Item_Type.Machine_gun:
                            item = new MachineGun(itemx, itemy, bufferFactory);
                            break;
                        case (int)Item_Type.Oil_drum:
                            item = new Oildrum(itemx, itemy, bufferFactory);
                            break;
                        case (int)Item_Type.Silver_key:
                            item = new SilverKey(itemx, itemy, bufferFactory);
                            break;
                        case (int)Item_Type.Small_gun:
                            item = new SmallGun(itemx, itemy, bufferFactory);
                            break;
                        case (int)Item_Type.Table:
                            item = new Table(itemx, itemy, bufferFactory);
                            break;
                        case (int)Item_Type.Table_with_chairs:
                            item = new TableWithChairs(itemx, itemy, bufferFactory);
                            break;
                        case (int)Item_Type.Well:
                            item = new Well(itemx, itemy, bufferFactory);
                            break;
                        case (int)Item_Type.Well_water:
                            item = new WellWithWater(itemx, itemy, bufferFactory);
                            break;
                        case (int)Item_Type.Guard_1_Standing: //-1, 0, 0
                            item = new Guard(itemx, itemy, 0, new Vector3(1, 0, 0), bufferFactory);
                            break;
                        case (int)Item_Type.Guard_1_Standing1: // 1, 0, 0
                            item = new Guard(itemx, itemy, 0, new Vector3(1, 0, 0), bufferFactory);
                            break;
                        case (int)Item_Type.Guard_1_Standing2://0, 0, -1
                            item = new Guard(itemx, itemy, 0, new Vector3(0, 0, -1), bufferFactory);
                            break;
                        case (int)Item_Type.Guard_1_Standing3: //0, 0, 1
                            item = new Guard(itemx, itemy, 0, new Vector3(0, 0, 1), bufferFactory);
                            break;
                        default:
                            break;
                    }

                    if (item == null)
                    {
                        continue;
                    }

                    var polygonBuilders = new List<PolygonBuilder>();

                    int startx = x * _baseSize;
                    int endx = (x + 1) * _baseSize;
                    int starty = y * _baseSize;
                    int endy = (y + 1) * _baseSize;

                    Vector3 direction = new Vector3();
                    if (item is DynamicEntity e)
                    {
                        direction = e.Direction;
                    }

                    polygonBuilders.Add(CreateMeshWithRotate(endx, starty, startx, starty, true, item.GetSpriteId(x, y), direction, item.Width));

                    var polygons = new List<Polygon>();

                    polygonBuilders.ForEach(i => polygons.Add(i.Build(_globalVertexList)));

                    item.Polygons = polygons;
                    items.Add(item);
                }
            }

            return items;
        }

        public IEnumerable<Polygon> GeneratePolygons()
        {
            var polygonBuilders = new List<PolygonBuilder>();

            for (int i=0; i <_sizeX; i++)
            {
                for (int j = 0; j < _sizeY; j++)
                {
                    int startx = i * (_baseSize);
                    int endx = (i + 1) * (_baseSize);
                    int starty = j * _baseSize;
                    int endy = (j + 1) * _baseSize;

                    //if (_map[i, j].Texture == 1)
                    //    continue;

                    var leftX = i == 0 ? 0 : i - 1;
                    var rightX = i == _sizeX - 1 ? _sizeX - 1 : i + 1;
                    var topY = j == 0 ? 0 : j - 1;
                    var bottomY = j == _sizeY - 1 ? _sizeY - 1 : j + 1;

                    if (_map[leftX, topY].Texture == 1 && _map[i, topY].Texture == 1 && _map[rightX, topY].Texture == 1 &&
                        _map[leftX, j].Texture == 1 && _map[rightX, j].Texture == 1 &&
                        _map[leftX, bottomY].Texture == 1 && _map[i, bottomY].Texture == 1 && _map[rightX, bottomY].Texture == 1)
                    {
                        continue;
                    }

                    //if _map[i,j] is not next to at least 1 nonblock map position then skip
                    var positionLeft = i - 1 < 0 ? 0 : i - 1;
                    var positionRight = i + 1 == _sizeX ? _sizeX-1 : i + 1;
                    var positionTop = j - 1 < 0 ? 0 : j - 1;
                    var positionBottom = j + 1 == _sizeY ? _sizeY-1 : j + 1;

                    if (_map[positionLeft, j].IsBlocking && _map[positionRight, j].IsBlocking && _map[i, positionTop].IsBlocking && _map[i, positionBottom].IsBlocking)
                    {
                        continue;
                    }

                    if (_map[i, j].IsBlocking)
                    {
                        var texture = _map[i, j].Texture;
                        if (texture > 0)
                        {
                            texture -= 1;
                        }

                        if (!_map[positionLeft, j].IsBlocking)
                        {
                            polygonBuilders.Add(CreateMesh(startx, starty, startx, endy, true, texture));
                        }

                        if (!_map[positionRight, j].IsBlocking)
                        {
                            polygonBuilders.Add(CreateMesh(endx, endy, endx, starty, true, texture));
                        }

                        if (!_map[i, positionTop].IsBlocking)
                        {
                            polygonBuilders.Add(CreateMesh(endx, starty, startx, starty, true, texture));
                        }

                        if (!_map[i, positionBottom].IsBlocking)
                        {
                            polygonBuilders.Add(CreateMesh(startx, endy, endx, endy, true, texture));
                        }

                        //polygonBuilders.Add(CreateMesh(startx, endy, startx, starty, true, texture));
                        //polygonBuilders.Add(CreateMesh(endx, starty, endx, endy, true, texture));
                        //polygonBuilders.Add(CreateMesh(startx, starty, endx, starty, true, texture));
                        //polygonBuilders.Add(CreateMesh(endx, endy, startx, endy, true, texture));
                    }
                    else
                    {
                        var floorTexture = _map[i, j].FloorTexture;
                        var ceilingTexture = _map[i, j].CeilingTexture;
                        polygonBuilders.Add(CreateFloorMesh(startx, starty, endx, endy, floorTexture == 0 ? floorTexture : floorTexture - 1));
                        polygonBuilders.Add(CreateCeilingMesh(startx, starty, endx, endy, ceilingTexture == 0 ? ceilingTexture : ceilingTexture - 1));
                    }
                }
            }

            var polygons = new List<Polygon>();
            var random = new Random();

            _indexUpdateList.ForEach(x =>
            {
                var vector = _globalVertexList.GetVector(x);
                //vector.Y *= random.NextFloat(0.95f, 1.05f);
                _globalVertexList.ReplaceVectorAtIndex(x, vector);
            });

            polygonBuilders.ForEach(x => polygons.Add(x.Build(_globalVertexList)));

            foreach (var polygon in polygons.Where(x => x.PolygonType == PolygonType.Wall))
            {
                ExpandFlatBoundingBox(polygon);
            }

            return polygons;
        }

        private static void ExpandFlatBoundingBox(Polygon polygon)
        {
            const float padding = 1.0f;
            var minimum = polygon.BoundingBox.BoundingBox.Minimum;
            var maximum = polygon.BoundingBox.BoundingBox.Maximum;

            if (Math.Abs(maximum.X - minimum.X) < padding)
            {
                minimum.X -= padding;
                maximum.X += padding;
            }

            if (Math.Abs(maximum.Z - minimum.Z) < padding)
            {
                minimum.Z -= padding;
                maximum.Z += padding;
            }

            polygon.BoundingBox = new AABoundingBox(new BoundingBox(minimum, maximum), null);
        }

        public PolygonBuilder CreateFloorMesh(int startx, int starty, int endx, int endy, int floorTexture)
        {
            Model[] model = new Model[6];
            Vector3[] vectors = new Vector3[4];

            var sizeX = startx - endx;
            var sizeZ = starty - endy;
            var sizeY = _baseSize;
            var positionX = endx;
            var positionZ = endy;

            vectors[0].X = startx;
            vectors[0].Y = 0.0f;
            vectors[0].Z = starty;

            vectors[1].X = endx;
            vectors[1].Y = 0.0f;
            vectors[1].Z = starty;

            vectors[2].X = endx;
            vectors[2].Y = 0.0f;
            vectors[2].Z = endy;

            vectors[3].X = startx;
            vectors[3].Y = 0.0f;
            vectors[3].Z = endy;

            foreach (var vector in vectors)
            {
                _globalVertexList.AddVectorToList(vector);
            }

            //Indexes for the above square
            short[] faceIndex = new short[6] {
                1, 0, 3, 1, 3, 2
            };

            Vector3 normal = Vector3.Cross(vectors[1] - vectors[0], vectors[2] - vectors[1]);//Vector3.Cross(new Vector3(vectors[0].X, vectors[0].Y, vectors[0].Z)
                //, new Vector3(vectors[1].X, vectors[1].Y, vectors[1].Z));

            normal = Vector3.Normalize(normal);

            model[0].VertexIndex = _globalVertexList.GetIndexOfVector(vectors[faceIndex[0]]);
            model[0].nx = normal.X;
            model[0].ny = normal.Y;
            model[0].nz = normal.Z;
            model[0].tx = 0.0f;
            model[0].ty = 0.0f;

            model[1].VertexIndex = _globalVertexList.GetIndexOfVector(vectors[faceIndex[1]]);
            model[1].nx = normal.X;
            model[1].ny = normal.Y;
            model[1].nz = normal.Z;
            model[1].tx = 1.0f;//4.0f; length divided by texture width
            model[1].ty = 0.0f;

            model[2].VertexIndex = _globalVertexList.GetIndexOfVector(vectors[faceIndex[2]]);
            model[2].nx = normal.X;
            model[2].ny = normal.Y;
            model[2].nz = normal.Z;
            model[2].tx = 1.0f;//4.0f;
            model[2].ty = 1.0f;

            model[3].VertexIndex = _globalVertexList.GetIndexOfVector(vectors[faceIndex[3]]);
            model[3].nx = normal.X;
            model[3].ny = normal.Y;
            model[3].nz = normal.Z;
            model[3].tx = 0.0f;
            model[3].ty = 0.0f;

            model[4].VertexIndex = _globalVertexList.GetIndexOfVector(vectors[faceIndex[4]]);
            model[4].nx = normal.X;
            model[4].ny = normal.Y;
            model[4].nz = normal.Z;
            model[4].tx = 1.0f;//4.0f;
            model[4].ty = 1.0f;

            model[5].VertexIndex = _globalVertexList.GetIndexOfVector(vectors[faceIndex[5]]);
            model[5].nx = normal.X;
            model[5].ny = normal.Y;
            model[5].nz = normal.Z;
            model[5].tx = 0.0f;
            model[5].ty = 1.0f;

            var meshBuilder = new PolygonBuilder(_device, _lightShader, _bufferFactory);
            return meshBuilder
                            .New()
                            .SetModel(model)
                            .SetScaling(1, 1, 1)
                            .WithTransformToWorld()
                            .SetTextureIndex(floorTexture)
                            .SetType(PolygonType.Floor);
                            
        }

        public PolygonBuilder CreateCeilingMesh(int startx, int starty, int endx, int endy, int ceilingTexture)
        {
            Model[] model = new Model[6];
            Vector3[] vectors = new Vector3[4];

            vectors[0].X = startx;
            vectors[0].Y = _baseSize;
            vectors[0].Z = starty;

            vectors[1].X = endx;
            vectors[1].Y = _baseSize;
            vectors[1].Z = starty;

            vectors[2].X = endx;
            vectors[2].Y = _baseSize;
            vectors[2].Z = endy;

            vectors[3].X = startx;
            vectors[3].Y = _baseSize;
            vectors[3].Z = endy;

            foreach (var vector in vectors)
            {
                _indexUpdateList.Add(_globalVertexList.AddVectorToList(vector));
            }

            //Indexes for the above square
            short[] faceIndex = new short[6] {
                0, 1, 2, 0, 2, 3
            };

            Vector3 normal = -Vector3.Cross(vectors[2] - vectors[1], vectors[1] - vectors[0]);//Vector3.Cross(new Vector3(vectors[0].X, vectors[0].Y, vectors[0].Z)
                //, new Vector3(vectors[1].X, vectors[1].Y, vectors[1].Z));

            normal = Vector3.Normalize(normal);

            model[0].VertexIndex = _globalVertexList.GetIndexOfVector(vectors[faceIndex[0]]);
            model[0].nx = normal.X;
            model[0].ny = normal.Y;
            model[0].nz = normal.Z;
            model[0].tx = 0.0f;
            model[0].ty = 0.0f;

            model[1].VertexIndex = _globalVertexList.GetIndexOfVector(vectors[faceIndex[1]]);
            model[1].nx = normal.X;
            model[1].ny = normal.Y;
            model[1].nz = normal.Z;
            model[1].tx = 1.0f;//4.0f; length divided by texture width
            model[1].ty = 0.0f;

            model[2].VertexIndex = _globalVertexList.GetIndexOfVector(vectors[faceIndex[2]]);
            model[2].nx = normal.X;
            model[2].ny = normal.Y;
            model[2].nz = normal.Z;
            model[2].tx = 1.0f;//4.0f;
            model[2].ty = 1.0f;

            model[3].VertexIndex = _globalVertexList.GetIndexOfVector(vectors[faceIndex[3]]);
            model[3].nx = normal.X;
            model[3].ny = normal.Y;
            model[3].nz = normal.Z;
            model[3].tx = 0.0f;
            model[3].ty = 0.0f;

            model[4].VertexIndex = _globalVertexList.GetIndexOfVector(vectors[faceIndex[4]]);
            model[4].nx = normal.X;
            model[4].ny = normal.Y;
            model[4].nz = normal.Z;
            model[4].tx = 1.0f;//4.0f;
            model[4].ty = 1.0f;

            model[5].VertexIndex = _globalVertexList.GetIndexOfVector(vectors[faceIndex[5]]);
            model[5].nx = normal.X;
            model[5].ny = normal.Y;
            model[5].nz = normal.Z;
            model[5].tx = 0.0f;
            model[5].ty = 1.0f;

            var meshBuilder = new PolygonBuilder(_device, _lightShader, _bufferFactory);
            return meshBuilder
                            .New()
                            .SetModel(model)
                            .SetScaling(1, 1, 1)
                            .WithTransformToWorld()
                            .SetTextureIndex(ceilingTexture)
                            .SetType(PolygonType.Ceiling);
        }

        public PolygonBuilder CreateMesh(int startx, int starty, int endx, int endy, bool invertNormals, int textureIndex)
        {
            Model[] model = new Model[6];
            Vector3[] vectors = new Vector3[4];

            vectors[0].X = startx;
            vectors[0].Y = _baseSize;
            vectors[0].Z = starty;

            vectors[1].X = endx;
            vectors[1].Y = _baseSize;
            vectors[1].Z = endy;

            vectors[2].X = endx;
            vectors[2].Y = 0.0f;
            vectors[2].Z = endy;

            vectors[3].X = startx;
            vectors[3].Y = 0.0f;
            vectors[3].Z = starty;

            foreach (var vector in vectors)
            {
                _globalVertexList.AddVectorToList(vector);
            }

            //Indexes for the above square
            short[] faceIndex = new short[6] {
                //0, 1, 2, 0, 2,3
                1, 0, 3, 1, 3, 2
            };

            Vector3 normal;

            if (!invertNormals)
            {
                normal = Vector3.Cross(vectors[1] - vectors[0], vectors[2] - vectors[1]);
            }
            else
            {
                normal = Vector3.Cross(vectors[2] - vectors[1], vectors[1] - vectors[0]);
            }

            normal = Vector3.Normalize(normal);

            model[0].VertexIndex = _globalVertexList.GetIndexOfVector(vectors[faceIndex[0]]);
            model[0].nx = normal.X;
            model[0].ny = normal.Y;
            model[0].nz = normal.Z;
            model[0].tx = 0.0f;
            model[0].ty = 0.0f;

            model[1].VertexIndex = _globalVertexList.GetIndexOfVector(vectors[faceIndex[1]]);
            model[1].nx = normal.X;
            model[1].ny = normal.Y;
            model[1].nz = normal.Z;
            model[1].tx = 1.0f;//4.0f; length divided by texture width
            model[1].ty = 0.0f;

            model[2].VertexIndex = _globalVertexList.GetIndexOfVector(vectors[faceIndex[2]]);
            model[2].nx = normal.X;
            model[2].ny = normal.Y;
            model[2].nz = normal.Z;
            model[2].tx = 1.0f;//4.0f;
            model[2].ty = 1.0f;

            model[3].VertexIndex = _globalVertexList.GetIndexOfVector(vectors[faceIndex[3]]);
            model[3].nx = normal.X;
            model[3].ny = normal.Y;
            model[3].nz = normal.Z;
            model[3].tx = 0.0f;
            model[3].ty = 0.0f;

            model[4].VertexIndex = _globalVertexList.GetIndexOfVector(vectors[faceIndex[4]]);
            model[4].nx = normal.X;
            model[4].ny = normal.Y;
            model[4].nz = normal.Z;
            model[4].tx = 1.0f;//4.0f;
            model[4].ty = 1.0f;

            model[5].VertexIndex = _globalVertexList.GetIndexOfVector(vectors[faceIndex[5]]);
            model[5].nx = normal.X;
            model[5].ny = normal.Y;
            model[5].nz = normal.Z;
            model[5].tx = 0.0f;
            model[5].ty = 1.0f;

            var meshBuilder = new PolygonBuilder(_device, _lightShader, _bufferFactory);
            return meshBuilder
                            .New()
                            .SetModel(model)
                            .SetScaling(1, 1, 1)
                            .WithTransformToWorld()
                            .SetTextureIndex(textureIndex)
                            .SetType(PolygonType.Wall);
        }

        public PolygonBuilder CreateMeshWithRotate(int startx, int starty, int endx, int endy, bool invertNormals, int textureIndex, 
            Vector3 direction, int itemWidth)
        {
            Model[] model = new Model[6];
            Vector3[] vectors = new Vector3[4];

            var sizeX = startx - endx;//itemWidth;
            var sizeZ = starty - endy; //itemWidth;
            var sizeY = (_baseSize);
            var positionX = startx - (itemWidth / 2);
            var positionZ = starty + (itemWidth) / 2;

            vectors[0].X = -0.5f;
            vectors[0].Y = 0.5f;
            vectors[0].Z = -0.5f;

            vectors[1].X = 0.5f;
            vectors[1].Y = 0.5f;
            vectors[1].Z = 0.5f;

            vectors[2].X = 0.5f;
            vectors[2].Y = -0.5f;
            vectors[2].Z = 0.5f;

            vectors[3].X = -0.5f;
            vectors[3].Y = -0.5f;
            vectors[3].Z = -0.5f;

            foreach (var vector in vectors)
            {
                _globalVertexList.AddVectorToList(vector);
            }

            //Indexes for the above square
            short[] faceIndex = new short[6] {
                0, 1, 2, 0, 2,3
                //1, 0, 3, 1, 3, 2
            };

            Vector3 normal;

            if (!invertNormals)
            {
                normal = Vector3.Cross(vectors[1] - vectors[0], vectors[2] - vectors[1]);
            }
            else
            {
                normal = Vector3.Cross(vectors[2] - vectors[1], vectors[1] - vectors[0]);
            }

            normal = Vector3.Normalize(normal);

            model[0].VertexIndex = _globalVertexList.GetIndexOfVector(vectors[faceIndex[0]]);
            model[0].nx = normal.X;
            model[0].ny = normal.Y;
            model[0].nz = normal.Z;
            model[0].tx = 0.0f;
            model[0].ty = 0.0f;

            model[1].VertexIndex = _globalVertexList.GetIndexOfVector(vectors[faceIndex[1]]);
            model[1].nx = normal.X;
            model[1].ny = normal.Y;
            model[1].nz = normal.Z;
            model[1].tx = 1.0f;//4.0f; length divided by texture width
            model[1].ty = 0.0f;

            model[2].VertexIndex = _globalVertexList.GetIndexOfVector(vectors[faceIndex[2]]);
            model[2].nx = normal.X;
            model[2].ny = normal.Y;
            model[2].nz = normal.Z;
            model[2].tx = 1.0f;//4.0f;
            model[2].ty = 1.0f;

            model[3].VertexIndex = _globalVertexList.GetIndexOfVector(vectors[faceIndex[3]]);
            model[3].nx = normal.X;
            model[3].ny = normal.Y;
            model[3].nz = normal.Z;
            model[3].tx = 0.0f;
            model[3].ty = 0.0f;

            model[4].VertexIndex = _globalVertexList.GetIndexOfVector(vectors[faceIndex[4]]);
            model[4].nx = normal.X;
            model[4].ny = normal.Y;
            model[4].nz = normal.Z;
            model[4].tx = 1.0f;//4.0f;
            model[4].ty = 1.0f;

            model[5].VertexIndex = _globalVertexList.GetIndexOfVector(vectors[faceIndex[5]]);
            model[5].nx = normal.X;
            model[5].ny = normal.Y;
            model[5].nz = normal.Z;
            model[5].tx = 0.0f;
            model[5].ty = 1.0f;

            double rotationAngle = 0;

            if (direction.X == 1)
            {
                rotationAngle = 90;
            }
            else if (direction.X == -1)
            {
                rotationAngle = 270;
            }

            if (direction.Z == 1)
            {
                rotationAngle = 0;
            }

            if (direction.Z == -1)
            {
                rotationAngle = 180;
            }

            rotationAngle = rotationAngle * Math.PI / 180;

            var meshBuilder = new PolygonBuilder(_device, _lightShader, _bufferFactory);
            return meshBuilder
                            .New()
                            .SetModel(model)
                            .SetScaling(itemWidth, sizeY, sizeZ)
                            //.SetRotationMatrix(Matrix.RotationY((float)rotationAngle))
                            .SetTranslationMatrix(Matrix.Translation(positionX, 32, positionZ))
                            .SetOriginVector(new Vector3(0, 0, 0))
                            //.SetDirectionVector(direction)
                            //.WithTransformToWorld()
                            .SetTextureIndex(textureIndex)
                            .SetType(PolygonType.Wall);
        }
    }
}
