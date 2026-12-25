using DungeonHack.Engine;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Conway
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var conwayEngine = new ConwayEngine();

            conwayEngine.Initialize();
            conwayEngine.Setup();

            conwayEngine.Run();
        }
    }
}
