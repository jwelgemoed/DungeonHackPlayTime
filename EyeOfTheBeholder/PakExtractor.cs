using System;
using System.IO;

class PAKFileExtractor
{
    private void Main2()
    {
        string PAKFile = @"C:\git\DungeonHackPlayTime - Copy\EyeOfTheBeholder\DataPak\EOBDATA3.PAK";
        string ExportFolder = @"C:\git\DungeonHackPlayTime - Copy\EyeOfTheBeholder\DataPak\Extracted";

        using (FileStream fileStream = new FileStream(PAKFile, FileMode.Open, FileAccess.Read))
        {
            BinaryReader reader = new BinaryReader(fileStream);

            uint[] FileStart = new uint[1000];
            string[] FileName = new string[1000];
            uint Position;
            char Char;
            uint FileCount = 0;
            uint FileNo;
            ulong FileSize;
            uint ByteNo;

            // Loop through the header.
            do
            {
                // 4-byte file start position.
                FileStart[FileCount] = reader.ReadUInt32();

                Position = (uint)reader.BaseStream.Position;

                // Trap for version 2 and 3 PAK files.
                if (FileStart[FileCount] == 0)
                {
                    break;
                }
                else
                {
                    // Trap for version 1 PAK files.
                    if ((Position - 1) == FileStart[0])
                    {
                        FileCount++;
                        break;
                    }
                    else
                    {
                        // Read the file name until we hit a null.
                        FileName[FileCount] = "";
                        do
                        {
                            Char = Convert.ToChar(reader.ReadByte());
                            if (Char != '\0')
                            {
                                FileName[FileCount] += Char;
                            }
                        } while (Char != '\0');

                        FileCount++;
                    }
                }
            } while (true);

            FileCount--;

            Directory.CreateDirectory(ExportFolder);

            for (FileNo = 0; FileNo <= FileCount; FileNo++)
            {
                // Read the previous file from the PAK.

                // Get the file size.
                if (FileNo == FileCount)
                {
                    // Trap for version 1 and 2 PAK files.
                    FileSize = (ulong)(reader.BaseStream.Length - FileStart[FileNo]);
                }
                else
                {
                    FileSize = FileStart[FileNo + 1] - FileStart[FileNo];
                }

                Console.WriteLine($"{FileNo + 1}) File: {FileName[FileNo]} Offset: {FileStart[FileNo]} Size: {FileSize}");

                // Trap for version 3 PAK files.
                if (FileSize > 0)
                {
                    // Create a buffer to store the next file.
                    byte[] FileData = new byte[FileSize];

                    // Load the file from the PAK into the buffer.
                    reader.BaseStream.Seek(FileStart[FileNo] + 1, SeekOrigin.Begin);
                    reader.Read(FileData, 0, (int)FileSize);

                    // Save the buffer to the export folder.
                    using (FileStream outputFileStream = new FileStream(Path.Combine(ExportFolder, FileName[FileNo]), FileMode.Create, FileAccess.Write))
                    {
                        outputFileStream.Write(FileData, 0, FileData.Length);
                    }
                }
            }

            Console.WriteLine("Finished.");
        }
    }
}