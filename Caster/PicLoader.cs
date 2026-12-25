using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Caster
{
    public struct PicSize
    {
        public int Width;
        public int Height;
    }

    public struct HuffmanNode
    {
        public short Node0;
        public short Node1;
    }

    public struct Picture
    {
        public int Width;
        public int Height;
        public byte[] Textels;
    }

    public class PicLoader
    {
        private const string TreeFile = "Caster.pics.VGADICT.WL6";
        private const string HeadFile = "Caster.pics.VGAHEAD.WL6";
        private const string GraphFile = "Caster.pics.VGAGRAPH.WL6";
        private List<HuffmanNode> HuffmanTree;
        private List<PicSize> picSizes;

        private int PicStart = 3;
        private int PicEnd = 134;
        private int PicCount = 132;
        private int numberOfChunks = 149;

        private int _picStart = 3;
        private int _picEnd = 134;
        private int _picCount = 132;
        private List<int> _graphOffsets;

        public void PrintPicTable()
        {
            var huffmanTree = LoadHuffmanTree();
            var graphOffsets = LoadPicOffsets();
            var picTable = LoadPicTable(graphOffsets, huffmanTree);

            for (int i = 0; i < picTable.Length; i++) 
            {
                Console.WriteLine($"Pic [{i}]: Width={picTable[i].Width} Height={picTable[i].Height}");
            }

        }

        public HuffmanNode[] LoadHuffmanTree()
        {
            var entryAssembly = System.Reflection.Assembly.GetEntryAssembly();
            var huffmanNodes = new HuffmanNode[255];

            using (var headerResourceStream = entryAssembly.GetManifestResourceStream(TreeFile))
            using (var binaryReader = new BinaryReader(headerResourceStream))
            {
                for (int i = 0; i < 255; i++)
                {
                    huffmanNodes[i] = new HuffmanNode
                    {
                        Node0 = binaryReader.ReadInt16(),
                        Node1 = binaryReader.ReadInt16()
                    };
                }
            }

            return huffmanNodes;
        }

        public int[] LoadPicOffsets()
        {
            var entryAssembly = System.Reflection.Assembly.GetEntryAssembly();
            var graphOffsets = new int[numberOfChunks];

            using (var headerResourceStream = entryAssembly.GetManifestResourceStream(HeadFile))
            using (var binaryReader = new BinaryReader(headerResourceStream))
            {
                for (int i = 0; i < numberOfChunks; i++)
                {
                    var bytes = binaryReader.ReadBytes(3);
                    graphOffsets[i] = bytes[0] | (bytes[1] << 8) | (bytes[2] << 16);
                    if (graphOffsets[i] == 0x00FFFFFF)
                    {
                        graphOffsets[i] = -1;
                    }
                }
            }

            return graphOffsets;
        }

        public PicSize[] LoadPicTable(int[] graphOffsets, HuffmanNode[] huffmanTree)
        {
            var entryAssembly = System.Reflection.Assembly.GetEntryAssembly();

            var compressedLength = graphOffsets[1] - graphOffsets[0] - 4;
            int expandedLength;

            var picTable = new PicSize[_picCount];

            using (var headerResourceStream = entryAssembly.GetManifestResourceStream(GraphFile))
            using (var binaryReader = new BinaryReader(headerResourceStream))
            {
                expandedLength = binaryReader.ReadInt32();

                var compressedChunk = binaryReader.ReadBytes(compressedLength);

                var expandedChunk = HuffmanExpand(compressedChunk, expandedLength, huffmanTree);

                for (int i = 0; i < _picCount; i++)
                {
                    picTable[i].Width = expandedChunk[4 * i] | expandedChunk[4 * i + 1];
                    picTable[i].Height = expandedChunk[4 * i + 2] | expandedChunk[4 * i + 3];
                }
            }

            return picTable;
        }

        public Picture ExtractPicture(uint magicNumber)
        {
            var huffmanTree = LoadHuffmanTree();
            var graphOffsets = LoadPicOffsets();
            var picTable = LoadPicTable(graphOffsets, huffmanTree);

            if (graphOffsets[magicNumber] == -1)
            {
                throw new Exception("Invalid magic number!");
            }

            var entryAssembly = System.Reflection.Assembly.GetEntryAssembly();
            using (var headerResourceStream = entryAssembly.GetManifestResourceStream(GraphFile))
            using (var binaryReader = new BinaryReader(headerResourceStream))
            {
                uint nextIndex = magicNumber + 1;

                while (graphOffsets[nextIndex] == -1 && nextIndex < _picCount)
                {
                    nextIndex++;
                }

                if (graphOffsets[nextIndex] == -1)
                {
                    return new Picture();
                }

                int compressedLength = graphOffsets[nextIndex] - graphOffsets[magicNumber];
                headerResourceStream.Seek(graphOffsets[magicNumber], SeekOrigin.Begin);
                
                var compressedChunk = binaryReader.ReadBytes(compressedLength);

                var expandedLength = BitConverter.ToInt32(compressedChunk, 0);

                var expandedChunk = HuffmanExpand(compressedChunk, expandedLength, huffmanTree);

                return new Picture
                {
                    Width = picTable[magicNumber - _picStart].Width,
                    Height = picTable[magicNumber - _picStart].Height,
                    Textels = expandedChunk
                };
            }
        }

        private byte[] HuffmanExpand(byte[] compressedChunk, int expandedLength, HuffmanNode[] huffmanTree)
        {
            int root = 254;
            byte mask = 0x01;
            int currentPosition = 0;
            var node = huffmanTree[root];
            short nodeValue;
            var expandedChunk = new byte[expandedLength];

            var expandedPosition = 0;
            var currentByte = compressedChunk[currentPosition];

            while (true)
            {
                if ((currentByte & mask) == 0)
                {
                    nodeValue = node.Node0;
                }
                else
                {
                    nodeValue = node.Node1;
                }

                if (mask == 0x80) //masking byte
                {
                    currentPosition++;
                    currentByte = compressedChunk[currentPosition];
                    mask = 0x01;
                }
                else
                {
                    mask <<= 1;
                }

                if (nodeValue <= 0xFF)
                {
                    expandedChunk[expandedPosition] = (byte) nodeValue;
                    expandedPosition++;

                    node = huffmanTree[root];

                    if (expandedPosition == expandedLength)
                    {
                        break;
                    }
                }
                else
                {
                    node = huffmanTree[nodeValue - 256];
                }
            }

            return expandedChunk;
        }
    }
}
