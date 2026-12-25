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
using DungeonHack.Quadtree;
using DungeonHack.QuadTree;
using DungeonHack.Renderers;
using DungeonHack.Sound;
using FunAndGamesWithSharpDX.Engine;
using FunAndGamesWithSharpDX.Entities;
using SharpDX;
using SharpDX.Direct3D11;
using System;
using System.Collections.Generic;

namespace MazeEditor
{
    public class TerrainRunner : CameraEngine, IDisposable
    {
        public List<Polygon> Meshes;
        private Material _wallMaterial;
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
        private SoundManager _soundManager;

        public OcTreeNode OcTreeNode { get; internal set; }

        public IEnumerable<OcTreeNode> OcTreeLeafNodes { get; internal set; }

        private Vector3 initialPos;

        public TerrainRunner(ICamera camera) : base(camera)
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
        //    if (QuadTreeNode == null || _frustrum == null || Camera == null)
              if (OcTreeNode == null || _frustrum == null || Camera == null)
                return;

            //_quadTreeDepthRenderer.DrawDepthQuadTree(QuadTreeNode, _frustrum, Camera);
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

            //_quadTreeRenderer.DrawQuadTree(QuadTreeNode, _frustrum, Camera);
            _ocTreeRenderer.DrawOcTree(OcTreeNode, _frustrum, Camera);
            _meshRenderedCount = _ocTreeRenderer.MeshesRendered;

            //_meshRenderedCount = _quadTreeRenderer.MeshesRendered;

            //Draw items in world;

            //foreach (var item in _itemRegistry.GetItems())
            //{
            //    //_polygonRenderer.Render(item.Polygon, ref _meshRenderedCount);
            //}
        }

        public override void UpdateScene()
        {
            // _quadTreeCollisionDetector.Camera = Camera;
            //_quadTreeCollisionDetector.CurrentNode = _quadTreeTraverser.FindCurrentCameraLeafNode(Camera);
            _ocTreeCollisionDetector.CurrentNode = _ocTreeTraverser.FindCurrentCameraLeafNode(Camera);
            
            _projectileManager.UpdateProjectiles();

            base.UpdateScene();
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

            Camera.SetPosition(65, 16, 65);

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

            _projectileManager = new ProjectileManager(_ocTreeTraverser);
            _areaEffectManager = new AreaEffectManager(_ocTreeTraverser);

            Shader.Initialize();

            ConfigManager.SpotLightAttentuationA = 1.0f;
            ConfigManager.SpotLightAttentuationB = 1.0f;//1.0f;
            ConfigManager.SpotLightAttentuationC = 1.0f;//1.0f;
            ConfigManager.SpotLightFactor = 96.0f;
            ConfigManager.SpotLightRange = 1000;
            ConfigManager.FogStart = 50;
            ConfigManager.FogEnd = 1500;
            ConfigManager.UseNormalMap = 1;
            ConfigManager.OcclussionCulling = true;

            _directionalLight = new DirectionalLight()
            {
                Ambient = new Color4(1.0f, 1.0f, 1.0f, 0.1f),
                Diffuse = new Color4(0.0f, 0.0f, 0.0f, 0.0f),
                Specular = new Color4(1.0f, 1.0f, 1.0f, 1.0f),
                Direction = new Vector3(1.0f, 1.0f, 1.0f)
            };
            LightEngine.AddDirectionalLight(_directionalLight);

            initialPos = Camera.EyeAt;
            _soundManager = new SoundManager();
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
                    Vector3.Normalize(Camera.LookAt - Camera.EyeAt), 30.0f, 5.0f, _console);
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
