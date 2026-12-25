using FunAndGamesWithSharpDX.DirectX;
using FunAndGamesWithSharpDX.Engine;
using SharpDX.Direct3D11;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.IO;
using DungeonHack.Engine;
using System.Reflection;

namespace DungeonHack.DataDictionaries
{
    public class SpriteDictionary
    {
        private readonly Device _device;
        private readonly Dictionary<int, Tuple<Texture, string>> _dictionary;

        public SpriteDictionary(Device device)
        {
            _device = device;
            _dictionary = new Dictionary<int, Tuple<Texture, string>>();
        }

        public void AddAllTexturesFromResourceAssembly(string path)
        {
            foreach (var file in
                new List<string>(Directory.GetFileSystemEntries(path, "*.png"))
                            .Where(x => x.Contains("TexturesHiRes"))
                            .Where(x => !x.ToLower().Contains("_nrm.png"))
                            .Where(x => !x.ToLower().Contains("_disp.png"))
                            .Where(x => !x.ToLower().Contains("_color.png"))
                            .Where(x => !x.ToLower().Contains("_occ.png"))
                            .Where(x => !x.ToLower().Contains("_spec.png"))
                            .OrderBy(x => x))
            {
                AddTextureFullPath(file);
            }
        }

        public int AddTextureFullPath(string filenamePath)
        {
            var texture = LoadTexture(filenamePath);

            _dictionary.Add(_dictionary.Count, new Tuple<Texture, string>(texture, filenamePath));

            return _dictionary.Count - 1;
        }

        public Texture GetTexture(int id)
        {
            return _dictionary[id].Item1;
        }
        
        private Texture LoadTexture(string fileName)
        {
            var texture = new Texture(_device);

            var basePath = ConfigManager.ResourcePath;

            var fileNamePath = basePath + @"\Resources\" + fileName;

            texture.LoadTexture(fileNamePath);

            return texture;
        }

        public Texture LoadTextureFullPath(string filePath)
        {
            var texture = new Texture(_device);

            texture.LoadTexture(filePath);

            return texture;
        }

        public Texture LoadTextureAndNormalMap(string filePath)
        {
            var texture = new Texture(_device);

            texture.LoadTexture(filePath);

            return texture;
        }

    }
}
