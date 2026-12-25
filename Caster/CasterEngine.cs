using Caster.Entities;
using DungeonHack.Engine;
using DungeonHack.Sprites;
using FunAndGamesWithSharpDX.Engine;
using SharpDX.Direct2D1;
using SharpDX.DXGI;
using SharpDX.Mathematics.Interop;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Caster
{
    public enum Item_Type
    {
        Nothing = 0,
        Door = 1,
        Start_position1 = 19,
        Start_position2 = 20,
        Start_position3 = 21,
        Start_position4 = 22,
        Secret_door = 98,
        Gold_key = 43,
        Silver_key = 44,
        Cross = 52,
        Chalace = 53,
        Jewels = 54,
        Crown = 55,
        Dog_food = 29,
        Food = 47,
        First_aid_kit = 48,
        Extra_life = 56,
        Small_gun = 50,
        Machine_gun = 51,
        Ammo = 49,
        Chandelier = 27,
        Ceiling_light_green = 37,
        Floor_lamp = 26,
        Well = 60,
        Well_water = 59,
        Water = 23,
        Pool_of_blood = 61,
        Barrel = 58,
        Oil_drum = 24,
        Basket = 46,
        Table_with_chairs = 25,
        Table = 36,
        White_column = 30,
        Green_plant = 31,
        Brown_plant = 34,
        Vase = 35,
        Armor = 39,
        Flag = 62,
        Sink = 33,
        Utensils_brown = 38,
        Utensils_blue = 67,
        Stove = 68,
        Rack = 69,
        Bed = 45,
        Empty_cage = 40,
        Cage_skeleton = 41,
        Hanging_skeleton = 28,
        Skeleton = 32,
        Bones_1 = 42,
        Bones_2 = 64,
        Bones_3 = 65,
        Bones_4 = 66,
        Bones_blood = 57,
        Aardwolf_sign = 63,
        Vines = 70,
        Guard_1_Standing = 108,
        Guard_1_Standing1 = 109,
        Guard_1_Standing2 = 110,
        Guard_1_Standing3 = 111,
        SS_1_Standing1 = 126,
        SS_1_Standing2 = 127,
        SS_1_Standing3 = 128,
        SS_1_Standing4 = 129,
        Officer_1_Standing1 = 116,
        Officer_1_Standing2 = 117,
        Officer_1_Standing3 = 118,
        Officer_1_Standing4 = 119,
        Mutant_1_Standing1 = 216,
        Mutant_1_Standing2 = 217,
        Mutant_1_Standing3 = 218,
        Mutant_1_Standing4 = 219,
        Guard_3_Standing1 = 144,
        Guard_3_Standing2 = 145,
        Guard_3_Standing3 = 146,
        Guard_3_Standing4 = 147,
        SS_3_Standing1 = 162,
        SS_3_Standing2 = 163,
        SS_3_Standing3 = 164,
        SS_3_Standing4 = 165,
        Officer_3_Standing1 = 152,
        Officer_3_Standing2 = 153,
        Officer_3_Standing3 = 154,
        Officer_3_Standing4 = 155,
        Mutant_3_Standing1 = 234,
        Mutant_3_Standing2 = 235,
        Mutant_3_Standing3 = 236,
        Mutant_3_Standing4 = 237,
        Guard_4_Standing1 = 180,
        Guard_4_Standing2 = 181,
        Guard_4_Standing3 = 182,
        Guard_4_Standing4 = 183,
        SS_4_Standing1 = 198,
        SS_4_Standing2 = 199,
        SS_4_Standing3 = 200,
        SS_4_Standing4 = 201,
        Officer_4_Standing1 = 188,
        Officer_4_Standing2 = 189,
        Officer_4_Standing3 = 190,
        Officer_4_Standing4 = 191,
        Mutant_4_Standing1 = 252,
        Mutant_4_Standing2 = 253,
        Mutant_4_Standing3 = 254,
        Mutant_4_Standing4 = 255,
        Dog_1_Moving1 = 138,
        Dog_1_Moving2 = 139,
        Dog_1_Moving3 = 140,
        Dog_1_Moving4 = 141,
        Guard_1_Moving1 = 112,
        Guard_1_Moving2 = 113,
        Guard_1_Moving3 = 114,
        Guard_1_Moving4 = 115,
        SS_1_Moving1 = 130,
        SS_1_Moving2 = 131,
        SS_1_Moving3 = 132,
        SS_1_Moving4 = 133,
        Officer_1_Moving1 = 120,
        Officer_1_Moving2 = 121,
        Officer_1_Moving3 = 122,
        Officer_1_Moving4 = 123,
        Mutant_1_Moving1 = 220,
        Mutant_1_Moving2 = 221,
        Mutant_1_Moving3 = 222,
        Mutant_1_Moving4 = 223,
        Dog_3_Moving1 = 174,
        Dog_3_Moving2 = 175,
        Dog_3_Moving3 = 176,
        Dog_3_Moving4 = 177,
        Guard_3_Moving1 = 148,
        Guard_3_Moving2 = 149,
        Guard_3_Moving3 = 150,
        Guard_3_Moving4 = 151,
        SS_3_Moving1 = 166,
        SS_3_Moving2 = 167,
        SS_3_Moving3 = 168,
        SS_3_Moving4 = 169,
        Officer_3_Moving1 = 156,
        Officer_3_Moving2 = 157,
        Officer_3_Moving3 = 158,
        Officer_3_Moving4 = 159,
        Mutant_3_Moving1 = 238,
        Mutant_3_Moving2 = 239,
        Mutant_3_Moving3 = 240,
        Mutant_3_Moving4 = 241,
        Dog_4_Moving1 = 210,
        Dog_4_Moving2 = 211,
        Dog_4_Moving3 = 212,
        Dog_4_Moving4 = 213,
        Guard_4_Moving1 = 184,
        Guard_4_Moving2 = 185,
        Guard_4_Moving3 = 186,
        Guard_4_Moving4 = 187,
        SS_4_Moving1 = 202,
        SS_4_Moving2 = 203,
        SS_4_Moving3 = 204,
        SS_4_Moving4 = 205,
        Officer_4_Moving1 = 192,
        Officer_4_Moving2 = 193,
        Officer_4_Moving3 = 194,
        Officer_4_Moving4 = 195,
        Mutant_4_Moving1 = 256,
        Mutant_4_Moving2 = 257,
        Mutant_4_Moving3 = 258,
        Mutant_4_Moving4 = 259,
        Dead_Guard = 124,
        Red_PacMan = 224,
        Yellow_PacMan = 225,
        Rose_PacMan = 226,
        Blue_PacMan = 227,
        Hans_Grosse = 214,
        Dr_Schabbs = 196,
        Robed_Hitler = 160,
        Hitler = 178,
        Otto = 215,
        Gretel_Grosse = 197,
        General_Fettgesicht = 179,
        Turning_point1 = 90,
        Turning_point2 = 91,
        Turning_point3 = 92,
        Turning_point4 = 93,
        Turning_point5 = 94,
        Turning_point6 = 95,
        Turning_point7 = 96,
        Turning_point8 = 97,
        Endgame_trigger = 99
    }

    public static class SpriteIndex
    {
        public const int GUARD = 50;
        public const int DOG = 99;
        public const int SS = 138;
        public const int ZOMBIE = 187;
        public const int SSGUARD = 238;
        public const int GREEN_BARREL = 3;
        public const int TABLEANDCHAIRS = 4;
        public const int LAMP = 5;
        public const int CHANDELIER = 6;
        public const int SKELETON = 7;
        public const int DOG_FOOD = 8;
        public const int COLUMN = 9;
        public const int PLANT = 10;
        public const int BONES = 11;
        public const int DRINKING_FOUNTAIN = 12;
        public const int PLANT_IN_BLUE_POT = 13;
        public const int VASE = 14;
        public const int TABLE = 15;
        public const int LAMP_WITH_SHADOW = 16;
        public const int POTS_AND_PANS = 17;
        public const int SUIT_OF_ARMOUR = 18;
        public const int GIBBET = 19;
        public const int GIBBET_WITH_SKELETON = 20;
        public const int PILE_OF_BONES = 21;
        public const int GOLD_KEY = 22;
        public const int SILVER_KEY = 23;
        public const int BED = 24;
        public const int BASKET = 25;
        public const int CHICKEN_LEG = 26;
        public const int MEDI_KIT = 27;
        public const int AMMO = 28;
        public const int MACHINE_GUN = 29;
        public const int GATLING_GUN = 30;
        public const int GOLD_CROSS = 31;
        public const int GOLD_CUP = 32;
        public const int TREASURE = 33;
        public const int GOLD_CROWN = 34;
        public const int EXTRA_LIFE = 35;
        public const int BLOOD_AND_BONES = 36;
        public const int WOODEN_BARREL = 37;
        public const int WELL_WITH_WATER = 38;
        public const int WELL_WITHOUT_WATER = 39;
        public const int BLOOD = 40;
        public const int FLAG = 41;
        public const int BONES_2 = 42;
        public const int BONES_3 = 43;
        public const int BONES_4 = 44;
        public const int BONES_5 = 45;
        public const int POTS_AND_PANS_2 = 46;
        public const int FURNACE = 47;
        public const int SPEARS = 48;
        public const int VINES = 49;
    }

    public class Image
    {
        public int Width { get; set; }
        public int Height { get; set; }

        public int[] ImageData { get; set; }
    }
   
    public class CasterEngine : Engine2D
    {
        private RenderTarget _renderTarget;

        private SharpDX.Direct2D1.Device _device;

        private SharpDX.Direct2D1.DeviceContext _deviceContext;

        private Bitmap1 _target;
        private SolidColorBrush _redBrush;
        private SolidColorBrush _blueBrush;
        private SolidColorBrush _greenBrush;
        private SolidColorBrush _yellowBrush;
        private SolidColorBrush _whiteBrush;
        private SolidColorBrush _chosenBrush;

        private SolidColorBrush _redHalfBrush;
        private SolidColorBrush _blueHalfBrush;
        private SolidColorBrush _greenHalfBrush;
        private SolidColorBrush _yellowHalfBrush;
        private SolidColorBrush _whiteHalfBrush;

        private SharpDX.DirectWrite.Factory _factoryDW;
        private Surface _surface;

        private BitmapProperties1 _bitmapProperties1;
        private byte[] _buffer;
        private Image[] _textures;
        private Image[] _pictures;
        private Image[] _sprites;

        private Bitmap _backBufferBmp;

        private double[] _depthBuffer;
        private int[] _spriteOrder;
        private double[] _spriteDistance;

        private int Width = 1280;//1280;
        private int Height = 1096;//1096;

        private int mapWidth = 24;
        private int mapHeight = 24;
        private int texWidth = 64;
        private int texHeight = 64;
        private byte faceState = 0;
        private double timeupdate = 0.0f;

        private float posX = 32;
        private float posY = 32;
        private float dirX = -1;
        private float dirY = 0;
        private float planeX = 0;
        private float planeY = 0.66f;
        private MoveState CurrentMoveState { get; set; }
        private MapLoader _mapLoader;

        private Map[,] worldMap;
        
        private List<LineSegment> lines;

        private List<Item> _items;

        public void Setup(int map, int width=1280, int height=1096)
        {
            Width = width;
            Height = height;

            var renderer = base.Renderer;

            _device = new SharpDX.Direct2D1.Device(renderer.DXGIDevice);
            _deviceContext = new SharpDX.Direct2D1.DeviceContext(_device, DeviceContextOptions.None);
            _surface = renderer.DXGISwapChain.GetBackBuffer<Surface>(0);

            var factory = new SharpDX.Direct2D1.Factory(SharpDX.Direct2D1.FactoryType.MultiThreaded, DebugLevel.Information);

            _renderTarget = new RenderTarget(factory, _surface,
                new RenderTargetProperties(
                    new PixelFormat(Format.R8G8B8A8_UNorm, SharpDX.Direct2D1.AlphaMode.Premultiplied)));

            _bitmapProperties1 = new BitmapProperties1(
                new PixelFormat(Format.R8G8B8A8_UNorm,
                        SharpDX.Direct2D1.AlphaMode.Premultiplied), 120, 120, BitmapOptions.Target | BitmapOptions.CannotDraw);

            _target = new Bitmap1(_deviceContext, _surface, _bitmapProperties1);

            _deviceContext.Target = _target;

            _redBrush = new SolidColorBrush(_deviceContext, new SharpDX.Mathematics.Interop.RawColor4(1, 0, 0, 1));
            _blueBrush = new SolidColorBrush(_deviceContext, new SharpDX.Mathematics.Interop.RawColor4(0, 0, 1, 1));
            _greenBrush = new SolidColorBrush(_deviceContext, new SharpDX.Mathematics.Interop.RawColor4(0, 1, 0, 1));
            _yellowBrush = new SolidColorBrush(_deviceContext, new RawColor4(1, 0, 1, 1));
            _whiteBrush = new SolidColorBrush(_deviceContext, new RawColor4(1, 1, 1, 1));

            _redHalfBrush = new SolidColorBrush(_deviceContext, new SharpDX.Mathematics.Interop.RawColor4(0.5f, 0, 0, 0.5f));
            _blueHalfBrush = new SolidColorBrush(_deviceContext, new SharpDX.Mathematics.Interop.RawColor4(0, 0, 0.5f, 0.5f));
            _greenHalfBrush = new SolidColorBrush(_deviceContext, new SharpDX.Mathematics.Interop.RawColor4(0, 0.5f, 0, 0.5f));
            _yellowHalfBrush = new SolidColorBrush(_deviceContext, new RawColor4(0.5f, 0, 0.5f, 0.5f));
            _whiteHalfBrush = new SolidColorBrush(_deviceContext, new RawColor4(0.5f, 0.5f, 0.5f, 0.5f));

            _factoryDW = new SharpDX.DirectWrite.Factory();

            _buffer = new byte[Width * Height * 4];
            _backBufferBmp = new Bitmap(_deviceContext, new SharpDX.Size2(Width, Height),
                new BitmapProperties(_deviceContext.PixelFormat, 120, 120));

            _items = new List<Item>();

            _mapLoader = new MapLoader();
            worldMap = _mapLoader.GetMap(map);

            mapWidth = worldMap.GetLength(0);
            mapHeight = worldMap.GetLength(1);

            var startingPosition = new ushort[] { 19, 20, 21, 22};

            _depthBuffer = new double[Width + 1];

            for (int i = 0; i < mapWidth; i++)
            {
                for (int j = 0; j < mapHeight; j++)
                {
                    if (startingPosition.Contains(worldMap[i, j].Item))
                    {
                        posX = i + 0.5f;
                        posY = j + 0.5f;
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
                        _items.Add(new Door(x + 0.5f, y + 0.5f));
                    }
                    else
                    {
                        worldMap[x, y].IsBlocking = true;
                        worldMap[x, y].Texture = worldMap[x, y].Texture % 54 ;
                    }

                    var itemx = x + 0.5f;
                    var itemy = y + 0.5f;

                    switch (worldMap[x,y].Item)
                    {
                        case (int)Item_Type.Ammo: 
                            _items.Add(new Ammo(itemx, itemy));
                            break;
                        case (int)Item_Type.Barrel:
                            _items.Add(new Barrel(itemx, itemy));
                            break;
                        case (int)Item_Type.Basket:
                            _items.Add(new Basket(itemx, itemy));
                            break;
                        case (int)Item_Type.Ceiling_light_green:
                            _items.Add(new CeilingLightGreen(itemx, itemy));
                            break;
                        case (int)Item_Type.Chalace:
                            _items.Add(new Chalice(itemx, itemy));
                            break;
                        case (int)Item_Type.Cross:
                            _items.Add(new Cross(itemx, itemy));
                            break;
                        case (int)Item_Type.Crown:
                            _items.Add(new Crown(itemx, itemy));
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
                            _items.Add(new Dog(itemx, itemy, 0, new SharpDX.Vector3()));
                            break;
                        case (int)Item_Type.Dog_food: 
                            _items.Add(new DogFood(itemx, itemy));
                            break;
                        case (int)Item_Type.First_aid_kit:
                            _items.Add(new Medkit(itemx, itemy));
                            break;
                        case (int)Item_Type.Floor_lamp:
                            _items.Add(new FloorLamp(itemx, itemy));
                            break;
                        case (int)Item_Type.Food: 
                            _items.Add(new Food(itemx, itemy));
                            break;
                        case (int)Item_Type.Gold_key:
                            _items.Add(new GoldKey(itemx, itemy));
                            break;
                        case (int)Item_Type.Jewels:
                            _items.Add(new Jewels(itemx, itemy));
                            break;
                        case (int)Item_Type.Machine_gun:
                            _items.Add(new MachineGun(itemx, itemy));
                            break;
                        case (int)Item_Type.Oil_drum:
                            _items.Add(new Oildrum(itemx, itemy));
                            break;
                        case (int)Item_Type.Silver_key:
                            _items.Add(new SilverKey(itemx, itemy));
                            break;
                        case (int)Item_Type.Small_gun:
                            _items.Add(new SmallGun(itemx, itemy));
                            break;
                        case (int)Item_Type.Table: 
                            _items.Add(new Table(itemx, itemy));
                            break;
                        case (int)Item_Type.Table_with_chairs:
                            _items.Add(new TableWithChairs(itemx, itemy));
                            break;
                        case (int)Item_Type.Well:
                            _items.Add(new Well(itemx, itemy));
                            break;
                        case (int)Item_Type.Well_water:
                            _items.Add(new WellWithWater(itemx, itemy));
                            break;
                        case (int)Item_Type.Guard_1_Standing:
                        case (int)Item_Type.Guard_1_Standing1:
                        case (int)Item_Type.Guard_1_Standing2:
                        case (int)Item_Type.Guard_1_Standing3: 
                            _items.Add(new Guard(itemx, itemy, 0, new SharpDX.Vector3()));
                            break;
                        default:
                            break;
                    }
                }
            }

            //worldMap = new int[,]
            //{
            //    { 1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1},
            //    { 1,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,1},
            //    { 1,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,1},
            //    { 1,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,1},
            //    { 1,0,0,0,0,0,2,2,2,2,2,0,0,0,0,3,0,3,0,3,0,0,0,1},
            //    { 1,0,0,0,0,0,2,0,0,0,2,0,0,0,0,0,0,0,0,0,0,0,0,1},
            //    { 1,0,0,0,0,0,2,0,0,0,2,0,0,0,0,3,0,0,0,3,0,0,0,1},
            //    { 1,0,0,0,0,0,2,0,0,0,2,0,0,0,0,0,0,0,0,0,0,0,0,1},
            //    { 1,0,0,0,0,0,2,2,0,2,2,0,0,0,0,3,0,3,0,3,0,0,0,1},
            //    { 1,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,1},
            //    { 1,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,1},
            //    { 1,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,6,6,6,6,0,0,0,1},
            //    { 1,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,6,0,0,0,0,0,0,1},
            //    { 1,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,6,0,0,0,0,0,0,1},
            //    { 1,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,7,0,0,0,0,0,0,1},
            //    { 1,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,7,0,0,0,0,0,0,1},
            //    { 1,4,4,4,4,4,4,4,4,0,0,0,0,0,0,0,7,0,0,0,0,0,0,1},
            //    { 1,4,0,4,0,0,0,0,4,0,0,0,0,0,0,0,7,0,0,0,0,0,0,1},
            //    { 1,4,0,0,0,0,5,0,4,0,0,0,0,0,0,0,0,0,0,0,0,0,0,1},
            //    { 1,4,0,4,0,0,0,0,4,0,0,0,0,0,0,0,0,0,0,0,0,0,0,1},
            //    { 1,4,0,4,4,4,4,4,4,0,0,0,0,0,0,0,0,0,0,0,0,0,0,1},
            //    { 1,4,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,1},
            //    { 1,4,4,4,4,4,4,4,4,0,0,0,0,0,0,0,0,0,0,0,0,0,0,1},
            //    { 1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1}
            //};

            lines = new List<LineSegment>();

            CurrentMoveState = new MoveState();

            Form.KeyDown += KeyDown;
            Form.KeyUp += KeyUp;

        }

        public void Dispose()
        {
            Form.KeyUp -= KeyUp;
            Form.KeyDown -= KeyDown;
        }

        public override void DrawScene()
        {
            _backBufferBmp.CopyFromMemory(_buffer, Width * 4);

            _deviceContext.Target = _target;
            _deviceContext.BeginDraw();

            _deviceContext.DrawBitmap(_backBufferBmp, 1.0f, BitmapInterpolationMode.Linear);
            _deviceContext.EndDraw();

//            _deviceContext.Clear(new RawColor4(0, 0, 0, 0));


            //foreach (var lineSegment in lines)
            //{
            //    _deviceContext.DrawLine(new RawVector2(lineSegment.drawX, lineSegment.drawStart), new RawVector2(lineSegment.drawX, lineSegment.drawEnd), lineSegment.brush);
            //}

            //_deviceContext.EndDraw();
        }

        public override void InitializeScene()
        {
            LoadWolfensteinTextures();
            LoadWolfensteinPictures();
            LoadWolfensteinSprites();
        }

        public void LoadWolfensteinTextures()
        {
            var numberOfWolfensteinTextures = 53;
            _textures = new Image[numberOfWolfensteinTextures];

            for (int i=0; i < numberOfWolfensteinTextures; i++)
            {
                _textures[i] = LoadImage($"Caster.textures.texture-{i+1}.png");
            }
        }

        private void LoadWolfensteinPictures()
        {
            _pictures = new Image[3];

            _pictures[0] = LoadImage($"Caster.pics.face-front.png", 24, 32);
            _pictures[1] = LoadImage($"Caster.pics.face-left.png", 24, 32);
            _pictures[2] = LoadImage($"Caster.pics.face-right.png", 24, 32);
        }

        private void LoadWolfensteinSprites()
        {
            var numberOfSprites = 436;
            _sprites = new Image[numberOfSprites];

            _sprites[0] = LoadImage($"Caster.pics.barrel.png");

            for (int i = 1; i<numberOfSprites; i++)
            {
                _sprites[i] = LoadImage($"Caster.sprites.SPR{i.ToString("00000")}.png", 47, 64);
            }
        }

        private int[] LoadImage(string resource, out int textureWidth, out int textureHeight)
        {
            var entryAssembly = System.Reflection.Assembly.GetEntryAssembly();
            
            using (var resourceStream = entryAssembly.GetManifestResourceStream(resource))
            {
                var bitmap = new System.Drawing.Bitmap(resourceStream);
                textureWidth = bitmap.Width;
                textureHeight = bitmap.Height;
                var buffer = new int[textureWidth * textureHeight];

                for (int x = 0; x < textureWidth; x++)
                {
                    for (int y = 0; y < textureHeight; y++)
                    {
                        buffer[textureWidth * y + x] = bitmap.GetPixel(x, y).ToArgb();
                    }
                }

                return buffer;
            }
        }

        private Image LoadImage(string resource)
        {
            var imageData = LoadImage(resource, out var imageWidth, out var imageHeight);

            return new Image
            {
                Width = imageWidth,
                Height = imageHeight,
                ImageData = imageData
            };
        }


        private Image LoadImage(string resource, int textureWidth, int textureHeight)
        {
            var entryAssembly = System.Reflection.Assembly.GetEntryAssembly();
            var buffer = new int[textureWidth * textureHeight];

            using (var resourceStream = entryAssembly.GetManifestResourceStream(resource))
            {
                System.Drawing.Bitmap bitmap = new System.Drawing.Bitmap(resourceStream);
                var resizedBitmap = new System.Drawing.Bitmap(bitmap, new System.Drawing.Size(textureWidth, textureHeight));

                for (int x = 0; x < textureWidth; x++)
                {
                    for (int y=0; y<textureHeight; y++)
                    {
                        buffer[textureWidth * y + x] = resizedBitmap.GetPixel(x, y).ToArgb();
                    }
                }

                return new Image
                {
                    Width = textureWidth,
                    Height = textureHeight,
                    ImageData = buffer
                };
            }
        }


        public override void PreRenderScene()
        {

        }

        public void DrawWalls(int begin, int end)
        {
            float sideDistX;
            float sideDistY;
            float perpWallDist;

            int stepX;
            int stepY;

            for (int x = begin; x < end; x++)
            {
                int hit = 0;
                int side = 0;
                int mapX = (int)posX;
                int mapY = (int)posY;
                int originalMapX = mapX;
                int originalMapY = mapY;

                float cameraX = 2 * x / (float)Width - 1;
                float rayDirX = dirX + planeX * cameraX;
                float rayDirY = dirY + planeY * cameraX;

                float deltaDistX = (rayDirY == 0) ? 0 : (rayDirX == 0) ? 1 : Math.Abs(1 / rayDirX);
                float deltaDistY = (rayDirX == 0) ? 0 : (rayDirY == 0) ? 1 : Math.Abs(1 / rayDirY);

                if (rayDirX < 0)
                {
                    stepX = -1;
                    sideDistX = (posX - mapX) * deltaDistX;
                }
                else
                {
                    stepX = 1;
                    sideDistX = (mapX + 1.0f - posX) * deltaDistX;
                }

                if (rayDirY < 0)
                {
                    stepY = -1;
                    sideDistY = (posY - mapY) * deltaDistY;
                }
                else
                {
                    stepY = 1;
                    sideDistY = (mapY + 1.0f - posY) * deltaDistY;
                }

                while (hit == 0)
                {
                    if (sideDistX < sideDistY)
                    {
                        sideDistX += deltaDistX;
                        mapX += stepX;
                        side = 0;
                    }
                    else
                    {
                        sideDistY += deltaDistY;
                        mapY += stepY;
                        side = 1;
                    }

                    if (mapX >= mapWidth)
                    {
                        mapX = mapWidth - 1;
                    }

                    if (mapY >= mapHeight)
                    {
                        mapY = mapHeight - 1;
                    }

                    if (worldMap[mapX, mapY].Texture > 0)
                    {
                        hit = 1;
                    }
                }

                if (side == 0)
                {
                    if (worldMap[mapX, mapY].IsDoor)
                    {
                        perpWallDist = ((mapX - (posX) + (1 - stepX) / 2) / rayDirX);
                    }
                    else
                    {
                        perpWallDist = (mapX - posX + (1 - stepX) / 2) / rayDirX;
                    }
                }
                else
                {
                    if (worldMap[mapX, mapY].IsDoor)
                    {
                        perpWallDist = ((mapY - (posY) + (1 - stepY) / 2) / rayDirY);
                    }
                    else
                    {
                        perpWallDist = (mapY - posY + (1 - stepY) / 2) / rayDirY;
                    }
                }

                int lineHeight = (int)(Height / perpWallDist);

                int drawStart = -lineHeight / 2 + Height / 2;
                if (drawStart < 0)
                {
                    drawStart = 0;
                }
                int drawEnd = lineHeight / 2 + Height / 2;
                if (drawEnd >= Height)
                {
                    drawEnd = Height - 1;
                }

                //ChooseBrush(side, mapX, mapY);

                int texNum = worldMap[mapX, mapY].Texture - 1;

                float wallX;
                if (side == 0)
                {
                    if (worldMap[mapX, mapY].IsDoor)
                    {
                        wallX = ((posY) + perpWallDist * rayDirY);
                    }
                    else
                    {
                        wallX = posY + perpWallDist * rayDirY;
                    }
                    if (((mapX-1) >= 0 && worldMap[mapX - 1, mapY].IsDoor) || 
                        ((mapX+1) < mapWidth && worldMap[mapX+1, mapY].IsDoor))// ((Math.Abs(originalMapX - mapX) <= 1))// && isOnDoorLocation)
                    {
                        texNum = 50;
                    }
                }
                else
                {
                    if (worldMap[mapX, mapY].IsDoor)
                    {
                        wallX = ((posX) + perpWallDist * rayDirX);
                    }
                    else
                    {
                        wallX = posX + perpWallDist * rayDirX;
                    }
                    if (((mapY-1) >= 0 && worldMap[mapX, mapY-1].IsDoor) || 
                        ((mapY+1 < mapHeight) && worldMap[mapX, mapY+1].IsDoor))//((Math.Abs(originalMapY - mapY) <= 1))// && isOnDoorLocation)
                    {
                        texNum = 50;
                    }
                }
                wallX -= (float)Math.Floor(wallX);

                int texX = (int)(wallX * texWidth);

                if (side == 0 && rayDirX > 0)
                {
                    texX = texWidth - texX - 1;
                }
                if (side == 1 && rayDirY < 0)
                {
                    texX = texWidth - texX - 1;
                }

                float step = 1.0f * texHeight / lineHeight;
                float texPos = (drawStart - Height / 2 + lineHeight / 2) * step;

                for (int y = drawStart; y < drawEnd; y++)
                {
                    int texY = (int)texPos & (texHeight - 1);
                    texPos += step;

                    var entry = texHeight * texY + texX;

                    if (entry >= _textures[texNum].ImageData.Length)
                    {
                        entry = _textures[texNum].ImageData.Length - 1;
                    }

                    int color = _textures[texNum].ImageData[entry];
                    if (side == 1) color = (color >> 1) & 8355711;

                    var bufferLocation = ((y * Width) + (x)) * 4;

                    var colorRGB = System.Drawing.Color.FromArgb(color);

                    _buffer[bufferLocation] = colorRGB.R;
                    _buffer[bufferLocation + 1] = colorRGB.G;
                    _buffer[bufferLocation + 2] = colorRGB.B;
                    _buffer[bufferLocation + 3] = colorRGB.A;
                }

                double floorXWall, floorYWall; //x, y position of the floor texel at the bottom of the wall

                //4 different wall directions possible
                if (side == 0 && rayDirX > 0)
                {
                    floorXWall = mapX;
                    floorYWall = mapY + wallX;
                }
                else if (side == 0 && rayDirX < 0)
                {
                    floorXWall = mapX + 1.0;
                    floorYWall = mapY + wallX;
                }
                else if (side == 1 && rayDirY > 0)
                {
                    floorXWall = mapX + wallX;
                    floorYWall = mapY;
                }
                else
                {
                    floorXWall = mapX + wallX;
                    floorYWall = mapY + 1.0;
                }

                double distWall, distPlayer, currentDist;

                distWall = perpWallDist;
                distPlayer = 0.0;

                if (drawEnd < 0) drawEnd = Height; //becomes < 0 when the integer overflows

                //draw the floor from drawEnd to the bottom of the screen
                for (int y = drawEnd + 1; y < Height; y++)
                {
                    currentDist = Height / (2.0 * y - Height); //you could make a small lookup table for this instead

                    double weight = (currentDist - distPlayer) / (distWall - distPlayer);

                    double currentFloorX = weight * floorXWall + (1.0 - weight) * posX;
                    double currentFloorY = weight * floorYWall + (1.0 - weight) * posY;

                    int floorTexX, floorTexY;
                    floorTexX = (int)(currentFloorX * texWidth) % texWidth;
                    floorTexY = (int)(currentFloorY * texHeight) % texHeight;

                    //floor
                    var color = (_textures[3].ImageData[texWidth * floorTexY + floorTexX] >> 1) & 8355711;

                    var bufferLocation = ((y * Width) + (x)) * 4;

                    var colorRGB = System.Drawing.Color.FromArgb(color);

                    _buffer[bufferLocation] = colorRGB.R;
                    _buffer[bufferLocation + 1] = colorRGB.G;
                    _buffer[bufferLocation + 2] = colorRGB.B;
                    _buffer[bufferLocation + 3] = colorRGB.A;


                    //ceiling (symmetrical!)
                    color = _textures[6].ImageData[texWidth * floorTexY + floorTexX];
                    colorRGB = System.Drawing.Color.FromArgb(color);

                    bufferLocation = (((Height - y) * Width) + x) * 4;
                    _buffer[bufferLocation] = colorRGB.R;
                    _buffer[bufferLocation + 1] = colorRGB.G;
                    _buffer[bufferLocation + 2] = colorRGB.B;
                    _buffer[bufferLocation + 3] = colorRGB.A;
                }

                _depthBuffer[x] = perpWallDist;
            }
        }

        private void DrawSprites()
        {
            foreach (var item in _items)
            {
                item.DistanceToPlayer = ((posX - item.X) * (posX - item.X) + (posY - item.Y) * (posY - item.Y));
            }

            var orderedList = _items.OrderByDescending(x => x.DistanceToPlayer);

            foreach (var item in orderedList)
            {
                Image sprite;
                float correctionFactor;
                double transformX;
                double transformY;
                double invDist = 1.0 / (planeX * dirY - planeY * dirX);
                double spriteX = item.X - posX;
                double spriteY = item.Y - posY;

                if (item.MapId == (int)Item_Type.Door)
                {
                    sprite = _textures[((Door)item).TextureId];
                    correctionFactor = 1.0f;
                    transformX = invDist * (dirY * spriteX - dirX * spriteY);
                    transformY = invDist * (-planeY * spriteX + planeX * spriteY);
                }
                else
                {
                    sprite = _sprites[item.GetSpriteId(posX, posY)];
                    correctionFactor = sprite.Width / 128;
                    transformX = invDist * (dirY * spriteX - dirX * spriteY);
                    transformY = invDist * (-planeY * spriteX + planeX * spriteY);
                }
                
                int spriteScreenX = (int)((Width / 2) * (1 + transformX / transformY));

                int spriteHeight = (int)(Math.Abs(Height / transformY));

                int drawStartY = (-spriteHeight + Height) / 2;

                if (drawStartY < 0)
                {
                    drawStartY = 0;
                }

                int drawEndY = (spriteHeight + Height) / 2;

                if (drawEndY >= Height)
                {
                    drawEndY = Height - 1;
                }

                int spriteWidth = (int)Math.Abs((Height / transformY) * correctionFactor); // correct aspect ratio of sprite texture
                //int spriteWidth = (int)Math.Abs(sprite.Height / transformY);
                int drawStartX = -spriteWidth / 2 + spriteScreenX;
                if (drawStartX < 0)
                {
                    drawStartX = 0;
                }
                int drawEndX = spriteWidth / 2 + spriteScreenX;
                if (drawEndX >= Width)
                {
                    drawEndX = Width - 1;
                }

                for (int stripe = drawStartX; stripe < drawEndX; stripe++)
                {
                    //int texX = (int)(256 * (stripe - (-spriteWidth / 2 + spriteScreenX)) * sprite.Width / spriteWidth) / 256;
                    int texX = (stripe - (-spriteWidth / 2 + spriteScreenX)) * sprite.Width / spriteWidth;

                    if (transformY > 0 && stripe > 0 && stripe < Width && transformY < _depthBuffer[stripe])
                    {
                        for (int y = drawStartY; y < drawEndY; y++)
                        {
                            int d = (y) * 256 - Height * 128 + spriteHeight * 128; //256 and 128 factors to avoid floats
                            int texY = ((d * sprite.Height) / spriteHeight) / 256;

                            var bufferPosition = (sprite.Width * texY) + texX;

                            if (bufferPosition >= sprite.ImageData.Length || bufferPosition < 0)
                                continue;

                            var color = sprite.ImageData[bufferPosition];

                            var colorRGB = System.Drawing.Color.FromArgb(color);

                            if (colorRGB.A > 0) //check transparency
                            {
                                var bufferLocation = ((y * Width) + stripe) * 4;
                                _buffer[bufferLocation] = colorRGB.R;
                                _buffer[bufferLocation + 1] = colorRGB.G;
                                _buffer[bufferLocation + 2] = colorRGB.B;
                                _buffer[bufferLocation + 3] = colorRGB.A;
                            }
                        }
                    }
                }

            }
        }

        public override void UpdateScene()
        {
            //lines.Clear();
            Array.Clear(_buffer, 0, _buffer.Length);
           
            int numberOfWallDrawThreads = 10;
            int endWallNum = Width / numberOfWallDrawThreads;
            var wallDrawTasks = new Task[numberOfWallDrawThreads];

            for (int i = 0; i < numberOfWallDrawThreads; i++)
            {
                var begin = i * endWallNum;
                var end = (i + 1) * endWallNum;
                wallDrawTasks[i] = new Task(() => DrawWalls(begin, end));
                wallDrawTasks[i].Start();
            }

            Task.WaitAll(wallDrawTasks);

            DrawSprites();

            var frameTime = (float)Timer.DeltaTime * 100.0f;
            float moveSpeed = frameTime * 0.1f;
            float rotSpeed = frameTime * 0.035f;

            if (CurrentMoveState.MoveForward)
            {
                if (worldMap[(int)(posX + dirX * moveSpeed), (int)posY].IsBlocking == false)
                {
                    posX += dirX * moveSpeed;
                }
                if (worldMap[(int)posX, (int)(posY + dirY * moveSpeed)].IsBlocking == false)
                {
                    posY += dirY * moveSpeed;
                }
            }

            if (CurrentMoveState.MoveBackward)
            {
                if (worldMap[(int)(posX - dirX * moveSpeed), (int)posY].IsBlocking == false)
                {
                    posX -= dirX * moveSpeed;
                }
                if (worldMap[(int)posX, (int)(posY - dirY * moveSpeed)].IsBlocking == false)
                {
                    posY -= dirY * moveSpeed;
                }
            }

            if (CurrentMoveState.MoveRight)
            {
                float oldDirX = dirX;
                dirX = dirX * (float)Math.Cos(-rotSpeed) - dirY * (float)Math.Sin(-rotSpeed);
                dirY = oldDirX * (float)Math.Sin(-rotSpeed) + dirY * (float)Math.Cos(-rotSpeed);
                float oldPlaneX = planeX;
                planeX = planeX * (float)Math.Cos(-rotSpeed) - planeY * (float)Math.Sin(-rotSpeed);
                planeY = oldPlaneX * (float)Math.Sin(-rotSpeed) + planeY * (float)Math.Cos(-rotSpeed);
            }

            if (CurrentMoveState.MoveLeft)
            {
                float oldDirX = dirX;
                dirX = dirX * (float)Math.Cos(rotSpeed) - dirY * (float)Math.Sin(rotSpeed);
                dirY = oldDirX * (float)Math.Sin(rotSpeed) + dirY * (float)Math.Cos(rotSpeed);
                float oldPlaneX = planeX;
                planeX = planeX * (float)Math.Cos(rotSpeed) - planeY * (float)Math.Sin(rotSpeed);
                planeY = oldPlaneX * (float)Math.Sin(rotSpeed) + planeY * (float)Math.Cos(rotSpeed);
            }

            DrawImageToBuffer(_pictures[faceState].ImageData, 24, 32, (Width / 2) - 12, Height - 33);

            if (Timer.TotalTime() - timeupdate >= 1.55f)
            {
                //animation order
                // straight
                // left
                // right

                timeupdate += 1.01;

                faceState++;

                if (faceState > 2)
                {
                    faceState = 0;
                }

                foreach (var item in _items.Where(x => x.MapId == (int) Item_Type.Guard_1_Standing))
                {
                    item.ItemState++;

                    if (item.ItemState > 4)
                    {
                        item.ItemState = 0;
                    }
                }
            }
        }

        private void DrawImageToBuffer(int[] image, int width, int height, int PositionX, int PositionY)
        {
            for (int i=0; i < width; i++)
            {
                for (int j=0; j < height; j++)
                {
                    var bufferLocation = ((j + PositionY) * Width + (i + PositionX)) * 4;
                    var imagePosition = j * width + i;

                    var colorRGB = System.Drawing.Color.FromArgb(image[imagePosition]);

                    _buffer[bufferLocation] = colorRGB.R;
                    _buffer[bufferLocation + 1] = colorRGB.G;
                    _buffer[bufferLocation + 2] = colorRGB.B;
                    _buffer[bufferLocation + 3] = colorRGB.A;
                }
            }
        }
        
        private void ChooseBrush(int side, int mapX, int mapY)
        {
            if (side == 0)
            {
                switch (worldMap[mapX, mapY].Texture)
                {
                    case 1:
                        _chosenBrush = _redBrush;
                        break;
                    case 2:
                        _chosenBrush = _greenBrush;
                        break;
                    case 3:
                        _chosenBrush = _blueBrush;
                        break;
                    case 4:
                        _chosenBrush = _whiteBrush;
                        break;
                    case 5:
                        _chosenBrush = _yellowBrush;
                        break;
                }
            }
            else
            {
                switch (worldMap[mapX, mapY].Texture)
                {
                    case 1:
                        _chosenBrush = _redHalfBrush;
                        break;
                    case 2:
                        _chosenBrush = _greenHalfBrush;
                        break;
                    case 3:
                        _chosenBrush = _blueHalfBrush;
                        break;
                    case 4:
                        _chosenBrush = _whiteHalfBrush;
                        break;
                    case 5:
                        _chosenBrush = _yellowHalfBrush;
                        break;
                }
            }
        }

        protected void KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Up:
                case Keys.W:
                    CurrentMoveState.MoveForward = true;
                    break;
                case Keys.Down:
                case Keys.S:
                    CurrentMoveState.MoveBackward = true;
                    break;
                case Keys.Left:
                case Keys.A:
                    CurrentMoveState.MoveLeft = true;
                    break;
                case Keys.Right:
                case Keys.D:
                    CurrentMoveState.MoveRight = true;
                    break;
            }
        }

        protected void KeyUp(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Up:
                case Keys.W:
                    CurrentMoveState.MoveForward = false;
                    break;
                case Keys.Down:
                case Keys.S:
                    CurrentMoveState.MoveBackward = false;
                    break;
                case Keys.Left:
                case Keys.A:
                    CurrentMoveState.MoveLeft = false;
                    break;
                case Keys.Right:
                case Keys.D:
                    CurrentMoveState.MoveRight = false;
                    break;
            }
        }
    }

    struct LineSegment
    {
        public int drawX;
        public int drawStart;
        public int drawEnd;
        public SolidColorBrush brush;
    }

}
