using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Caster
{
    public struct VSwapChunkHeader
    {
        public uint Offset; //32 bits
        public short Length; //16 bits
    }

    public class SpriteLoader
    {
        private const string vSwapResource = "Caster.pics.VSWAP.WL6";

        public VSwapChunkHeader[] LoadVSwapHeader(out int spriteStart, out int soundStart)
        {
            spriteStart = 0;
            soundStart = 0;

            var entryAssembly = System.Reflection.Assembly.GetEntryAssembly();

            using (var vSwapResourceStream = entryAssembly.GetManifestResourceStream(vSwapResource))
            using (var binaryReader = new BinaryReader(vSwapResourceStream))
            {
                var numberOfChunks = binaryReader.ReadUInt16();
                spriteStart = binaryReader.ReadUInt16();
                soundStart = binaryReader.ReadUInt16();

                var headers = new VSwapChunkHeader[numberOfChunks];

                for (int i=0; i< numberOfChunks; i++)
                {
                    headers[i].Offset = binaryReader.ReadUInt32();
                }

                for (int i=0; i< numberOfChunks; i++)
                {
                    headers[i].Length = binaryReader.ReadInt16();
                }

                return headers;
            }
        }

        public byte[] ExtractTexture(uint magicNumber, VSwapChunkHeader[] headers, int spriteStart)
        {
            //if (magicNumber >= spriteStart)
            //{
            //    throw new ArgumentOutOfRangeException();
            //}

            var entryAssembly = System.Reflection.Assembly.GetEntryAssembly();

            using (var vSwapResourceStream = entryAssembly.GetManifestResourceStream(vSwapResource))
            using (var binaryReader = new BinaryReader(vSwapResourceStream))
            {
                vSwapResourceStream.Seek(headers[magicNumber].Offset, SeekOrigin.Begin);

                return binaryReader.ReadBytes(headers[magicNumber].Length);
            }
        }

        public byte[] ExtractSprite(uint magicNumber, VSwapChunkHeader[] headers, int spriteStart, int soundStart)
        {
            var startNumber = magicNumber + spriteStart;
            byte[] compressedChunk;
            ushort firstColumn, lastColumn;
            ushort[] columnOffsets;
            byte[] buffer = new byte[64 * 64];

            var entryAssembly = System.Reflection.Assembly.GetEntryAssembly();

            using (var headerResourceStream = entryAssembly.GetManifestResourceStream(vSwapResource))
            using (var binaryReader = new BinaryReader(headerResourceStream))
            {
                headerResourceStream.Seek(headers[startNumber].Offset, SeekOrigin.Begin);
                compressedChunk = binaryReader.ReadBytes(headers[startNumber].Length);

                firstColumn = (ushort)(compressedChunk[0] | (compressedChunk[1] << 8));
                lastColumn = (ushort)(compressedChunk[2] | (compressedChunk[3] << 8));

                columnOffsets = new ushort[lastColumn - firstColumn + 1];

                for (int i = 0; i <= lastColumn - firstColumn; i++)
                {
                    columnOffsets[i] = (ushort)(compressedChunk[4 + 2 * i] | (compressedChunk[4 + 2 * i + 1] << 8));
                }

                var columnOffsetReader = 0;

                for (ushort column = firstColumn; column <= lastColumn; column++)
                {
                    var drawingInstruction = columnOffsets[columnOffsetReader];
                    uint idx = 0;

                    while (compressedChunk[drawingInstruction + idx] != 0)
                    {
                        for (int row = compressedChunk[drawingInstruction + (idx + 2)] / 2; row < compressedChunk[drawingInstruction + idx] / 2; row++)
                        {
                            buffer[column + (63 - row) * 64] = compressedChunk[drawingInstruction + idx + 1 + row];

                        }
                        idx += 3;
                    }

                    columnOffsetReader++;
                }

                return buffer;
            }
        }
    }
}
