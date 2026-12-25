using DungeonHack.Properties;
using System;
using System.IO;

namespace DungeonHack.Engine
{
    public static class ConfigManager
    {


        public static bool FullScreen => Settings.Default.FullScreen;

        public static int ScreenWidth => Settings.Default.ScreenWidth;

        public static int ScreenHeight => Settings.Default.ScreenHeight;

        public static float ScreenNear => Settings.Default.ScreenNear;

        public static float ScreenFar { get; set; } = Settings.Default.ScreenFar;

        public static bool Use4XMSAA => Settings.Default.User4XMSAA;

        public static bool MultiSampleEnabled => Settings.Default.MultiSampleEnabled;

        public static bool AntiAliasedEnabled => Settings.Default.AntiAliasedEnabled;

        public static int RenderingThreadCount => Math.Min(Environment.ProcessorCount, 8);

        public static int MouseSensitivity => Settings.Default.MouseSensitivity;

        public static bool FrustrumCullingEnabled => Settings.Default.FrustrumCullingEnabled;

        // Root folder that contains both the "Resources" and "Shaders" folders; callers append "\Resources\..." or "\Shaders\...".
        public static string ResourcePath
        {
            get
            {
                return Directory.GetParent(ResolveResourcePath().TrimEnd('\\', '/')).FullName;
            }
        }

        public static string ResolveResourcePath()
        {
            var baseDirectory = AppDomain.CurrentDomain.BaseDirectory;
            var outputResourcePath = Path.Combine(baseDirectory, "Resources");

            if (Directory.Exists(outputResourcePath))
            {
                return outputResourcePath;
            }

            if (!string.IsNullOrWhiteSpace(Settings.Default.ResourcePath) && Directory.Exists(Settings.Default.ResourcePath))
            {
                return Settings.Default.ResourcePath;
            }

            var directory = new DirectoryInfo(baseDirectory);

            while (directory != null)
            {
                var repoResourcePath = Path.Combine(directory.FullName, "FunAndGamesWithSlimDX", "Resources");

                if (Directory.Exists(repoResourcePath))
                {
                    return repoResourcePath;
                }

                directory = directory.Parent;
            }

            throw new DirectoryNotFoundException("Unable to locate FunAndGamesWithSlimDX resource directory.");
        }

        public static bool WallClipEnabled => Settings.Default.WallClip;

        public static float Acceleration => Settings.Default.Acceleration;

        public static float DeAcceleration => Settings.Default.DeAcceleration;

        public static float MaxAcceleration => Settings.Default.MaxAcceleration;

        public static float SidewaysAcceleration => Settings.Default.SidewaysAcceleration;

        public static float MaxSidewaysAcceleration => Settings.Default.MaxSidewaysAcceleration;

        public static float UpAcceleration => Settings.Default.UpAcceleration;

        public static float MaxUpAcceleration => Settings.Default.MaxUpAcceleration;

        public static float DownAcceleration => Settings.Default.DownAcceleration;

        public static float MaxDownAcceleration => Settings.Default.MaxDownAcceleration;

        public static bool Topdown => Settings.Default.Topdown;

        public static float ZoomInAcceleration => Settings.Default.TopdownInZoomAcceleration;

        public static float ZoomOutAcceleration => Settings.Default.TopdownOutZoomAcceleration;

        public static float MaxZoomAcceleration => Settings.Default.TopdownMaxZoomAcceleration;

        // Benchmark hooks: DUNGEONHACK_SEED makes maze generation deterministic, DUNGEONHACK_NOVSYNC uncaps the frame rate.
        public static int? BenchmarkSeed => int.TryParse(System.Environment.GetEnvironmentVariable("DUNGEONHACK_SEED"), out var seed) ? seed : (int?)null;
        public static int VSync => System.Environment.GetEnvironmentVariable("DUNGEONHACK_NOVSYNC") != null ? 0 : Settings.Default.VSync;

        public static bool OcclussionCulling { get; set; } 

        public static float SpotLightRange { get; set; }

        public static float SpotLightFactor { get; set; }

        public static float SpotLightAttentuationA { get; set; }

        public static float SpotLightAttentuationB { get; set; }

        public static float SpotLightAttentuationC { get; set; }

        public static bool SpotlightOn { get; set; }
        public static float FogStart { get; set; }
        public static float FogEnd { get; set; }

        public static int FogEnabled { get; set; }

        public static float AutomapZoomFactor { get; set; }

        public static int UseNormalMap { get; set; }

        public static float FieldOfView { get; set; }

        public static bool DrawDepthBuffer { get; set; }
    }
}