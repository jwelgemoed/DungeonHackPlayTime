using System;
using SharpDX;

namespace DungeonHack.Entities.Projectiles
{
    public abstract class Projectile : IDisposable
    {
        protected Vector3 Position;
        protected BoundingSphere BoundingSphere;
        private readonly Vector3 _direction;
        private readonly float _speed;

        protected Projectile(Vector3 initialPosition, Vector3 direction, float speed, float radius)
        {
            Position = initialPosition;
            BoundingSphere = new BoundingSphere(Position, radius);
            _speed = speed;
            _direction = direction;

            if (!_direction.IsNormalized)
            {
                _direction.Normalize();
            }
        }

        public abstract void Render();

        public abstract void OnCollision(Polygon collidedPolygon);

        public BoundingSphere GetBoundingSphere()
        {
            return BoundingSphere;
        }

        public Vector3 GetPosition()
        {
            return Position;
        }

        public void UpdatePosition()
        {
            Position += _direction * _speed;
            BoundingSphere.Center = Position;
        }

        public abstract void Dispose();
    }
}
