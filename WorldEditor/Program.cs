using DungeonHack;
using DungeonHack.DirectX;
using DungeonHack.OcTree;
using FunAndGamesWithSharpDX.Engine;
using MazeEditor;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WorldEditor
{
    static class Program
    {
        private static TerrainRunner _terrainRunner;

        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            _terrainRunner = new TerrainRunner(new FlyCamera() { Height = 120.0f, RestrictMovementPlaneXZ = false });
            _terrainRunner.Initialize();

            BufferFactory bufferFactory = new BufferFactory(_terrainRunner.Device);
            GlobalVertexList globalVertexList = new GlobalVertexList();
            TerrainBuilder builder = new TerrainBuilder(_terrainRunner.Device, _terrainRunner.Shader, bufferFactory, globalVertexList);
            var meshList = builder.GeneratePolygons(@"C:\Users\johan\Desktop\Tutorial 2_ Height Maps_files\pic0111.gif");

            _terrainRunner.Meshes = meshList.ToList();

            var ocTreeBuilder = new OcTreeBuilder(_terrainRunner.Device);
            var ocTreeNode = ocTreeBuilder.BuildTree(_terrainRunner.Meshes);
            _terrainRunner.OcTreeNode = ocTreeNode;
            _terrainRunner.OcTreeLeafNodes = ocTreeBuilder.LeafNodeList;

            _terrainRunner.InitializeScene();

            _terrainRunner.Start();
            _terrainRunner.Run();
        }
    }
}
