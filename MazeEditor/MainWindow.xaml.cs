using DungeonHack;
using DungeonHack.Builders;
using DungeonHack.DirectX;
using DungeonHack.OcTree;
using DungeonHack.QuadTree;
using FunAndGamesWithSharpDX.Engine;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace MazeEditor
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private List<MyRectangle> _rectangles = new List<MyRectangle>();
        private int MaxAttempts = 500;
        private Dungeon _dungeon;
        private MazeRunner _mazeRunner;

        private int MaxMazeWidth => (int)maxMazeWidthSlider.Value;
        private int MaxMazeHeight => (int)maxMazeHeightSlider.Value;
        private int MaxRoomSize => (int)maxRoomSizeSlider.Value;
        private int MinRoomSize => (int)minRoomSizeSlider.Value;
        private bool OverlappingRoomsAllowed => OverlappingRoomsChkBox.IsChecked ?? false;
        private int NumberOfRooms => (int) numberOfRoomsSlider.Value;
        private SelectionMethodType SelectionMethod => GetSelectionMethodTypeFromListBox();

        public MainWindow()
        {
            InitializeComponent();
            Closed += MainWindow_Closed;
        }

        private bool EnsureMazeRunnerInitialized()
        {
            if (_mazeRunner != null)
            {
                return true;
            }

            try
            {
                _mazeRunner = new MazeRunner(new Camera() { Height = 8.0f, RestrictMovementPlaneXZ = true });
                _mazeRunner.Initialize();

                return true;
            }
            catch (Exception ex)
            {
                _mazeRunner?.Dispose();
                _mazeRunner = null;
                MessageBox.Show(this, ex.ToString(), "Unable to initialize dungeon runner", MessageBoxButton.OK, MessageBoxImage.Error);

                return false;
            }
        }

        private bool EnsureDungeonCreated()
        {
            if (_dungeon != null)
            {
                return true;
            }

            MessageBox.Show(this, "Create a maze before entering the dungeon.", "Maze required", MessageBoxButton.OK, MessageBoxImage.Information);

            return false;
        }

        private void MainWindow_Closed(object sender, EventArgs e)
        {
            _mazeRunner?.Dispose();
            _mazeRunner = null;
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            _dungeon = new Dungeon(MaxMazeWidth, MaxMazeHeight);
            var dungeonView = new DungeonView(_dungeon, canvas);
            Random randomizer = new Random(DungeonHack.Engine.ConfigManager.BenchmarkSeed ?? (int)DateTime.UtcNow.Ticks);
            canvas.Children.Clear();
            _rectangles.Clear();

            for (int i = 0; i < NumberOfRooms; i++)
            {
                bool done = false;
                int attempts = 0;
                while (!done && (attempts < MaxAttempts))
                {
                    attempts++;
                    MyRectangle rectangle = new MyRectangle()
                    {
                        Height = randomizer.Next(MinRoomSize, MaxRoomSize),
                        Width = randomizer.Next(MinRoomSize, MaxRoomSize)
                    };

                    rectangle.PositionX = randomizer.Next(0, MaxMazeWidth - (int)rectangle.Width);
                    rectangle.PositionY = randomizer.Next(0, MaxMazeHeight - (int)rectangle.Height);

                    if (_rectangles.Exists(x => x.Overlaps(rectangle)) && (!OverlappingRoomsAllowed))
                    {
                        continue;
                    }

                    _dungeon.SetRoom(rectangle.PositionX, rectangle.PositionY, (int)rectangle.Width, (int)rectangle.Height);

                    _rectangles.Add(rectangle);
                   
                    done = true;
                }
            }

            CorridorCreator corridorCreator = new CorridorCreator(_dungeon);

            corridorCreator.GrowingTree(false, SelectionMethod);

            corridorCreator.SetItemLocation();
            corridorCreator.SetLights(100);
            corridorCreator.SetPlayerStartRandomLocation();

            dungeonView.DrawCanvas();

        }

        private SelectionMethodType GetSelectionMethodTypeFromListBox()
        {
            string content = string.Empty;

            foreach (var item in selectionMethodListBox.Items)
            {
                var radioButton = item as RadioButton;

                if (radioButton.IsChecked ?? false)
                {
                    content = radioButton.Content as string;
                }
            }

            switch (content)
            {
                case "Latest":
                    return SelectionMethodType.Newest;
                case "Oldest":
                    return SelectionMethodType.Oldest;
                case "Random":
                    return SelectionMethodType.Random;
                default:
                    return SelectionMethodType.Newest;

            }
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            if (!EnsureDungeonCreated() || !EnsureMazeRunnerInitialized())
            {
                return;
            }

            BufferFactory bufferFactory = new BufferFactory(_mazeRunner.Device);
            GlobalVertexList globalVertexList = new GlobalVertexList();
            GridPolygonBuilder builder = new GridPolygonBuilder(_dungeon.GridBoard, 
                _mazeRunner.Device, _mazeRunner.Shader, bufferFactory, globalVertexList);
            var meshList = builder.GeneratePolygons();

            _mazeRunner.Meshes = meshList;

            var ocTreeBuilder = new OcTreeBuilder(_mazeRunner.Device);
            var ocTreeNode = ocTreeBuilder.BuildTree(_mazeRunner.Meshes);
            _mazeRunner.OcTreeNode = ocTreeNode;
            _mazeRunner.OcTreeLeafNodes = ocTreeBuilder.LeafNodeList;
            
            _mazeRunner.Dungeon = _dungeon;
            _mazeRunner.InitializeScene();

            _mazeRunner.Start();
            _mazeRunner.Run();
        }

        private void btnQuadTree_Click(object sender, RoutedEventArgs e)
        {
            if (!EnsureDungeonCreated() || !EnsureMazeRunnerInitialized())
            {
                return;
            }

            BufferFactory bufferFactory = new BufferFactory(_mazeRunner.Device);
            GlobalVertexList globalVertexList = new GlobalVertexList();
            GridPolygonBuilder builder = new GridPolygonBuilder(_dungeon.GridBoard, 
                _mazeRunner.Device, _mazeRunner.Shader, bufferFactory, globalVertexList);
            var meshList = builder.GeneratePolygons();

            _mazeRunner.Meshes = meshList;

            var quadTreeBuilder = new QuadTreeBuilder(_mazeRunner.Device);
            var root = quadTreeBuilder.BuildTree(_mazeRunner.Meshes);
            Stack<QuadTreeNode> nodeStack = new Stack<QuadTreeNode>();

            nodeStack.Push(root);
            QuadTreeNode node;

            while (nodeStack.Count > 0)
            {
                node = nodeStack.Pop();

                MyRectangle rectangle = new MyRectangle()
                {
                    PositionX = (int)(node.BoundingBox.BoundingBox.Minimum.X / 8),
                    PositionY = (int)(node.BoundingBox.BoundingBox.Minimum.Z / 8),
                    Height = (node.BoundingBox.BoundingBox.Maximum - node.BoundingBox.BoundingBox.Minimum).Z /8,
                    Width = (node.BoundingBox.BoundingBox.Maximum - node.BoundingBox.BoundingBox.Minimum).X /8
                };

                rectangle.ChangeFill(null);
                rectangle.ChangeStroke(new SolidColorBrush(Color.FromRgb(0, 100, 0)));

                rectangle.AddRectangleToCanvas(canvas);

                //MessageBox.Show("ok");

                if (!node.IsLeaf)
                {
                    if (node.Octant1 != null)
                    {
                        nodeStack.Push(node.Octant1);
                    }
                    if (node.Octant2 != null)
                    {
                        nodeStack.Push(node.Octant2);
                    }
                    if (node.Octant3 != null)
                    {
                        nodeStack.Push(node.Octant3);
                    }
                    if (node.Octant4 != null)
                    {
                        nodeStack.Push(node.Octant4);
                    }
                }
            }
        }
    }
}
