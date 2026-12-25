using DungeonHack;
using DungeonHack.DirectX;
using DungeonHack.OcTree;
using FunAndGamesWithSharpDX.Engine;
using MazeEditor;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace WorldEditor
{
    public partial class WorldEditor : Form
    {
        private static TerrainRunner _terrainRunner;

        public WorldEditor()
        {
            InitializeComponent();
        }

        private void lstViewTerrainMaps_SelectedIndexChanged(object sender, EventArgs e)
        {
            var imageList = (ListView)sender;

            if (imageList == null)
            {
                return;
            }

        }

        private void btnGo_Click(object sender, EventArgs e)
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
