using DungeonHack.Builders;
using DungeonHack.Entities;
using FunAndGamesWithSharpDX.Entities;
using SharpDX;
using System.Collections.Generic;
using DungeonHack.DirectX;
using DungeonHack;
using SharpDX.Direct3D11;
using System;

namespace MazeEditor
{
    public class GridPolygonBuilder
    {
        private GridBoard _gridBoard;
        private int _baseSize = 64;
        private int _floorTextureIndex = 1;
        private int _ceilingTextureIndex = 1;//2;//1;//2;
        private int _wallTextureIndex = 1;//1;//9;
        private GlobalVertexList _globalVertexList;
        private Device _device;
        private LightShader _lightShader;
        private BufferFactory _bufferFactory;

        public GridPolygonBuilder(GridBoard gridboard, 
            Device device, LightShader shader, BufferFactory bufferFactory, GlobalVertexList globalVertexList)
        {
            _gridBoard = gridboard;
            _globalVertexList = globalVertexList;
            _device = device;
            _lightShader = shader;
            _bufferFactory = bufferFactory;
        }

        public List<Polygon> GeneratePolygons()
        {
            var polygonBuilders = new List<PolygonBuilder>();

            AddWallSpans(polygonBuilders);
            AddFloorAndCeilingSpans(polygonBuilders);

            var polygons = new List<Polygon>();
            polygonBuilders.ForEach(x => polygons.Add(x.Build(_globalVertexList)));

            foreach (var polygon in polygons)
            {
                if (polygon.PolygonType == PolygonType.Wall)
                {
                    ExpandFlatBoundingBox(polygon);
                }
            }

            return polygons;
        }

        private static void ExpandFlatBoundingBox(Polygon polygon)
        {
            const float padding = 1.0f;
            const float verticalPadding = 64.0f;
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

            minimum.Y -= verticalPadding;
            maximum.Y += verticalPadding;

            polygon.BoundingBox = new AABoundingBox(new BoundingBox(minimum, maximum), null);
        }

        private void AddWallSpans(List<PolygonBuilder> polygonBuilders)
        {
            AddWestWallSpans(polygonBuilders);
            AddEastWallSpans(polygonBuilders);
            AddNorthWallSpans(polygonBuilders);
            AddSouthWallSpans(polygonBuilders);
        }

        private void AddWestWallSpans(List<PolygonBuilder> polygonBuilders)
        {
            for (int i = 1; i < _gridBoard.SizeX; i++)
            {
                var j = 0;

                while (j < _gridBoard.SizeY)
                {
                    if (!IsFilled(i, j) || IsFilled(i - 1, j))
                    {
                        j++;
                        continue;
                    }

                    var start = j;
                    while (j < _gridBoard.SizeY && IsFilled(i, j) && !IsFilled(i - 1, j))
                    {
                        j++;
                    }

                    int x = i * _baseSize;
                    polygonBuilders.Add(CreateMesh(x, j * _baseSize, x, start * _baseSize, true));
                }
            }
        }

        private void AddEastWallSpans(List<PolygonBuilder> polygonBuilders)
        {
            for (int i = 0; i < _gridBoard.SizeX - 1; i++)
            {
                var j = 0;

                while (j < _gridBoard.SizeY)
                {
                    if (!IsFilled(i, j) || IsFilled(i + 1, j))
                    {
                        j++;
                        continue;
                    }

                    var start = j;
                    while (j < _gridBoard.SizeY && IsFilled(i, j) && !IsFilled(i + 1, j))
                    {
                        j++;
                    }

                    int x = (i + 1) * _baseSize;
                    polygonBuilders.Add(CreateMesh(x, start * _baseSize, x, j * _baseSize, true));
                }
            }
        }

        private void AddNorthWallSpans(List<PolygonBuilder> polygonBuilders)
        {
            for (int j = 1; j < _gridBoard.SizeY; j++)
            {
                var i = 0;

                while (i < _gridBoard.SizeX)
                {
                    if (!IsFilled(i, j) || IsFilled(i, j - 1))
                    {
                        i++;
                        continue;
                    }

                    var start = i;
                    while (i < _gridBoard.SizeX && IsFilled(i, j) && !IsFilled(i, j - 1))
                    {
                        i++;
                    }

                    int z = j * _baseSize;
                    polygonBuilders.Add(CreateMesh(start * _baseSize, z, i * _baseSize, z, true));
                }
            }
        }

        private void AddSouthWallSpans(List<PolygonBuilder> polygonBuilders)
        {
            for (int j = 0; j < _gridBoard.SizeY - 1; j++)
            {
                var i = 0;

                while (i < _gridBoard.SizeX)
                {
                    if (!IsFilled(i, j) || IsFilled(i, j + 1))
                    {
                        i++;
                        continue;
                    }

                    var start = i;
                    while (i < _gridBoard.SizeX && IsFilled(i, j) && !IsFilled(i, j + 1))
                    {
                        i++;
                    }

                    int z = (j + 1) * _baseSize;
                    polygonBuilders.Add(CreateMesh(i * _baseSize, z, start * _baseSize, z, true));
                }
            }
        }

        private bool IsFilled(int x, int y)
        {
            return _gridBoard.Grid[x, y] != NodeType.Empty;
        }

        private void AddFloorAndCeilingSpans(List<PolygonBuilder> polygonBuilders)
        {
            for (int j = 0; j < _gridBoard.SizeY; j++)
            {
                var i = 0;

                while (i < _gridBoard.SizeX)
                {
                    if (_gridBoard.Grid[i, j] == NodeType.Empty)
                    {
                        i++;
                        continue;
                    }

                    var start = i;
                    while (i < _gridBoard.SizeX && _gridBoard.Grid[i, j] != NodeType.Empty)
                    {
                        i++;
                    }

                    int startx = start * _baseSize;
                    int endx = i * _baseSize;
                    int starty = j * _baseSize;
                    int endy = (j + 1) * _baseSize;

                    polygonBuilders.Add(CreateFloorMesh(startx, starty, endx, endy));
                    polygonBuilders.Add(CreateCeilingMesh(startx, starty, endx, endy));
                }
            }
        }

        public PolygonBuilder CreateFloorMesh(int startx, int starty, int endx, int endy)
        {
            Model[] model = new Model[6];
            Vector3[] vectors = new Vector3[4];
            var textureRepeatX = (endx - startx) / (float)_baseSize;
            var textureRepeatY = (endy - starty) / (float)_baseSize;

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

            normal = -Vector3.Normalize(normal);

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
            model[1].tx = textureRepeatX;
            model[1].ty = 0.0f;

            model[2].VertexIndex = _globalVertexList.GetIndexOfVector(vectors[faceIndex[2]]);
            model[2].nx = normal.X;
            model[2].ny = normal.Y;
            model[2].nz = normal.Z;
            model[2].tx = textureRepeatX;
            model[2].ty = textureRepeatY;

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
            model[4].tx = textureRepeatX;
            model[4].ty = textureRepeatY;

            model[5].VertexIndex = _globalVertexList.GetIndexOfVector(vectors[faceIndex[5]]);
            model[5].nx = normal.X;
            model[5].ny = normal.Y;
            model[5].nz = normal.Z;
            model[5].tx = 0.0f;
            model[5].ty = textureRepeatY;

            var meshBuilder = new PolygonBuilder(_device, _lightShader, _bufferFactory);
            return meshBuilder
                            .New()
                            .SetModel(model)
                            .SetScaling(1, 1, 1)
                            .WithTransformToWorld()
                            .SetTextureIndex(_floorTextureIndex)
                            .SetType(PolygonType.Floor);
                            
        }

        public PolygonBuilder CreateCeilingMesh(int startx, int starty, int endx, int endy)
        {
            Model[] model = new Model[6];
            Vector3[] vectors = new Vector3[4];
            var textureRepeatX = (endx - startx) / (float)_baseSize;
            var textureRepeatY = (endy - starty) / (float)_baseSize;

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
                _globalVertexList.AddVectorToList(vector);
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
            model[1].tx = textureRepeatX;
            model[1].ty = 0.0f;

            model[2].VertexIndex = _globalVertexList.GetIndexOfVector(vectors[faceIndex[2]]);
            model[2].nx = normal.X;
            model[2].ny = normal.Y;
            model[2].nz = normal.Z;
            model[2].tx = textureRepeatX;
            model[2].ty = textureRepeatY;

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
            model[4].tx = textureRepeatX;
            model[4].ty = textureRepeatY;

            model[5].VertexIndex = _globalVertexList.GetIndexOfVector(vectors[faceIndex[5]]);
            model[5].nx = normal.X;
            model[5].ny = normal.Y;
            model[5].nz = normal.Z;
            model[5].tx = 0.0f;
            model[5].ty = textureRepeatY;

            var meshBuilder = new PolygonBuilder(_device, _lightShader, _bufferFactory);
            return meshBuilder
                            .New()
                            .SetModel(model)
                            .SetScaling(1, 1, 1)
                            .WithTransformToWorld()
                            .SetTextureIndex(_ceilingTextureIndex)
                            .SetType(PolygonType.Ceiling);
        }

        public PolygonBuilder CreateMesh(int startx, int starty, int endx, int endy, bool invertNormals)
        {
            Model[] model = new Model[6];
            Vector3[] vectors = new Vector3[4];
            var textureRepeatX = Math.Max(Math.Abs(endx - startx), Math.Abs(endy - starty)) / (float)_baseSize;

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
            model[1].tx = textureRepeatX;
            model[1].ty = 0.0f;

            model[2].VertexIndex = _globalVertexList.GetIndexOfVector(vectors[faceIndex[2]]);
            model[2].nx = normal.X;
            model[2].ny = normal.Y;
            model[2].nz = normal.Z;
            model[2].tx = textureRepeatX;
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
            model[4].tx = textureRepeatX;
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
                            .SetTextureIndex(_wallTextureIndex)
                            .SetType(PolygonType.Wall);
        }


    }
}
