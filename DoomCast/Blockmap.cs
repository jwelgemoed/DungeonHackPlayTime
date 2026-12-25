using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DoomCast
{
    public class BlockmapHeader
    {
        public short GridOriginX { get; set; }
        public short GridOriginY { get; set; }
        public short NumberOfColumns { get; set; }
        public short NumberOfRows { get; set; }
    }

    public class BlockmapOffsets
    {

    }
}
