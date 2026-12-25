using DungeonHack.Engine;
using SharpDX.Direct2D1;
using SharpDX.DXGI;
using SharpDX.Mathematics.Interop;
using System;
using System.Collections.Generic;
using System.Windows.Forms;
using FunAndGamesWithSharpDX.Engine;

namespace Conway
{
    public class ConwayEngine : Engine2D
    {
        private RenderTarget _renderTarget;

        private SharpDX.Direct2D1.Device _device;

        private SharpDX.Direct2D1.DeviceContext _deviceContext;

        private Bitmap1 _target;
        private SolidColorBrush _redBrush;
        private Surface _surface;

        private BitmapProperties1 _bitmapProperties1;

        private Cell[,] _cellMap;
        private List<Cell> _currentCells;
        private List<Cell> _nextCells;
        private List<Cell> _drawCells;
        private HashSet<Cell> _candidateCells;

        private int Width = 2000;
        private int Height = 2000;

        private int DrawWindowStartX = 0;
        private int DrawWindowEndX = 1000;
        private int DrawWindowStartY = 0;
        private int DrawWindowEndY = 1000;

        private float ZoomFactor = 1;

        private long _generation;
        private float _lastGenerationTime;
        private float _totalGenerationTime;

        private bool _paused = false;

        private MoveState CurrentMoveState { get; set; }

        private void ZoomIn()
        {
            var oldZoomWidth = DrawWindowEndX - DrawWindowStartX;
            var zoomWidth = (int)(Width / ZoomFactor);

            var zoomDifference = (oldZoomWidth - zoomWidth) / 2;

            DrawWindowStartX -= zoomDifference;
            DrawWindowEndX += zoomDifference;

            var oldZoomWidthY = DrawWindowEndY - DrawWindowStartY;
            var zoomWidthY = (int)(Height / ZoomFactor);

            var zoomDifferenceY = (oldZoomWidthY - zoomWidthY) / 2;
            DrawWindowStartY -= zoomDifferenceY;
            DrawWindowEndY += zoomDifferenceY;

            //if (DrawWindowStartY < 0)
            //{
            //    DrawWindowStartY = 0;
            //}

            //if (DrawWindowStartX < 0)
            //{
            //    DrawWindowStartX = 0;
            //}

            //if (DrawWindowEndX >= Width)
            //{
            //    DrawWindowEndX = Width;
            //}

            //if (DrawWindowEndY >= Height)
            //{
            //    DrawWindowEndY = Height;
            //}
        }

        private void ZoomOut()
        {
            var oldZoomWidth = DrawWindowEndX - DrawWindowStartX;
            var zoomWidth = (int)(Width / ZoomFactor);

            var zoomDifference = (oldZoomWidth + zoomWidth) / 2;

            DrawWindowStartX -= zoomDifference;
            DrawWindowEndX += zoomDifference;

            var oldZoomWidthY = DrawWindowEndY - DrawWindowStartY;
            var zoomWidthY = (int)(Height / ZoomFactor);

            var zoomDifferenceY = (oldZoomWidthY + zoomWidthY) / 2;
            DrawWindowStartY -= zoomDifferenceY;
            DrawWindowEndY += zoomDifferenceY;

            //if (DrawWindowStartY < 0)
            //{
            //    DrawWindowStartY = 0;
            //}

            //if (DrawWindowStartX < 0)
            //{
            //    DrawWindowStartX = 0;
            //}

            //if (DrawWindowEndX >= Width)
            //{
            //    DrawWindowEndX = Width;
            //}

            //if (DrawWindowEndY >= Height)
            //{
            //    DrawWindowEndY = Height;
            //}
        }

        public void Setup()
        {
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

            _redBrush = new SolidColorBrush(_deviceContext, new SharpDX.Mathematics.Interop.RawColor4(10, 0, 0, 10));

            _cellMap = new Cell[Width, Height];
            _currentCells = new List<Cell>();
            _nextCells = new List<Cell>();
            _drawCells = new List<Cell>();
            _candidateCells = new HashSet<Cell>();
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
            _deviceContext.Target = _target;
            _deviceContext.BeginDraw();
            _deviceContext.Clear(new RawColor4(0, 0, 0, 0));

            foreach(var cell in _drawCells)
            {
                _deviceContext.FillRectangle(new RawRectangleF(
                    (cell.X - DrawWindowStartX) * ZoomFactor, 
                    (cell.Y - DrawWindowStartY) * ZoomFactor, 
                    (cell.X - DrawWindowStartX + 1) * ZoomFactor, 
                    (cell.Y - DrawWindowStartY + 1) * ZoomFactor), 
                    _redBrush);
            }

            _deviceContext.EndDraw();
        }


        public override void InitializeScene()
        {
            InitializeCellMap(_cellMap, Width, Height);
        }

        public override void PreRenderScene()
        {
        }

        public override void UpdateScene()
        {
            _stopwatch.Restart();
            UpdateCellMap(_cellMap, Width, Height, _paused);
            _lastGenerationTime = _stopwatch.ElapsedMilliseconds;
            _totalGenerationTime += _lastGenerationTime;
            _stopwatch.Stop();
        }

        protected override void DisplayConsoleInformation()
        {
            if ((Timer.TotalTime() - _timeElapsedForDisplay) >= 1.0f)
            {
                _timeElapsedForDisplay += 1.00f; //0.25 quarter of a second, 1.0 = second

                var averageGenerationTime = _generation == 0 ? 0 : _totalGenerationTime / _generation;
                var generationsPerSecond = _totalGenerationTime == 0 ? 0 : (_generation / _totalGenerationTime) * 1000;

                Form.Text = $"Generation : {_generation}  - Average Generation Time : {averageGenerationTime} - Last Generation Time - {_lastGenerationTime} - Generations per second - {generationsPerSecond} - Change list size - {_nextCells.Count} - Draw list size - {_drawCells.Count} - Grid Width - {Width} - Grid Height - {Height} - Total number of cells - {Width * Height}";

            }
            _console.Draw();
        }

        private void InitializeCellMap(Cell[,] cellMap, int Width, int Height)
        {
            var random = new Random(DateTime.Now.Millisecond);

            for (int i = 0; i < Width; i++)
            {
                for (int j = 0; j < Height; j++)
                {
                    cellMap[i, j] = new Cell() { X = i, Y = j };
                }
            }

            for (int i = 0; i < 155000; i++)
            {
                int x = random.Next(0, Width);
                int y = random.Next(0, Height);

                var cell = cellMap[x, y];
                if (cell.Alive == 1)
                    continue;

                cell.Alive = 1;
                cell.GenerationsAlive = 1;
                _currentCells.Add(cell);
            }

            for (int i = 0; i < Width; i++)
            {
                for (int j = 0; j < Height; j++)
                {
                    cellMap[i, j].UpdateNeighbourCount(cellMap, Width, Height);
                }
            }
        }


        private void UpdateCellMap(Cell[,] cellMap, int Width, int Height, bool paused)
        {
            if (paused)
            {
                return;
            }

            _generation++;

            _candidateCells.Clear();
            _nextCells.Clear();
            _drawCells.Clear();

            foreach (var cell in _currentCells)
            {
                AddCandidateCells(cellMap, cell, Width, Height);
            }

            foreach (var cell in _candidateCells)
            {
                cell.NeighbourCount = CountAliveNeighbours(cellMap, cell, Width, Height);

                var aliveNext = cell.Alive == 1
                    ? cell.NeighbourCount == 2 || cell.NeighbourCount == 3
                    : cell.NeighbourCount == 3;

                if (!aliveNext)
                {
                    if (cell.Alive == 1)
                        cell.GenerationsAlive = 0;

                    continue;
                }

                if (cell.Alive == 1)
                    cell.GenerationsAlive++;
                else
                    cell.GenerationsAlive = 1;

                _nextCells.Add(cell);

                if (IsVisible(cell))
                    _drawCells.Add(cell);
            }

            foreach (var cell in _currentCells)
            {
                cell.Alive = 0;
            }

            foreach (var cell in _nextCells)
            {
                cell.Alive = 1;
            }

            var previousCells = _currentCells;
            _currentCells = _nextCells;
            _nextCells = previousCells;
            _nextCells.Clear();

            if (CurrentMoveState.MoveBackward)// && DrawWindowEndY <= Height)
            {
                DrawWindowStartY += 5;
                DrawWindowEndY += 5;
            }
            if (CurrentMoveState.MoveForward)// && DrawWindowEndY >= 0)
            {
                DrawWindowStartY -= 5;
                DrawWindowEndY -= 5;
            }
            if (CurrentMoveState.MoveLeft)// && DrawWindowStartX >= 0)
            {
                DrawWindowStartX -= 5;
                DrawWindowEndX -= 5;
            }
            if (CurrentMoveState.MoveRight)// && DrawWindowEndX <= Width)
            {
                DrawWindowStartX += 5;
                DrawWindowEndX += 5;
            }

        }

        private void AddCandidateCells(Cell[,] cellMap, Cell cell, int Width, int Height)
        {
            for (var offsetX = -1; offsetX <= 1; offsetX++)
            {
                for (var offsetY = -1; offsetY <= 1; offsetY++)
                {
                    var x = (cell.X + offsetX + Width) % Width;
                    var y = (cell.Y + offsetY + Height) % Height;
                    _candidateCells.Add(cellMap[x, y]);
                }
            }
        }

        private int CountAliveNeighbours(Cell[,] cellMap, Cell cell, int Width, int Height)
        {
            var count = 0;

            for (var offsetX = -1; offsetX <= 1; offsetX++)
            {
                for (var offsetY = -1; offsetY <= 1; offsetY++)
                {
                    if (offsetX == 0 && offsetY == 0)
                        continue;

                    var x = (cell.X + offsetX + Width) % Width;
                    var y = (cell.Y + offsetY + Height) % Height;
                    count += cellMap[x, y].Alive;
                }
            }

            return count;
        }

        private bool IsVisible(Cell cell)
        {
            return cell.X >= DrawWindowStartX && cell.X <= DrawWindowEndX &&
                   cell.Y >= DrawWindowStartY && cell.Y <= DrawWindowEndY;
        }


        protected void KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Up:
                    CurrentMoveState.MoveForward = true;
                    break;
                case Keys.Down:
                    CurrentMoveState.MoveBackward = true;
                    break;
                case Keys.Left:
                    CurrentMoveState.MoveLeft = true;
                    break;
                case Keys.Right:
                    CurrentMoveState.MoveRight = true;
                    break;
                case Keys.A:
                    ZoomFactor = Math.Min(10.0f, ZoomFactor + 0.1f);
                    //ZoomIn();
                    //DrawWindowEndX += (int)(Width * ZoomFactor);
                    //DrawWindowEndY += (int)(Height * ZoomFactor);
                    //ResizeWindow();
                    break;
                case Keys.Z:
                    ZoomFactor = Math.Max(0.1f, ZoomFactor - 0.1f);
                   // ZoomOut();
                    //DrawWindowEndX -= (int)(Width * ZoomFactor);
                    //DrawWindowEndY -= (int)(Height * ZoomFactor);

                    //ResizeWindow();
                    break;
                case Keys.Space:
                    _paused = !_paused;
                    break;
                case Keys.S:
                    UpdateCellMap(_cellMap, Width, Height, false);
                    break;
            }
        }

        protected void KeyUp(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Up:
                    CurrentMoveState.MoveForward = false;
                    break;
                case Keys.Down:
                    CurrentMoveState.MoveBackward = false;
                    break;
                case Keys.Left:
                    CurrentMoveState.MoveLeft = false;
                    break;
                case Keys.Right:
                    CurrentMoveState.MoveRight = false;
                    break;
            }
        }
    }
}
