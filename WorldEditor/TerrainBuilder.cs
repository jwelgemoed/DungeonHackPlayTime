using DungeonHack.Builders;
using DungeonHack.Entities;
using FunAndGamesWithSharpDX.Entities;
using SharpDX;
using System.Collections.Generic;
using DungeonHack.DirectX;
using DungeonHack;
using SharpDX.Direct3D11;
using System;
using FunAndGamesWithSharpDX.DirectX;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;
using System.Threading.Tasks;


namespace WorldEditor
{
    public class TerrainBuilder
    {
        private int _baseSize = 64;
        private int _floorTextureIndex = 1;//1;
        private GlobalVertexList _globalVertexList;
        private Device _device;
        private LightShader _lightShader;
        private BufferFactory _bufferFactory;
        private List<int> _indexUpdateList;
        private int _sizeX;
        private int _sizeY;
        private int _terrainWidth;
        private int _terrainHeight;
        private Bitmap _heightMap;
        private object _lock = new object();
        private object _lock2 = new object();

        public TerrainBuilder(Device device, LightShader shader, BufferFactory bufferFactory, GlobalVertexList globalVertexList)
        {
            _globalVertexList = globalVertexList;
            _device = device;
            _lightShader = shader;
            _bufferFactory = bufferFactory;
            _indexUpdateList = new List<int>();
            _sizeX = 300;
            _sizeY = 200;
        }

        public IEnumerable<Polygon> GeneratePolygons(string heightmap)
        {
            ReadHeightmap(heightmap);

            var polygonBuilders = new List<PolygonBuilder>();

            Parallel.For(0, _sizeX, (i) =>
            {
                Parallel.For(0, _sizeY, (j) =>
                {
                    int startx = i * _baseSize;
                    int endx = (i + 1) * _baseSize;
                    int starty = j * _baseSize;
                    int endy = (j + 1) * _baseSize;

                    var builder = CreateFloorMesh(startx, starty, endx, endy);

                    lock (_lock)
                    {
                        polygonBuilders.Add(builder);
                    }
                });
            });

            //for (int i = 0; i < _sizeX; i++)
            //{
            //    for (int j = 0; j < _sizeY; j++)
            //    {
            //        int startx = i * _baseSize;
            //        int endx = (i + 1) * _baseSize;
            //        int starty = j * _baseSize;
            //        int endy = (j + 1) * _baseSize;

            //        var builder = CreateFloorMesh(startx, starty, endx, endy);

            //        lock (_lock)
            //        {
            //            polygonBuilders.Add(builder);
            //        }
            //    }
            //}

            var polygons = new List<Polygon>();

            var random = new Random();

            _indexUpdateList.ForEach(x =>
            {
                var vector = _globalVertexList.GetVector(x);
                //vector.Y *= random.NextFloat(0.95f, 1.05f);

                var height = GetHeightFromHeightMap((int)vector.X, (int)vector.Z) / 15.0f;
                vector.Y = height;

                _globalVertexList.ReplaceVectorAtIndex(x, vector);
            });

            polygonBuilders.ForEach(x => polygons.Add(x.Build(_globalVertexList)));

            return polygons;
        }

        private void ReadHeightmap(string bitmap)
        {
            _heightMap = new Bitmap(bitmap, true);
            _terrainWidth = _heightMap.Width;  
            _terrainHeight = _heightMap.Height;
        }

        private float GetHeightFromHeightMap(int x, int y)
        {
            //var posX = x / _baseSize;
            //var posY = y / _baseSize;
            var posX = (x/_baseSize) % _terrainWidth;
            var posY = (y/_baseSize) % _terrainHeight;

            if (posX <= 0)
            { 
                posX = 0;
            }

            if (posY <= 0)
            {
                posY = 0;
            }

            if (posX >= _sizeX - 1)
            {
                posX = _sizeX - 1;  
            }

            if (posY >= _sizeY - 1)
            {
                posY = _sizeY - 1;
            }


            return ((_heightMap.GetPixel(posX, posY).B) * 1.0f) - 255;
        }


        public PolygonBuilder CreateFloorMesh(int startx, int starty, int endx, int endy)
        {
            Model[] model = new Model[6];
            Vector3[] vectors = new Vector3[4];

            var avgHeight = 1.0f;

            vectors[0].X = startx;
            vectors[0].Y = avgHeight;
            vectors[0].Z = starty;

            vectors[1].X = endx;
            vectors[1].Y = avgHeight;
            vectors[1].Z = starty;

            vectors[2].X = endx;
            vectors[2].Y = avgHeight;
            vectors[2].Z = endy;

            vectors[3].X = startx;
            vectors[3].Y = avgHeight;
            vectors[3].Z = endy;

            foreach (var vector in vectors)
            {
                var vectorId = _globalVertexList.AddVectorToList(vector);

                lock (_lock2)
                {
                    _indexUpdateList.Add(vectorId);
                }
            }

            //foreach (var vector in vectors)
            //{
            //    _globalVertexList.AddVectorToList(vector);
            //}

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
                            .SetTextureIndex(_floorTextureIndex)
                            .SetType(PolygonType.Floor);

        }
    }
}
