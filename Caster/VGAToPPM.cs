using System;
using System.Drawing;
using System.IO;
using System.Text;

namespace Caster
{
    public enum ComposeType
    {
        Woven,
        Transpose,
        Flipped
    }

    public static class VGAToPPM
    {
        public static void WriteToFile(Picture picture, string outputFileName)
        {
            using (var file = new FileStream(outputFileName, FileMode.CreateNew))
                using (var binaryWriter = new BinaryWriter(file))
            {
                var introString = $"P6\n#This file follows the binary PPM Format from the Netpbm standard\n{picture.Width} {picture.Height}\n255\n";

                binaryWriter.Write(Encoding.ASCII.GetBytes(introString));

                for (int j = 0; j < picture.Height; j++)
                {
                    for (int i = 0; i < picture.Width; i++)
                    {
                        var realColor = WolfPalette.Palette[picture.Textels[ComposeWoven(picture.Width, picture.Height, i, j)]];

                        binaryWriter.Write(realColor.Red);
                        binaryWriter.Write(realColor.Green);
                        binaryWriter.Write(realColor.Blue);
                       // binaryWriter.Write(realColor.Alpha);
                    }
                }

                binaryWriter.Flush();
                binaryWriter.Close();
            }
        }

        public static void WritePng(Picture picture, string outputFileName, ComposeType composeType)
        {
            Func<int, int, int, int, int> composeFunc = null;

            switch (composeType)
            {
                case ComposeType.Transpose:
                    composeFunc = ComposeTranspose;
                    break;
                case ComposeType.Woven:
                    composeFunc = ComposeWoven;
                    break;
                case ComposeType.Flipped:
                    composeFunc = ComposeFlipped;
                    break;
            }

            Bitmap bitmap = new Bitmap(picture.Width, picture.Height);

            for (int j = 0; j < picture.Height; j++)
            {
                for (int i = 0; i < picture.Width; i++)
                {
                    var realColor = WolfPalette.Palette[picture.Textels[composeFunc.Invoke(picture.Width, picture.Height, i, j)]];

                    bitmap.SetPixel(i, j, Color.FromArgb(realColor.Red, realColor.Green, realColor.Blue));
                }
            }

            bitmap.Save(outputFileName, System.Drawing.Imaging.ImageFormat.Png);

        }

        private static int ComposeWoven(int width, int height, int i, int j)
        {
            return (j * (width >> 2) + (i >> 2)) + (i & 3) * (width >> 2) * height;
        }

        private static int ComposeTranspose(int width, int height, int i, int j)
        {
            return (i * height + j);
        }

        private static int ComposeFlipped(int width, int height, int i, int j)
        {
            return (height - 1 - j) * width + i;
        }
    }
}
