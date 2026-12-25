using System.Reflection;
using System.Text;

namespace EyeOfTheBeholder
{
    public class FileExtractor
    {
        private const string outputLocation = @"c:\temp\eob";

        static void Main(string[] args)
        {
            var fileList = new[] { "EYE" };//"EOBDATA1", "EOBDATA2", "EOBDATA3", "EOBDATA4", "EOBDATA4", "EOBDATA5", "EOBDATA6", "EYE" };

            foreach (var inputFile in fileList)
            {
                var fileHeaders = ReadInputFileHeadersFromEmbeddedResource(inputFile);

                foreach (var fileHeader in fileHeaders)
                {
                    Console.WriteLine($"Extracting file {fileHeader.FileName}");
                    var fileBuffer = ReadFileFromEmbeddedResource(inputFile, fileHeader);

                    File.WriteAllBytes($"{outputLocation}\\{fileHeader.FileName}", fileBuffer);
                }
            }
        }

        private static byte[] ReadFileFromEmbeddedResource(string inputFile, FileHeader fileHeader)
        {
            var assembly = Assembly.GetExecutingAssembly();
            var resourceName = $"EyeOfTheBeholder.DataPak.{inputFile}.PAK";

            using Stream stream = assembly.GetManifestResourceStream(resourceName);

            stream.Seek(fileHeader.Offset, SeekOrigin.Begin);

            var fileBuffer = new byte[fileHeader.Length];

            stream.Read(fileBuffer, 0, (int)fileHeader.Length);

            return fileBuffer;
        }

        private static List<FileHeader> ReadInputFileHeadersFromEmbeddedResource(string inputFile)
        {
            var assembly = Assembly.GetExecutingAssembly();
            var resourceName = $"EyeOfTheBeholder.DataPak.{inputFile}.PAK";

            using Stream stream = assembly.GetManifestResourceStream(resourceName);
            uint fileSize = (uint)stream.Length;
            int offset = 0;
            var buffer = new byte[4];
            var fileHeaders = new List<FileHeader>();

            while (true)
            {
                stream.ReadExactly(buffer, offset, 4);

                if (!IsLittleEndian)
                {
                    buffer = buffer.Reverse().ToArray();
                }

                var fileOffset = BitConverter.ToInt32(buffer);

                if (fileOffset >= fileSize || fileOffset < 0) //End of headers
                {
                    break;
                }

                var eofFileName = false;
                var fileNameBuffer = "";

                while (!eofFileName)
                {
                    var letter = Encoding.ASCII.GetChars(new byte[] { (byte)stream.ReadByte() })[0];//(char)stream.ReadByte();

                    if (letter == 0)
                    {
                        eofFileName = true;
                        break;
                    }

                    fileNameBuffer += letter;
                }

                fileHeaders.Add(
                    new FileHeader
                    {
                        Offset = fileOffset,
                        FileName = fileNameBuffer
                    });
            }

            for (int i = 0; i<fileHeaders.Count-1; i++) 
            {
                fileHeaders[i].Length = fileHeaders[i + 1].Offset - fileHeaders[i].Offset;
            }

            fileHeaders[fileHeaders.Count - 1].Length = fileSize - fileHeaders[fileHeaders.Count - 1].Offset;

            return fileHeaders;
        }

        private static bool IsLittleEndian => BitConverter.IsLittleEndian;

        private Int16 ByteSwap16(Int16 inValue)
        {
            return (Int16)(
              ((inValue & 0xFF) << 8) |
              ((inValue >> 8) & 0xFF)
              );
        }

        private Int32 ByteSwap32(Int32 inValue)
        {
            return (Int32)(
              ((inValue & 0xFF) << 24) |
              ((inValue & 0xFF00) << 8) |
              ((inValue & 0xFF0000) >> 8) |
              ((inValue >> 24) & 0xFF)
              );
        }
    }

    public class FileHeader
    {
        public int Offset { get; set; } = 0;
        public long Length { get; set; } 
        public string FileName { get; set; } = default!;
    }
}
