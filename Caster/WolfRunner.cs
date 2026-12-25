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
using DungeonHack.QuadTree;
using DungeonHack.Renderers;
using DungeonHack.Sound;
using DungeonHack.Sprites;
using FunAndGamesWithSharpDX.Engine;
using FunAndGamesWithSharpDX.Entities;
using SharpDX;
using SharpDX.Direct3D11;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Item = DungeonHack.Sprites.Item;

namespace Caster
{
    public class WolfRunner : CameraEngine, IDisposable
    {
        public List<Polygon> Meshes;
        private Material _wallMaterial;
        private DungeonHack.Lights.PointLight _pointLight;
        private DungeonHack.Lights.PointLight _pointLight2;
        private DungeonHack.Lights.PointLight _pointLight3;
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
        private int faceState;
        private float rotationGlobal = 0.0f;

        public QuadTreeNode QuadTreeNode { get; internal set; }

        public OcTreeNode OcTreeNode { get; internal set; }

        public IEnumerable<QuadTreeNode> QuadTreeLeafNodes { get; internal set; }

        public IEnumerable<OcTreeNode> OcTreeLeafNodes { get; internal set; }

        private Vector3 initialPos;
        private double timeupdate;

        public List<Item> _items { get; set; }

        private DepthBuffer _depthBuffer;

        private TextureDictionary _spriteDictionary;

        private float _halfWidth;
        private float _halfHeight;
        private readonly List<Item> _sortedItems = new List<Item>();

        public float StartingPositionX { get; set; }
        public float StartingPositionY { get; set; }

        public WolfRunner(ICamera camera) : base(camera)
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

            _sortedItems.Clear();
            _sortedItems.AddRange(_items);
            _sortedItems.Sort((left, right) => right.BoundingBox.DistanceToCamera(Camera).CompareTo(left.BoundingBox.DistanceToCamera(Camera)));

            _projectileManager.RenderProjectiles();
            _areaEffectManager.RenderAreaOfEffects();
            LightEngine.RenderLights(base.Shader);

            _meshRenderedCount = 0;
            _ocTreeRenderer.DrawOcTreeWithDynamic(OcTreeNode, _frustrum, Camera,
                (threadCount) => DrawDynamicPolygons(_polygonRenderer, Camera, _sortedItems, _ocTreeRenderer.MeshesRendered, threadCount));
            _meshRenderedCount = _ocTreeRenderer.MeshesRendered;
        }

        private int DrawDynamicPolygons(PolygonRenderer renderer, ICamera camera, IEnumerable<Item> items, int polygonsDrawn, int threadCount)
        {
            foreach (var item in items)
            {
                if (item.MapId == (int) Item_Type.Ceiling_light_green)
                {
                    var positionVector = item.BoundingBox.Center;

                    var spotlight = new Spotlight()
                    {
                        Ambient = new Color4(5.0f, 4.0f, 1.0f, 5.0f),
                        Diffuse = new Color4(5.0f, 4.0f, 1.0f, 5.0f),
                        Specular = new Color4(5.1f, 3.1f, 2.1f, 1.0f),
                        Position = new Vector3(positionVector.X - 90, positionVector.Y, positionVector.Z - 90),
                        Range = ConfigManager.SpotLightRange, //500.0f,
                        Direction = Vector3.Down,
                        Spot = ConfigManager.SpotLightFactor, //96.0f,
                                                              //new Vector3(1.0f, 1.0f, 1.0f)
                        Attentuation = new Vector3(ConfigManager.SpotLightAttentuationA, ConfigManager.SpotLightAttentuationB,
                        ConfigManager.SpotLightAttentuationC)
                    };

                    LightEngine.AddSpotLight(spotlight);
                }

                bool shouldRotate = false;

                if (item.MapId == (int) Item_Type.Guard_1_Standing1 ||
                    item.MapId == (int) Item_Type.Guard_1_Standing2 ||
                    item.MapId == (int) Item_Type.Guard_1_Standing3 ||
                    item.MapId == (int) Item_Type.Guard_1_Standing)
                {
                    shouldRotate = true;
                }

                foreach (var polygon in item.Polygons)
                {
                    var vector = Vector3.TransformCoordinate(polygon.OriginVector, polygon.WorldMatrix);
                    var directionVector = Vector3.TransformCoordinate(polygon.OriginVector, polygon.WorldMatrix);

                    //orient polygon to always look towards camera;
                    var oldWorldMatrix = polygon.WorldMatrix;
                    var cameraPosition = camera.GetPosition();

                    if (shouldRotate)
                    {
                        polygon.RotationMatrix = Matrix.RotationY(rotationGlobal);
                        polygon.RecalculateWorldMatrix();

                        directionVector = Vector3.TransformCoordinate(polygon.Direction, polygon.WorldMatrix);

                        polygon.WorldMatrix = oldWorldMatrix;
                    }

                    var angle = Math.Atan2(vector.X - cameraPosition.X, vector.Z - cameraPosition.Z) * (180.0 / Math.PI);
                    var rotAngle = (int)(Math.Round(Math.Atan2(cameraPosition.Z - directionVector.Z, cameraPosition.X - directionVector.X) * 180 / Math.PI) + 180) / 45;

                    var textureId = item.GetSpriteId(rotAngle);

                    polygon.TextureIndex = textureId;
                    // Convert rotation into radians.
                    var rotation = (float)angle * 0.0174532925f;
                    polygon.RotationMatrix = Matrix.RotationY(rotation);
                    //polygon.WorldMatrix = Matrix.LookAtRH(vector, camera.EyeAt, Vector3.Up) * oldWorldMatrix;
                    // polygon.RotationMatrix = Matrix.LookAtRH(vector, camera.EyeAt, Vector3.Up); ;
                    polygon.RecalculateWorldMatrix();
                    //polygon.RecalculateWorldMatrix();

                    renderer.RenderWithSpriteTextures(threadCount - 1, polygon, ref polygonsDrawn);

                    polygon.WorldMatrix = oldWorldMatrix;
                }
            }

            return polygonsDrawn;
        }

        public override void UpdateScene()
        {
            // _quadTreeCollisionDetector.Camera = Camera;
            //_quadTreeCollisionDetector.CurrentNode = _quadTreeTraverser.FindCurrentCameraLeafNode(Camera);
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
                lightPos.Y = factor / 2;//(timeupdate % 360) * Math.PI/180));
                //initialPos = lightPos;

                var factor2 = (32 * (float)Math.Cos(timeupdate));
                lightPos2.X = lightPos2.X + factor2;
                lightPos2.Y = factor2 / 2;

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

                LightEngine.AddSpotLight(spotlight);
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

            _pointLight3 = new DungeonHack.Lights.PointLight
            {
                Diffuse = new Color4(0.0f, 15.0f, 0.0f, 1.0f),
                Ambient = new Color(),
                Specular = new Color4(0.1f, 5.1f, 0.1f, 0.1f),
                Position = Camera.GetPosition(),
                Range = 256.0f,
                Attentuation = new Vector3(0.0f, 0.1f, 0.0f)
            };

            LightEngine.AddPointLight(_pointLight);
            LightEngine.AddPointLight(_pointLight2);
            //LightEngine.AddPointLight(_pointLight3);

            if (Timer.TotalTime() - timeupdate >= 1.55f)
            {
                //animation order
                // straight
                // left
                // right

                timeupdate += 1.01;

                faceState++;

                if (faceState > 2)
                {
                    faceState = 0;
                }

                foreach (var item in _items.Where(x => x.MapId == (int)Item_Type.Guard_1_Standing))
                {
                    item.ItemState++;

                    if (item.ItemState > 4)
                    {
                        item.ItemState = 0;
                    }

                    rotationGlobal += 0.05f;

                    if (rotationGlobal >= 6.283f)
                    {
                        rotationGlobal = 0;
                    }
                }
            }
        }

        public override List<Polygon> GetSceneMeshes()
        {
            return Meshes;
        }

        public override RenderedItems GetRenderedItems()
        {
            return _renderedItems;
        }

        private static string GetAssetPath(string folderName)
        {
            var baseDirectory = AppDomain.CurrentDomain.BaseDirectory;
            var outputPath = Path.Combine(baseDirectory, folderName);
            if (Directory.Exists(outputPath))
                return outputPath;

            var repositoryPath = Path.GetFullPath(Path.Combine(baseDirectory, @"..\..\..", "Caster", folderName));
            if (Directory.Exists(repositoryPath))
                return repositoryPath;

            throw new DirectoryNotFoundException($"Could not find Caster asset folder '{folderName}' from '{baseDirectory}'.");
        }

        public override void InitializeScene()
        {
            var textureDictionary = new TextureDictionary(base.Renderer.Device);
            textureDictionary.AddAllTexturesFromPath(GetAssetPath("textures"));
            //textureDictionary.AddAllTexturesFromPath(@"C:\textures\wolf3d_nonoise_no_artifacts");

            var materialDictionary = new MaterialDictionary();
            materialDictionary.AddMaterial(_wallMaterial);

            _spriteDictionary = new TextureDictionary(base.Renderer.Device);
            _spriteDictionary.AddAllTexturesFromPathNoOrder(GetAssetPath("sprites"));

            _halfWidth = ConfigManager.ScreenWidth / 2;
            _halfHeight = ConfigManager.ScreenHeight / 2;

            Camera.SetPosition(StartingPositionX * 65, 16, StartingPositionY * 65);
            Renderer.SetRasterizerState(FillMode.Solid, CullMode.None);

            _polygonRenderer = new PolygonRenderer(materialDictionary, textureDictionary,
                Renderer.ImmediateContext, Renderer.DeferredContexts, Renderer.CommandLists, Camera, base.Shader, _spriteDictionary, Renderer);

            _boundingBoxRenderer = new BoundingBoxRenderer(materialDictionary, textureDictionary,
                Renderer.ImmediateContext, Renderer.DeferredContexts, Camera, base.Shader);

            _polygonBuilder = new PolygonBuilder(Device, Shader, new BufferFactory(Device));

            var threadCount = Renderer.RenderingThreadCount;
            _renderedItems = new RenderedItems(threadCount);
            _depthBuffer = new DepthBuffer(Camera, threadCount);
            DepthBufferRenderer.DepthBuffer = _depthBuffer;
            //_quadTreeRenderer = new QuadTreeRenderer(_polygonRenderer, depthBuffer, _renderedItems);
            //_quadTreeDepthRenderer = new QuadTreeDepthRenderer(depthBuffer);
            //_quadTreeTraverser = new QuadTreeTraverser(QuadTreeNode);
            //_quadTreeCollisionDetector = new QuadTreeCollisionDetector();
            //Camera.CollisionDetector = _quadTreeCollisionDetector;
            //_quadTreeCollisionDetector.Camera = Camera;

            _ocTreeRenderer = new OcTreeRenderer(_polygonRenderer, _depthBuffer, _renderedItems, threadCount);
            _ocTreeDepthRenderer = new OcTreeDepthRenderer(_depthBuffer);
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
            ConfigManager.FogEnd = 500;
            ConfigManager.UseNormalMap = 0;
            ConfigManager.OcclussionCulling = false;
            ConfigManager.FogEnabled = 0;

            _directionalLight = new DirectionalLight()
            {
                Ambient = new Color4(0.9f, 0.9f, 0.9f, 0.9f),
                Diffuse = new Color4(0.0f, 0.0f, 0.0f, 0.0f),
                Specular = new Color4(0.0f, 0.0f, 0.0f, 0.0f),
                Direction = new Vector3(1.0f, 1.0f, 1.0f)
            };
            LightEngine.AddDirectionalLight(_directionalLight);

            //_pointLight = new PointLight(
            //    new Color4(0.0f, 0.0f, 0.0f, 1.0f),
            //    new Color4(0.2f, 0.2f, 0.2f, 1.0f),
            //    new Color4(0.5f, 0.5f, 0.5f, 1.0f),
            //    Camera.EyeAt,
            //    100.0f,
            //    new Vector3(0.0f, 1.0f, 0.0f)
            //);

            // LightEngine.AddPointLight(_pointLight);

            initialPos = Camera.EyeAt;

            // _spotlight = new Spotlight(
            //    new Color4(2.0f, 2.0f, 2.0f, 2.0f),
            //    new Color4(2.0f, 2.0f, 2.0f, 2.0f),
            //    new Color4(2.0f, 2.0f, 2.0f, 2.0f),only_quad_sphere.obj-model.txt
            //    Camera.EyeAt,
            //    1000.0f,
            //    Vector3.Normalize(Camera.LookAt - Camera.EyeAt),
            //    96.0f,
            //    new Vector3(1.0f, 1.0f, 1.0f)
            //);

            //LightEngine.AddSpotLight(_spotlight);

            var polygonBuilder = new PolygonBuilder(Device, Shader, new BufferFactory(Device));
            var itemFactory = new ItemFactory(polygonBuilder, textureDictionary, materialDictionary);

            _soundManager = new SoundManager();

            //var itemLocation = Dungeon.GetItemLocation();

            _haloOfLight = new HaloOfLight(Camera, 150.0f, Color.Yellow, Color.Yellow, Color.Yellow);

            //_catItem = itemFactory.CreateItem("cat.obj-model.txt", "cat_diff.png",
            //    null,
            //    new Vector3(itemLocation.Item1 * 64, 0, itemLocation.Item2 * 64));

            //_itemRegistry.AddItem(_catItem);

            //foreach (var item in _itemRegistry.GetItems())
            //{
            //    _quadTreeTraverser.PlaceItemInLeafNode(item);
            //}
            ItemSpriteRenderer.Setup(Renderer);
        }

        public new void Dispose()
        {
            foreach (var mesh in Meshes)
                mesh.Dispose();

            base.Shader.Dispose();

            base.Dispose();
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
