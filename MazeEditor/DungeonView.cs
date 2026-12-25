using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace MazeEditor
{
    public class DungeonView
    {
        private Dungeon _dungeon;

        private Canvas _canvas;

        public Brush RoomBrush { get; set; }

        public Brush CorridorBrush { get; set; }

        public Brush PlayerStartBrush { get; set; }

        public Brush ItemLocationBrush { get; set; }

        public Brush LightBrush { get; set; }

        private int _gridSize = 8;

        public DungeonView(Dungeon dungeon, Canvas canvas)
        {
            _dungeon = dungeon;
            _canvas = canvas;
            RoomBrush = CreateFrozenBrush(100, 0, 0);
            CorridorBrush = CreateFrozenBrush(0, 0, 100);
            PlayerStartBrush = CreateFrozenBrush(0, 100, 0);
            ItemLocationBrush = CreateFrozenBrush(100, 100, 0);
            LightBrush = CreateFrozenBrush(190, 190, 60);
        }

        private static Brush CreateFrozenBrush(byte red, byte green, byte blue)
        {
            var brush = new SolidColorBrush(Color.FromRgb(red, green, blue));
            brush.Freeze();
            return brush;
        }

        public void DrawCanvas()
        {
            _canvas.Children.Clear();

            for (int j = 0; j < _dungeon.GridBoard.SizeY; j++)
            {
                var i = 0;

                while (i < _dungeon.GridBoard.SizeX)
                {
                    var nodeType = _dungeon.GridBoard.Grid[i, j];
                    if (nodeType == NodeType.Empty)
                    {
                        i++;
                        continue;
                    }

                    var startX = i;
                    while (i < _dungeon.GridBoard.SizeX && _dungeon.GridBoard.Grid[i, j] == nodeType)
                    {
                        i++;
                    }

                    Rectangle _rectangle = new Rectangle()
                    {
                        Width = (i - startX) * _gridSize,
                        Height = _gridSize
                    };
                    
                    switch (nodeType)
                    {
                        case NodeType.Corridor:
                            _rectangle.Fill = CorridorBrush;
                            break;
                        case NodeType.Room:
                            _rectangle.Fill = RoomBrush;
                            break;
                        case NodeType.Item:
                            _rectangle.Fill = ItemLocationBrush;
                            break;
                        case NodeType.PlayerStart:
                            _rectangle.Fill = PlayerStartBrush;
                            break;
                        case NodeType.Light:
                            _rectangle.Fill = LightBrush;
                            break;
                        default:
                            break;
                    }

                    _canvas.Children.Add(_rectangle);

                    Canvas.SetLeft(_rectangle, (startX * _gridSize) + 1);
                    Canvas.SetTop(_rectangle, (j * _gridSize) + 1);
                }
            }
        }
    }
}
