using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Caster
{
    [StructLayout(LayoutKind.Sequential, Size = 402)]
    public struct MapFileType
    {
        [MarshalAs(UnmanagedType.U2)]
        public ushort RLEWtag;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 100, ArraySubType = UnmanagedType.U4)]
        public uint[] headeroffsets;
        //[MarshalAs(UnmanagedType.ByValArray, SizeConst = 0)]
        //public byte[] tileInfo;
    }

    public struct MapType
    {
        public uint offPlane0;
        public uint offPlane1;
        public uint offPlane2;
        public ushort lenPlane0;
        public ushort lenPlane1;
        public ushort lenPlane2;
        public ushort width;
        public ushort height;
        public string name;
    }

    public class MapLoader
    {
        private const string mapHeaderResource = "Caster.maps.MAPHEAD.WL6";
        private const string gameMapsResource = "Caster.maps.GAMEMAPS.WL6";

        public void PrintMapNames2(int level)
        {
            var mapFileHeaders = GetMapHeaderOffsets();
            var mapType = GetMapTypeInformation(mapFileHeaders);

            var mapTextures = LoadMapBackground(mapType[level], mapFileHeaders.RLEWtag, 0);
            var mapItems = LoadMapBackground(mapType[level], mapFileHeaders.RLEWtag, 1);

            Console.Clear();

            for (var x = 0; x < 64; x++)
            {
                for (var y = 0; y < 64; y++)
                {
                    int position = (y * 64) + x;

                    var value = mapTextures[position];
                    var item = mapItems[position];

                    Console.ForegroundColor = (ConsoleColor) (value % 12) + 1;

                    if (item == 0)
                    {
                        var hexStringValue = value.ToString("X2");

                        Console.Write(hexStringValue);
                    }
                    else
                    {
                        var hexStringValue = item.ToString("X2");
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.Write(hexStringValue);

                    }

                }
                Console.WriteLine();
            }

            Console.WriteLine("Press enter to exit.");

            Console.ReadLine();
        }

        public void PrintMapToFile()
        {
            var mapFileHeaders = GetMapHeaderOffsets();
            var mapType = GetMapTypeInformation(mapFileHeaders);

            var mapTextures = LoadMapBackground(mapType[0], mapFileHeaders.RLEWtag, 0);

            for (int i = 0; i < 100; i++)
            {
                var fileName = $"c:\\temp\\Wolf3dMaps\\map-{i}.txt";

                using (var fileStream = new FileStream(fileName, FileMode.Create))
                using (var binaryWriter = new BinaryWriter(fileStream))
                {
                    for (var x = 0; x < 64; x++)
                    {
                        for (var y = 0; y < 64; y++)
                        {
                            int position = (y * 64) + x;

                            var value = mapTextures[position];
                            var hexStringValue = value.ToString("X2");

                            binaryWriter.Write(Encoding.ASCII.GetBytes(hexStringValue));

                        }
                        binaryWriter.Write("\n");
                    }
                }
            }
        }

        public Map[,] GetMap(int level)
        {
            var mapFileHeaders = GetMapHeaderOffsets();
            var mapType = GetMapTypeInformation(mapFileHeaders);

            var mapTextures = LoadMapBackground(mapType[level], mapFileHeaders.RLEWtag, 0);
            var mapItems = LoadMapBackground(mapType[level], mapFileHeaders.RLEWtag, 1);

            var translatedMap = new Map[mapType[level].width, mapType[level].height];

            for (var x = 0; x < mapType[level].width; x++)
            {
                for (var y = 0; y < mapType[level].height; y++)
                {
                    int position = (y * mapType[level].width) + x;

                    translatedMap[x, y] = new Map()
                    {
                        Texture = (int)mapTextures[position],
                        Item = mapItems[position]
                    };
                }
            }

            return translatedMap;
        }

        private MapFileType GetMapHeaderOffsets()
        {
            var entryAssembly = System.Reflection.Assembly.GetEntryAssembly();

            using (var headerResourceStream = entryAssembly.GetManifestResourceStream(mapHeaderResource))
            using (var binaryReader = new BinaryReader(headerResourceStream))
            {
                var mapFileType = new MapFileType()
                {
                    headeroffsets = new uint[100],
                };

                mapFileType.RLEWtag = binaryReader.ReadUInt16();

                for (int i = 0; i < 100; i++)
                {
                    mapFileType.headeroffsets[i] = binaryReader.ReadUInt32();
                }

                return mapFileType;
            }
        }

        private MapType[] GetMapTypeInformation(MapFileType headerInfo)
        {
            var entryAssembly = System.Reflection.Assembly.GetEntryAssembly();
            var mapType = new MapType[100];

            using (var headerResourceStream = entryAssembly.GetManifestResourceStream(gameMapsResource))
            using (var binaryReader = new BinaryReader(headerResourceStream))
            {
                for (int i = 0; i < 100; i++)
                {
                    var offset = headerInfo.headeroffsets[i];

                    headerResourceStream.Seek(offset, SeekOrigin.Begin);

                    mapType[i].offPlane0 = binaryReader.ReadUInt32();
                    mapType[i].offPlane1 = binaryReader.ReadUInt32();
                    mapType[i].offPlane2 = binaryReader.ReadUInt32();
                    mapType[i].lenPlane0 = binaryReader.ReadUInt16();
                    mapType[i].lenPlane1 = binaryReader.ReadUInt16();
                    mapType[i].lenPlane2 = binaryReader.ReadUInt16();
                    mapType[i].width = binaryReader.ReadUInt16();
                    mapType[i].height = binaryReader.ReadUInt16();
                    mapType[i].name = Encoding.ASCII.GetString(binaryReader.ReadBytes(16)).Replace("\0", "");
                }

                return mapType;
            }
        }


        private ushort[] LoadMapBackground(MapType mapType, ushort rlewTag, int level)
        {
            uint offset;
            ushort length;

            if (level == 0)
            {
                offset = mapType.offPlane0;
                length = mapType.lenPlane0;
            }
            else
            {
                offset = mapType.offPlane1;
                length = mapType.lenPlane1;
            }

            var width = mapType.width;
            var height = mapType.height;

            var entryAssembly = System.Reflection.Assembly.GetEntryAssembly();

            using (var headerResourceStream = entryAssembly.GetManifestResourceStream(gameMapsResource))
            using (var binaryReader = new BinaryReader(headerResourceStream))
            {
                headerResourceStream.Seek(offset, SeekOrigin.Begin);
                var carmackBuffer = new byte[length];

                carmackBuffer = binaryReader.ReadBytes(length);

                //for (int i=0; i<(length / 2); i++)
                //{
                //    carmackBuffer[i] = binaryReader.ReadUInt16();
                //}

                var decompressedCarmackBuffer = CarmackExpand(carmackBuffer);
                return RLEWDecompression(decompressedCarmackBuffer, mapType, rlewTag);
            }
        }

        /// <summary>
        /// Implementation of Carmack expansion: http://www.shikadi.net/moddingwiki/Carmack_compression
        /// </summary>
        /// <param name="carmackBuffer"></param>
        private byte[] CarmackExpand(byte[] carmackBuffer)
        {
            byte nearPointer = 0xA7;
            byte farPointer = 0xA8;

            var rlewCompressedLength = BitConverter.ToInt16(carmackBuffer, 0); //number of bytes in compressed carmackBuffer
            var newBuffer = new byte[(rlewCompressedLength)]; //buffer for uncompressed data.
            
            int currentPosition = 2;
            int positionInNewBuffer = 0;
            var length = carmackBuffer.Length;

            while (currentPosition < length)
            {
                var currentByte = carmackBuffer[currentPosition];

                if (currentByte == nearPointer)
                {
                    int numberOfBytesInSequence = carmackBuffer[currentPosition - 1] * 2;

                    if (numberOfBytesInSequence == 0)
                    {
                        newBuffer[positionInNewBuffer] = currentByte;
                        positionInNewBuffer++;
                        currentPosition++;
                        break;
                    }

                    int numberOfBytesToSequence = carmackBuffer[currentPosition + 1] * 2;

                    //Copy word
                    var startPosition = positionInNewBuffer - numberOfBytesToSequence;

                    for (int i = 0; i < numberOfBytesInSequence; i++)
                    {
                        newBuffer[positionInNewBuffer] = newBuffer[startPosition + i];
                        positionInNewBuffer++;
                    }

                    currentPosition += 2;
                }
                else if (currentByte == farPointer)
                {
                    int numberOfBytesInSequence = carmackBuffer[currentPosition - 1] * 2;

                    if (numberOfBytesInSequence == 0)
                    {
                        newBuffer[positionInNewBuffer] = currentByte;
                        positionInNewBuffer++;
                        currentPosition++;
                        break;
                    }

                    var startPosition = BitConverter.ToInt16(carmackBuffer, currentPosition + 1) * 2;

                    for (int i = 0; i < numberOfBytesInSequence; i++)
                    {
                        newBuffer[positionInNewBuffer] = newBuffer[startPosition + i];
                        positionInNewBuffer++;
                    }

                    currentPosition += 3;
                }
                else
                {
                    if ((currentPosition + 1) == length)
                    {
                        newBuffer[positionInNewBuffer] = currentByte;
                        positionInNewBuffer++;
                    }
                    else
                    {
                        var nextByte = carmackBuffer[currentPosition + 1];

                        if (nextByte != nearPointer && nextByte != farPointer)
                        {
                            newBuffer[positionInNewBuffer] = currentByte;
                            positionInNewBuffer++;
                        }
                    }
                    
                    currentPosition++;
                }
            }

            return newBuffer;
        }

        private ushort[] RLEWDecompression(byte[] inputBuffer, MapType mapType, ushort rlewTag)
        {
            var finalLength = mapType.width * mapType.height;
            var newBuffer = new ushort[finalLength+1];
            int positionInExpandedBuffer = 0;
            int currentPosition = 2; //in bytes that's why everything is in multiple of 2's.

            while (positionInExpandedBuffer < finalLength)
            {
                var currentWord = BitConverter.ToUInt16(inputBuffer, currentPosition);

                if (currentWord == rlewTag)
                {
                    var numberOfCopies = BitConverter.ToUInt16(inputBuffer, currentPosition + 2);
                    var wordToCopy = BitConverter.ToUInt16(inputBuffer, currentPosition + 4);

                    for (int i = 0; i < numberOfCopies; i++)
                    {
                        newBuffer[positionInExpandedBuffer] = wordToCopy;
                        positionInExpandedBuffer++;
                    }

                    currentPosition += 6;
                }
                else
                {
                    newBuffer[positionInExpandedBuffer] = currentWord;

                    positionInExpandedBuffer++;
                    currentPosition += 2;
                }
            }

            return newBuffer;
        }
    }
}
