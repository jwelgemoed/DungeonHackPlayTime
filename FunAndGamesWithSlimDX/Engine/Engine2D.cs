using System.Diagnostics;
using System;
using System.Windows.Forms;
using DungeonHack.DirectX;
using DungeonHack.OcclusionCulling;
using DungeonHack.Sound;
using FunAndGamesWithSharpDX.DirectX;
using FunAndGamesWithSharpDX.Engine;
using FunAndGamesWithSharpDX.Entities;
using SharpDX;
using SharpDX.Direct3D11;
using SharpDX.DirectWrite;
using SharpDX.DXGI;
using SharpDX.Windows;

namespace DungeonHack.Engine
{
    /// <summary>
    /// Engine class : main class responsible for doing all engine related work
    /// </summary>
    public abstract class Engine2D : IDisposable
    {
        protected RenderForm Form = new RenderForm();
        protected Renderer Renderer = new Renderer();
        protected Renderer2D Renderer2D = new Renderer2D();
        protected InteractiveEngine InteractiveEngine = new InteractiveEngine();
        protected LightShader Shader;
        protected readonly GameTimer Timer = new GameTimer();
        protected ICamera Camera;
        protected SoundManager SoundManager;
        private bool _hasInitialized = false;
        protected int MouseSensitivity;
        protected FunAndGamesWithSharpDX.Entities.Console _console;
        protected Frustrum _frustrum;
        protected int _meshRenderedCount = 0;

        static private int _frameCount = 0;
        static private float _timeElapsedForStats = 0.0f;
        static protected float _timeElapsedForDisplay = 0.0f;

        protected Stopwatch _stopwatch = new Stopwatch();

        public event MouseEventHandler OnMouseUp;

        public event MouseEventHandler OnMouseDown;

        public event MouseEventHandler OnMouseMove;

        public event KeyEventHandler OnKeyDown;

        private Sprite sprite;

        public struct FrameRateStats
        {
            public float FramesPerSecond;
            public float FrameTime;
        }

        private FrameRateStats _frameRateStats = new FrameRateStats();

        public void HandleOptionsKeyPress(object sender, KeyEventArgs e)
        {
            if (ApplicationStateEngine.CurrentState != ApplicationStateEnum.Normal)
                return;

            if (e.KeyCode == Keys.Escape)
                ApplicationStateEngine.CurrentState = ApplicationStateEnum.Shutdown;

            if (e.KeyCode == Keys.F1)
                ApplicationStateEngine.CurrentState = ApplicationStateEnum.OpenSettings;
        }

        public void Initialize(int width = 2000, int height = 2000)
        {
            Form.StartPosition = FormStartPosition.CenterScreen;
            Form.KeyDown += HandleOptionsKeyPress;
            Form.KeyDown += OnKeyDown;

            Form.MouseMove += OnMouseMove;
            Form.MouseDown += OnMouseDown;
            Form.MouseUp += OnMouseUp;

            if (!ConfigManager.FullScreen)
            {
                Form.Width = ConfigManager.ScreenWidth;
                Form.Height = ConfigManager.ScreenHeight;
                Form.StartPosition = FormStartPosition.CenterScreen;
            }

            MouseSensitivity = ConfigManager.MouseSensitivity;
            Renderer.ScreenNear = ConfigManager.ScreenNear;
            Renderer.ScreenFar = ConfigManager.ScreenFar;
            Renderer.Width = width; //ConfigManager.ScreenWidth;
            Renderer.Height = height;// ConfigManager.ScreenHeight;
            Renderer.Use4XMSAA = ConfigManager.Use4XMSAA;
            Renderer.FullScreen = ConfigManager.FullScreen;
            Renderer.Initialize(Form.Handle, 16);

            Renderer2D.Initialize(Renderer);

            InteractiveEngine.Initialize(Renderer);

            _frustrum = new Frustrum();

            Shader = new LightShader(Renderer);
            Shader.Initialize();

            SpriteRenderer.Initialize(Renderer.Device);
            FontRenderer.Initialize(Renderer.Device, "Arial", FontWeight.Normal, FontStyle.Normal, FontStretch.Normal, 12);

            _console = new FunAndGamesWithSharpDX.Entities.Console(null, new Vector2(Form.Width - 300, -250),
                new Vector2(400, 400), 100, Colors.White, Renderer2D);

            ApplicationStateEngine.CurrentState = ApplicationStateEnum.Normal;
            _hasInitialized = true;

            sprite = new Sprite(Renderer.Device, "crate2_diffuse.png", 0, 0, 100, 100);

            SoundManager = new SoundManager();
            //SoundManager.Initialize(Form.Handle);
        }

        public virtual void Run()
        {
            if (!_hasInitialized)
                Initialize();

            InitializeScene();

            Timer.Start();

            //SoundManager.PlayAmbient();

            RenderLoop.Run(Form, MainLoop);

            Timer.Stop();

            Shutdown();
        }

        private void MainLoop()
        {
            switch (ApplicationStateEngine.CurrentState)
            {
                case ApplicationStateEnum.Shutdown:
                    Form.Close();
                    return;

                case ApplicationStateEnum.Normal:
                    Timer.Tick();
                    _frameCount++;
                    _frameRateStats = CalculateFrameRateStats();

                    UpdateScene();

                    if (ConfigManager.OcclussionCulling)
                    {
                        PreRenderScene();
                    }

                    Renderer.ImmediateContext.ClearRenderTargetView(Renderer.RenderTarget, Colors.Black);
                    Renderer.ImmediateContext.ClearDepthStencilView(Renderer.DepthStencilView, DepthStencilClearFlags.Depth, 1.0f, 0);

                    _stopwatch.Restart();

                    DrawScene();

                    DisplayConsoleInformation();
                    Renderer.SwapChain.Present(ConfigManager.VSync, PresentFlags.None);

                    _stopwatch.Stop();

                    break;

                case ApplicationStateEnum.Interactive:
                    Timer.Tick();
                    break;
            }
        }

        private void ShowMouseCursor()
        {
            Cursor.Show();
        }

        public abstract void PreRenderScene();

        /// <summary>
        /// Override point to render at.
        /// </summary>
        public abstract void DrawScene();

        /// <summary>
        /// Extension point : Provide custom update method that updates the scene.
        /// </summary>
        public abstract void UpdateScene();

        /// <summary>
        /// Extension point : Provide custom initialize method that initializes the scene.
        /// </summary>
        public abstract void InitializeScene();

        /// <summary>
        /// Start the engine's timer.
        /// </summary>
        public void StartGameTimer()
        {
            Timer.Start();
        }

        /// <summary>
        /// Stops the engine's timer.
        /// </summary>
        public void StopGameTimer()
        {
            Timer.Stop();
        }

        public FrameRateStats CalculateFrameRateStats()
        {
            if ((Timer.TotalTime() - _timeElapsedForStats) >= 1.0f)
            {
                _frameRateStats.FramesPerSecond = _frameCount;
                _frameRateStats.FrameTime = 1000.0f / _frameCount;

                _frameCount = 0;
                _timeElapsedForStats += 1.0f;

                //_console.WriteLine(string.Format("Camera Position: X: {0}, Y: {0}, Z: {0}", cameraPosition.X, cameraPosition.Y, cameraPosition.Z));
            }

            return _frameRateStats;
        }

        protected virtual void DisplayConsoleInformation()
        {
            if ((Timer.TotalTime() - _timeElapsedForDisplay) >= 1.0f)
            {
                _timeElapsedForDisplay += 1.00f; //0.25 quarter of a second, 1.0 = second

                Form.Text = $"FPS : {_frameRateStats.FramesPerSecond} Game Time : {(int)Timer.TotalTime()}";

            }
            _console.Draw();
        }

        public virtual void Shutdown()
        {
            Dispose();
        }

        public void Dispose()
        {
            Dispose(true);
            System.GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (!disposing)
            {
                return;
            }

            SpriteRenderer.Dispose();
            Renderer?.Dispose();
            Shader?.Dispose();
        }
    }
}