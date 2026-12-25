using FunAndGamesWithSharpDX.DirectX;
using SharpDX.Direct3D11;
using SharpDX.Multimedia;
using System;
using System.Collections.Generic;
using System.Windows.Forms;
using DungeonHack.Engine;
using SharpDX;
using Point = System.Drawing.Point;
using DungeonHack.OcclusionCulling;
using FunAndGamesWithSharpDX.Entities;

namespace FunAndGamesWithSharpDX.Engine
{
    public abstract class CameraEngine : DungeonHack.Engine.Engine
    {
        private const float MouseLookSensitivity = 0.02f;
        private bool _ignoreNextMouseMove;
        private bool _disposed;
        private int currentTechId = 0;

        public CameraEngine(ICamera camera)
        {
            Camera = camera;

            Form.KeyDown += KeyDown;
            Form.KeyUp += KeyUp;
            Form.MouseMove += MoveMouse;
            Form.MouseDown += MoveMouseInteractive;

            ConfigManager.FieldOfView = 4.0f;
        }

        public void Start()
        {
            Cursor.Hide();
        }

        protected override void Dispose(bool disposing)
        {
            if (_disposed)
            {
                return;
            }

            if (!disposing)
            {
                return;
            }

            Form.KeyUp -= KeyUp;
            Form.KeyDown -= KeyDown;
            Form.MouseMove -= MoveMouse;
            Form.MouseDown -= MoveMouseInteractive;
            Cursor.Show();

            _disposed = true;
            base.Dispose(disposing);
        }

        protected void KeyDown(object sender, KeyEventArgs e)
        {
            if (HandleMovementKeyDown(e.KeyCode))
            {
                return;
            }

            HandleDebugKeyDown(e.KeyCode);
        }

        private bool HandleMovementKeyDown(Keys keyCode)
        {
            switch (keyCode)
            {
                case Keys.W:
                    Camera.CurrentMoveState.MoveForward = true;
                    return true;
                case Keys.S:
                    Camera.CurrentMoveState.MoveBackward = true;
                    return true;
                case Keys.Left:
                case Keys.A:
                    Camera.CurrentMoveState.MoveLeft = true;
                    return true;
                case Keys.Right:
                case Keys.D:
                    Camera.CurrentMoveState.MoveRight = true;
                    return true;
                case Keys.Q:
                    Camera.CurrentMoveState.MoveUp = true;
                    return true;
                case Keys.Z:
                    Camera.CurrentMoveState.MoveDown = true;
                    return true;
                default:
                    return false;
            }
        }

        private void HandleDebugKeyDown(Keys keyCode)
        {
            switch (keyCode)
            {
                case Keys.Up:
                    ConfigManager.FieldOfView -= 0.25f;
                    break;
                case Keys.Down:
                    ConfigManager.FieldOfView += 0.25f;
                    break;
                case Keys.Add:
                    Camera.Speed += 0.05f;
                    _console.WriteLine($"Speed: { Camera.Speed }");
                    break;
                case Keys.Subtract:
                    Camera.Speed -= 0.05f;
                    _console.WriteLine($"Speed: { Camera.Speed }");
                    break;
                case Keys.R:
                    Camera.ResetCamera();
                    break;
                case Keys.F:
                    ConfigManager.SpotlightOn = !ConfigManager.SpotlightOn;
                    break;
                case Keys.CapsLock:
                {
                    currentTechId = (currentTechId + 1) % 3;

                    if ((ShaderTechnique) currentTechId == ShaderTechnique.WireFrame)
                    {
                        Renderer.SetRasterizerState(FillMode.Wireframe, CullMode.Back);
                    }
                    else
                    {
                        Renderer.SetRasterizerState(FillMode.Solid, CullMode.Back);
                    }

                    break;
                }
                case Keys.F2:
                    Camera.ToggleTopDownView();
                    break;
                case Keys.F3:
                    ConfigManager.AutomapZoomFactor += 0.25f;
                    break;
                case Keys.F4:
                    ConfigManager.AutomapZoomFactor -= 0.25f;
                    break;
                case Keys.F5:
                    ConfigManager.DrawDepthBuffer = !ConfigManager.DrawDepthBuffer;
                    break;
                case Keys.I:
                    ConfigManager.SpotLightFactor++;
                    break;
                case Keys.U:
                    ConfigManager.SpotLightFactor--;
                    break;
                case Keys.O:
                    ConfigManager.SpotLightRange -= 10;
                    break;
                case Keys.P:
                    ConfigManager.SpotLightRange += 10;
                    break;
                case Keys.G:
                {
                    ConfigManager.SpotLightAttentuationA -= 1.0f;

                    if (ConfigManager.SpotLightAttentuationA <= 0)
                        ConfigManager.SpotLightAttentuationA = 0;
                    break;
                }
                case Keys.H:
                    ConfigManager.SpotLightAttentuationA += 1.0f;
                    break;
                case Keys.J:
                {
                    ConfigManager.SpotLightAttentuationB -= 1.0f;

                    if (ConfigManager.SpotLightAttentuationB <= 0)
                        ConfigManager.SpotLightAttentuationB = 0;
                    break;
                }
                case Keys.K:
                    ConfigManager.SpotLightAttentuationB += 1.0f;
                    break;
                case Keys.L:
                {
                    ConfigManager.SpotLightAttentuationC -= 1.0f;

                    if (ConfigManager.SpotLightAttentuationC <= 0)
                        ConfigManager.SpotLightAttentuationC = 0;
                    break;
                }
                case Keys.OemSemicolon:
                    ConfigManager.SpotLightAttentuationC += 1.0f;
                    break;
                case Keys.V:
                    ConfigManager.FogStart -=5;
                    _console.WriteLine($"Fog Start: {ConfigManager.FogStart}");
                    break;
                case Keys.B:
                    ConfigManager.FogStart +=5;
                    _console.WriteLine($"Fog Start: {ConfigManager.FogStart}");
                    break;
                case Keys.N:
                    ConfigManager.FogEnd -= 5;
                    _console.WriteLine($"Fog End: {ConfigManager.FogEnd}");
                    break;
                case Keys.M:
                    ConfigManager.FogEnd += 5;
                    _console.WriteLine($"Fog End: {ConfigManager.FogEnd}");
                    break;
                case Keys.D1 when ConfigManager.UseNormalMap == 1:
                    ConfigManager.UseNormalMap = 0;
                    break;
                case Keys.D1 when ConfigManager.UseNormalMap == 0:
                    ConfigManager.UseNormalMap = 1;
                    break;
                case Keys.D2:
                    ConfigManager.OcclussionCulling = !ConfigManager.OcclussionCulling;
                    _console.WriteLine($"Occlussion culling : {ConfigManager.OcclussionCulling.ToString()}");
                    break;
                case Keys.D3 when ConfigManager.FogEnabled == 1:
                    ConfigManager.FogEnabled = 0;
                    _console.WriteLine($"Fog enabled : {ConfigManager.FogEnabled}");
                    break;
                case Keys.D3 when ConfigManager.FogEnabled == 0:
                    ConfigManager.FogEnabled = 1;
                    _console.WriteLine($"Fog enabled : {ConfigManager.FogEnabled}");
                    break;
                case Keys.Space when ApplicationStateEngine.CurrentState != ApplicationStateEnum.Interactive:
                    ApplicationStateEngine.CurrentState = ApplicationStateEnum.Interactive;
                    Cursor.Show();
                    break;
                case Keys.Space:
                    Cursor.Hide();
                    ApplicationStateEngine.CurrentState = ApplicationStateEnum.Normal;
                    break;
            }
        }

        protected void KeyUp(object sender, KeyEventArgs e)
        {
            HandleMovementKeyUp(e.KeyCode);
        }

        private void HandleMovementKeyUp(Keys keyCode)
        {
            if ((keyCode == Keys.Up) || (keyCode == Keys.W))
            {
                Camera.CurrentMoveState.MoveForward = false;
            }
            else if ((keyCode == Keys.Down) || (keyCode == Keys.S))
            {
                Camera.CurrentMoveState.MoveBackward = false;
            }
            else if ((keyCode == Keys.Left) || (keyCode == Keys.A))
            {
                Camera.CurrentMoveState.MoveLeft = false;
            }
            else if ((keyCode == Keys.Right) || (keyCode == Keys.D))
            {
                Camera.CurrentMoveState.MoveRight = false;
            }
            else if (keyCode == Keys.Q)
            {
                Camera.CurrentMoveState.MoveUp = false;
            }
            else if (keyCode == Keys.Z)
            {
                Camera.CurrentMoveState.MoveDown = false;
            }
            else if (keyCode == Keys.Add)
            {
                Camera.CurrentMoveState.IncreaseSpeed = false;
            }
            else if (keyCode == Keys.Subtract)
            {
                Camera.CurrentMoveState.DecreaseSpeed = false;
            }
            else if (keyCode == Keys.R)
            {
                Camera.CurrentMoveState.ResetPosition = false;
            }
            else if (keyCode == Keys.PageDown)
            {
                Camera.DecreaseTopdownviewHeight();
            }
            else if (keyCode == Keys.PageUp)
            {
                Camera.IncreaseTopdownviewHeight();
            }
        }

        protected void MoveMouse(object sender, MouseEventArgs e)
        {
            if (ApplicationStateEngine.CurrentState == ApplicationStateEnum.Interactive)
                return;

            var centerX = Form.ClientSize.Width / 2;
            var centerY = Form.ClientSize.Height / 2;
            var centerPoint = Form.PointToScreen(new Point(centerX, centerY));
            var deltaX = e.X - centerX;
            var deltaY = e.Y - centerY;

            if (_ignoreNextMouseMove)
            {
                _ignoreNextMouseMove = false;
                return;
            }

            if (Math.Abs(deltaX) <= 1)
                deltaX = 0;

            if (Math.Abs(deltaY) <= 1)
                deltaY = 0;

            if (deltaX == 0 && deltaY == 0)
                return;

            Camera.RelativeX = deltaX * MouseLookSensitivity;
            Camera.RelativeY = deltaY * MouseLookSensitivity;
            _ignoreNextMouseMove = true;
            Cursor.Position = centerPoint;

            //Player.Rotate();
            Camera.Rotate(Camera.RelativeX, Camera.RelativeY);

            if ((e.Button & MouseButtons.Left) == MouseButtons.Left)
            {
                OnFirePrimary();
            }

            if ((e.Button & MouseButtons.Right) == MouseButtons.Right)
            {
                OnFireSecondary();
            }
        }

        protected abstract void OnFirePrimary();

        protected abstract void OnFireSecondary();

        protected void MoveMouseInteractive(object sender, MouseEventArgs e)
        {
            if (ApplicationStateEngine.CurrentState == ApplicationStateEnum.Interactive &&
                (e.Button & MouseButtons.Left) == MouseButtons.Left)
            {
                var point = Cursor.Position;

                var pickedPolygon = InteractiveEngine.GetPickedPolygon(new SharpDX.Point(point.X, point.Y), Camera, GetRenderedItems());

                if (pickedPolygon != null)
                    pickedPolygon.TextureIndex = 9;
            }
        }

        public override void UpdateScene()
        {
            Camera.FrameTime = (float) Timer.DeltaTime *100.0f;
            Camera.Move(Camera.CurrentMoveState);
            Camera.Render();
        }
    }
}