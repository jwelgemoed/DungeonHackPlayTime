using System;
using System.Collections.Generic;
using System.IO;

namespace Doom
{
    public class Header
    {
        public string Identification { get; set; }
        public int NumberOfLumps { get; set; }
        public int InfoTableOffset { get;set; }
    }

    public class Directory
    {
        public int FilePosition { get; set; }
        public int Size { get; set; }
        public string Name { get;set; }
    }

    public class WadReader
    {
        public string WADType { get;set; } //IWAD or PWAD 

        public Header ReadHeader(string filePath)
        {
            var fileBytes = File.ReadAllBytes(filePath);

            var wadType = fileBytes[0..3].ToString();
            var numberOfLumps = Convert.ToInt32(fileBytes[4..7]);
            var infoTableOffset = Convert.ToInt32(fileBytes[8..11]);

            return new Header
            {
                Identification = wadType,
                NumberOfLumps = numberOfLumps,
                InfoTableOffset = infoTableOffset
            };
        }

        public List<Directory> ReadDirectory(string filePath, int numberOfLumps)
        {
            var fileBytes = File.ReadAllBytes(filePath);
            var directoryEntries = new List<Directory>();
            var directoryOffSet = 12;

            for (int i=0; i<numberOfLumps; i++)
            {
                var startPosition = directoryOffSet+(i*16);
                var filePosition = fileBytes[startPosition..(startPosition+3)];

                var sizePosition = startPosition + 4;
                var size = fileBytes[sizePosition + (sizePosition+3)];

                var namePosition = sizePosition + 4;
                var name = fileBytes[namePosition + (namePosition+8)];

                directoryEntries.Add(new Directory
                {
                    FilePosition = Convert.ToInt32(filePosition),
                    Size = Convert.ToInt32(size),
                    Name = name.ToString()
                });
            }

            return directoryEntries;
        }

        public void ReadLump(string filePath, Directory entry)
        {
            var fileBytes = File.ReadAllBytes(filePath);

            var lumpData = fileBytes[entry.FilePosition..(entry.FilePosition+entry.Size-1)];
        }
    }
}