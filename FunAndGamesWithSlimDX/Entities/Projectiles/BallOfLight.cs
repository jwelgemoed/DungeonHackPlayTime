using DungeonHack.Builders;
using DungeonHack.Lights;
using DungeonHack.Renderers;
using SharpDX;

namespace DungeonHack.Entities.Projectiles
{
    public sealed class BallOfLight : Projectile
    {
        private PointLight _pointLight;
        private readonly Polygon _polygon;
        private readonly PolygonRenderer _renderer;
        private readonly FunAndGamesWithSharpDX.Entities.Console _console;

        public BallOfLight(PolygonBuilder builder, PolygonRenderer renderer, Vector3 initialPosition, Vector3 direction, float speed, float radius, FunAndGamesWithSharpDX.Entities.Console console) : base(initialPosition,
            direction, speed, radius)
        {
            _polygon = builder.New()
                            .CreateFromModel("cat2.obj-model.txt")
                            //.CreateFromModel("F-35_Lightning_II.obj-model.txt")
                            //.CreateFromModel("only_quad_sphere.obj-model.txt")
                            .SetPosition(initialPosition.X, initialPosition.Y, initialPosition.Z)
                            .SetType(PolygonType.Other)
                            .SetTextureIndex(1)
                            .SetMaterialIndex(0)
                            //.SetScaling(0.0001f, 0.0001f, 0.0001f)
                            //.WithTransformToWorld()
                            .Build();

            _console = console;
            _renderer = renderer;
        }

        public override void OnCollision(Polygon collidedPolygon)
        {
            _console.WriteLine($"OUCH!!!! You hit a polygon with texture index {collidedPolygon.TextureIndex}");
        }

        public override void Render()
        {
            _pointLight = new PointLight
            {
                Diffuse = new Color4(0.0f, 15.0f, 0.0f, 1.0f),
                Ambient = new Color(0.0f, 0.0f, 0.1f, 0.1f),
                Specular = new Color4(0.1f, 0.5f, 0.1f, 0.1f),
                Position = Position,
                Range = 256.0f,
                Attentuation = new Vector3(0.0f, 0.1f, 0.0f)
            };

            _polygon.TranslationMatrix = Matrix.Translation(Position);
            _polygon.WorldMatrix = _polygon.ScaleMatrix * _polygon.RotationMatrix;
            _polygon.WorldMatrix = _polygon.WorldMatrix * _polygon.TranslationMatrix;
            
            int counter = 0;
            _renderer.Render(0, _polygon, ref counter);

            LightEngine.AddPointLight(_pointLight);
        }

        private bool _disposedValue; 

        private void Dispose(bool disposing)
        {
            if (_disposedValue) 
                return;
            
            if (disposing)
            {
                _polygon.Dispose();
            }

            _disposedValue = true;
        }

        public override void Dispose()
        {
            Dispose(true);
        }
    }
}
