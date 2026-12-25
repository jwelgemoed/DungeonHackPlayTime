using DungeonHack.Builders;
using DungeonHack.CollisionDetection;
using DungeonHack.DataDictionaries;
using DungeonHack.DirectX;
using DungeonHack.Engine;
using DungeonHack.Entities;
using DungeonHack.Entities.AreaEffect;
using DungeonHack.Entities.Projectiles;
using DungeonHack.Lights;
using DungeonHack.OcclusionCulling;
using DungeonHack.Octree;
using DungeonHack.OcTree;
using DungeonHack.Renderers;
using FunAndGamesWithSharpDX.Engine;
using FunAndGamesWithSharpDX.Entities;
using SharpDX;
using SharpDX.Direct3D11;
using System;
using System.Collections.Generic;

namespace MazeEditor
{
    public class MazeRunner : CameraEngine, IDisposable
    {
        public List<Polygon> Meshes;
        private Material _wallMaterial;
        private DungeonHack.Lights.PointLight _pointLight;
        private DungeonHack.Lights.PointLight _pointLight2;
        private DirectionalLight _directionalLight;

        private OcTreeRenderer _ocTreeRenderer;
        private OcTreeCollisionDetector _ocTreeCollisionDetector;
        private OcTreeTraverser _ocTreeTraverser;
        private OcTreeDepthRenderer _ocTreeDepthRenderer;

        private ProjectileManager _projectileManager;
        private AreaEffectManager _areaEffectManager;
        private HaloOfLight _haloOfLight;
        private bool _halofOfLightAddedState;
        private PolygonRenderer _polygonRenderer;
        private BoundingBoxRenderer _boundingBoxRenderer;
        private PolygonBuilder _polygonBuilder;
        private RenderedItems _renderedItems;

        public OcTreeNode OcTreeNode { get; internal set; }

        public IEnumerable<OcTreeNode> OcTreeLeafNodes { get; internal set; }

        public Dungeon Dungeon { get; set; }

        private Vector3 initialPos;
        private double timeupdate;

        public MazeRunner(ICamera camera) : base(camera)
        {
            _wallMaterial = new Material()
            {
                Ambient = new Color4(1.0f, 1.0f, 1.0f, 1.0f),
                Diffuse = new Color4(1.0f, 1.0f, 1.0f, 1.0f),
                Specular = new Color4(0.15f, 0.15f, 0.15f, 0.1f)
            };
        }

        public Device Device
        {
            get
            {
                return base.Renderer.Device;
            }
        }

        public new LightShader Shader 
        {
            get
            {
                return base.Shader;
            }
        }

        public override void PreRenderScene()
        {
            if (OcTreeNode == null || _frustrum == null || Camera == null)
                return;

            _ocTreeDepthRenderer.DrawDepthOcTree(OcTreeNode, _frustrum, Camera);
        }

        public override void DrawScene()
        {
            //Construct the frustrum
            if (ConfigManager.FrustrumCullingEnabled)
                _frustrum.ConstructFrustrum(Camera.ViewProjectionMatrix);

            //Do the light rendering
            _projectileManager.RenderProjectiles();
            _areaEffectManager.RenderAreaOfEffects();
            LightEngine.RenderLights(base.Shader);
            
            _meshRenderedCount = 0;
            base._stopwatch.Restart();

            _ocTreeRenderer.DrawOcTree(OcTreeNode, _frustrum, Camera);
            _meshRenderedCount = _ocTreeRenderer.MeshesRendered;
        }

        public override void UpdateScene()
        {
            _ocTreeCollisionDetector.CurrentNode = _ocTreeTraverser.FindCurrentCameraLeafNode(Camera);
            
            _projectileManager.UpdateProjectiles();

            base.UpdateScene();

            Vector3 lightPos = initialPos;
            Vector3 lightPos2 = initialPos;
            lightPos2.Y += 8.0f;

            if (Timer.TotalTime() - timeupdate >= 0.01f)
            {
                var factor = (32 * (float)Math.Sin(timeupdate));
                lightPos.X = lightPos.X + factor;
                lightPos.Y = factor/2;//(timeupdate % 360) * Math.PI/180));
                //initialPos = lightPos;

                var factor2 = (32 * (float)Math.Cos(timeupdate));
                lightPos2.X = lightPos2.X + factor2;
                lightPos2.Y = factor2/2;

                timeupdate += 0.01f;
            }

            if (ConfigManager.SpotlightOn)
            {
                var spotlight = new Spotlight()
                {
                    Ambient = new Color4(5.0f, 4.0f, 0.0f, 5.0f),
                    Diffuse = new Color4(5.0f, 4.0f, 0.0f, 5.0f),
                    Specular = new Color4(0.1f, 0.1f, 0.1f, 1.0f),
                    Position = Camera.EyeAt,
                    Range = ConfigManager.SpotLightRange, //500.0f,
                    Direction = Vector3.Normalize(Camera.LookAt - Camera.EyeAt),
                    Spot = ConfigManager.SpotLightFactor, //96.0f,
                    //new Vector3(1.0f, 1.0f, 1.0f)
                    Attentuation = new Vector3(ConfigManager.SpotLightAttentuationA, ConfigManager.SpotLightAttentuationB,
                        ConfigManager.SpotLightAttentuationC)
                };

                LightEngine.SetSpotLight(0, spotlight);
            }

            _pointLight = new DungeonHack.Lights.PointLight()
            {
                //Diffuse = new Color4(0.5f, 0.0f, 0.0f, 1.0f),
                //Ambient = new Color4(5.0f, 1.0f, 1.0f, 1.0f),
                //Specular = new Color4(5.0f, 1.0f, 1.0f, 1.0f),
                Diffuse = new Color4(15.0f, 0.0f, 0.0f, 1.0f),
                Ambient = new Color4(),
                Specular = new Color4(0.1f, 0.1f, 0.1f, 0.1f),
                Position = lightPos,
                Range = 48.0f,
                Attentuation = new Vector3(0.0f, 0.1f, 0.0f)
            };

            _pointLight2 = new DungeonHack.Lights.PointLight()
            {
                //Diffuse = new Color4(0.0f, 0.0f, 0.5f, 1.0f),
                //Ambient = new Color4(1.0f, 1.0f, 5.0f, 1.0f),
                //Specular = new Color4(1.0f, 1.0f, 5.0f, 1.0f),
                Diffuse = new Color4(0.0f, 0.0f, 15.0f, 1.0f),
                Ambient = new Color4(),
                Specular = new Color4(0.1f, 0.1f, 0.1f, 0.1f),
                Position = lightPos2,
                Range = 48.0f,
                Attentuation = new Vector3(0.0f, 0.1f, 0.0f)
            };

            LightEngine.SetPointLight(0, _pointLight);
            LightEngine.SetPointLight(1, _pointLight2);
        }

        public override List<Polygon> GetSceneMeshes()
        {
            return Meshes;
        }

        public override RenderedItems GetRenderedItems()
        {
            return _renderedItems;
        }

        public override void InitializeScene()
        {
            var textureDictionary = new TextureDictionary(base.Renderer.Device);
            textureDictionary.AddAllTexturesFromPathNoOrder(ConfigManager.ResolveResourcePath());

            var materialDictionary = new MaterialDictionary();
            materialDictionary.AddMaterial(_wallMaterial);

            var playerStart = Dungeon.GetPlayerStartLocation();

            Camera.SetPosition(playerStart.Item1 * 65, 16, playerStart.Item2 * 65);

            _polygonRenderer = new PolygonRenderer(materialDictionary, textureDictionary,
                Renderer.ImmediateContext, Renderer.DeferredContexts, Renderer.CommandLists, Camera, base.Shader);

            _boundingBoxRenderer = new BoundingBoxRenderer(materialDictionary, textureDictionary, 
                Renderer.ImmediateContext, Renderer.DeferredContexts, Camera, base.Shader);

            _polygonBuilder = new PolygonBuilder(Device, Shader, new BufferFactory(Device));

            var threadCount = Renderer.RenderingThreadCount;
            _renderedItems = new RenderedItems(threadCount);
            DepthBuffer depthBuffer = new DepthBuffer(Camera, threadCount);
            DepthBufferRenderer.DepthBuffer = depthBuffer;

            _ocTreeRenderer = new OcTreeRenderer(_polygonRenderer, depthBuffer, _renderedItems, threadCount);
            _ocTreeDepthRenderer = new OcTreeDepthRenderer(depthBuffer);
            _ocTreeTraverser = new OcTreeTraverser(OcTreeNode);
            _ocTreeCollisionDetector = new OcTreeCollisionDetector();
            Camera.CollisionDetector = _ocTreeCollisionDetector;
            _ocTreeCollisionDetector.Camera = Camera;
            _ocTreeCollisionDetector.RootNode = OcTreeNode;


            _projectileManager = new ProjectileManager(_ocTreeTraverser);
            _areaEffectManager = new AreaEffectManager(_ocTreeTraverser);

            Shader.Initialize();

            ConfigManager.SpotLightAttentuationA = 1.0f;
            ConfigManager.SpotLightAttentuationB = 1.0f;//1.0f;
            ConfigManager.SpotLightAttentuationC = 1.0f;//1.0f;
            ConfigManager.SpotLightFactor = 96.0f;
            ConfigManager.SpotLightRange = 1000;
            ConfigManager.FogStart = 50;
            ConfigManager.FogEnd = 500;
            ConfigManager.UseNormalMap = 1;
            ConfigManager.OcclussionCulling = false;

            _directionalLight = new DirectionalLight()
            {
                Ambient = new Color4(0.5f, 0.5f, 0.5f, 0.1f),
                Diffuse = new Color4(0.0f, 0.0f, 0.0f, 0.0f),
                Specular = new Color4(0.0f, 0.0f, 0.0f, 0.0f),
                Direction = new Vector3(1.0f, 1.0f, 1.0f)
            };
            LightEngine.AddDirectionalLight(_directionalLight);

            initialPos = Camera.EyeAt;

            _haloOfLight = new HaloOfLight(Camera, 150.0f, Color.Yellow, Color.Yellow, Color.Yellow);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                if (Meshes != null)
                {
                    foreach (var mesh in Meshes)
                    {
                        mesh.Dispose();
                    }
                }
            }

            base.Dispose(disposing);
        }

        protected override void OnFirePrimary()
        {
            if (_projectileManager.CanAddMoreProjectiles())
            {
                var ballOfLight = new BallOfLight(_polygonBuilder, _polygonRenderer, Camera.GetPosition(), 
                    Vector3.Normalize(Camera.LookAt - Camera.EyeAt), 30.0f, 1.0f, _console);
                _projectileManager.RegisterProjectile(ballOfLight);
            }
        }

        protected override void OnFireSecondary()
        {
            _halofOfLightAddedState = !_halofOfLightAddedState;

            if (_halofOfLightAddedState)
            {
                _areaEffectManager.RegisterAreaOfEffect(_haloOfLight);
            }
            else
            {
                _areaEffectManager.RemoveAreaOfEffect(_haloOfLight);
            }
        }
    }
}
