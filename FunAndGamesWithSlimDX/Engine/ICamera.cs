using DungeonHack.CollisionDetection;
using SharpDX;

namespace FunAndGamesWithSharpDX.Engine
{
    public interface ICamera
    {
        ICollisionDetector CollisionDetector { get; set; }
        MoveState CurrentMoveState { get; set; }
        Vector3 EyeAt { get; }
        Matrix FirstPersonViewMatrix { get; set; }
        float FrameTime { get; set; }
        float Height { get; set; }
        Vector3 LookAt { get; }
        MoveState PreviousMoveState { get; set; }
        Matrix ProjectionMatrix { get; }
        float RelativeX { get; set; }
        float RelativeY { get; set; }
        Matrix RenderViewProjectionMatrix { get; }
        bool RestrictMovementPlaneXZ { get; set; }
        float RotationSpeed { get; set; }
        float Speed { get; set; }
        Vector3 TopdownEyePosition { get; }
        Matrix TopDownViewProjectionMatrix { get; }
        Matrix ViewMatrix { get; set; }
        Matrix ViewProjectionMatrix { get; }
        BoundingSphere CameraSphere { get; set; }

        float AspectRatio();
        void DecreaseTopdownviewHeight();
        Vector3 GetPosition();
        void IncreaseTopdownviewHeight();
        void Move(MoveState moveState);
        void MoveDown(MoveState moveState, Vector3 direction, Vector3[] normals);
        void MoveUp(MoveState moveState, Vector3 direction, Vector3[] normals);
        void Render();
        void ResetCamera();
        void Rotate(float relativeX, float relativeY);
        void SetPosition(float x, float y, float z);
        void ToggleTopDownView();
    }
}