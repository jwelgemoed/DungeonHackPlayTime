using DungeonHack.Lights;
using FunAndGamesWithSharpDX.Engine;
using SharpDX;

namespace DungeonHack.Entities.AreaEffect
{
    public class HaloOfLight : AreaOfEffect
    {
        private ICamera _camera;
        private float _radius;
        private Color _color;
        private Color _diffuse;
        private Color _ambient;
        private Color _specular;

        public HaloOfLight(ICamera camera, float radius, Color diffuse, Color ambient, Color specular)
        {
            _camera = camera;
            _radius = radius;
            _diffuse = diffuse;
            _ambient = ambient;
            _specular = specular;
        }

        public override void Render()
        {
            var _pointLight = new PointLight
            {
                Diffuse = _diffuse,
                Ambient = _ambient,
                Specular = _specular,
                Position = _camera.EyeAt,
                Range = _radius,
                Attentuation = new Vector3(0.0f, 0.1f, 0.0f)
            };

            LightEngine.AddPointLight(_pointLight);
        }
    }
}
