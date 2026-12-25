using System.Drawing;

namespace Caster
{
    public class RGB
    {
        public byte Red { get; set; }
        public byte Green { get; set; }
        public byte Blue { get; set; }
        public byte Alpha { get; private set; }

        public RGB(byte red, byte green, byte blue)
        {
            Red = (byte) (red * 255 / 63);
            Green = (byte) (green * 255 / 63);
            Blue = (byte) (blue * 255 / 63);
            Alpha = (byte) 0xFF;
        }
    }

    public static class WolfPalette
    {
        public static RGB[] Palette = new[]
        {
            new RGB(  0,  0,  0), new RGB(  0,  0, 42), new RGB(  0, 42,  0), new RGB(  0, 42, 42), new RGB( 42,  0,  0),
            new RGB( 42,  0, 42), new RGB( 42, 21,  0), new RGB( 42, 42, 42), new RGB( 21, 21, 21), new RGB( 21, 21, 63),
            new RGB( 21, 63, 21), new RGB( 21, 63, 63), new RGB( 63, 21, 21), new RGB( 63, 21, 63), new RGB( 63, 63, 21),
            new RGB( 63, 63, 63), new RGB( 59, 59, 59), new RGB( 55, 55, 55), new RGB( 52, 52, 52), new RGB( 48, 48, 48),
            new RGB( 45, 45, 45), new RGB( 42, 42, 42), new RGB( 38, 38, 38), new RGB( 35, 35, 35), new RGB( 31, 31, 31),
            new RGB( 28, 28, 28), new RGB( 25, 25, 25), new RGB( 21, 21, 21), new RGB( 18, 18, 18), new RGB( 14, 14, 14),
            new RGB( 11, 11, 11), new RGB(  8,  8,  8), new RGB( 63,  0,  0), new RGB( 59,  0,  0), new RGB( 56,  0,  0),
            new RGB( 53,  0,  0), new RGB( 50,  0,  0), new RGB( 47,  0,  0), new RGB( 44,  0,  0), new RGB( 41,  0,  0),
            new RGB( 38,  0,  0), new RGB( 34,  0,  0), new RGB( 31,  0,  0), new RGB( 28,  0,  0), new RGB( 25,  0,  0),
            new RGB( 22,  0,  0), new RGB( 19,  0,  0), new RGB( 16,  0,  0), new RGB( 63, 54, 54), new RGB( 63, 46, 46),
            new RGB( 63, 39, 39), new RGB( 63, 31, 31), new RGB( 63, 23, 23), new RGB( 63, 16, 16), new RGB( 63,  8,  8),
            new RGB( 63,  0,  0), new RGB( 63, 42, 23), new RGB( 63, 38, 16), new RGB( 63, 34,  8), new RGB( 63, 30,  0),
            new RGB( 57, 27,  0), new RGB( 51, 24,  0), new RGB( 45, 21,  0), new RGB( 39, 19,  0), new RGB( 63, 63, 54),
            new RGB( 63, 63, 46), new RGB( 63, 63, 39), new RGB( 63, 63, 31), new RGB( 63, 62, 23), new RGB( 63, 61, 16),
            new RGB( 63, 61,  8), new RGB( 63, 61,  0), new RGB( 57, 54,  0), new RGB( 51, 49,  0), new RGB( 45, 43,  0),
            new RGB( 39, 39,  0), new RGB( 33, 33,  0), new RGB( 28, 27,  0), new RGB( 22, 21,  0), new RGB( 16, 16,  0),
            new RGB( 52, 63, 23), new RGB( 49, 63, 16), new RGB( 45, 63,  8), new RGB( 40, 63,  0), new RGB( 36, 57,  0),
            new RGB( 32, 51,  0), new RGB( 29, 45,  0), new RGB( 24, 39,  0), new RGB( 54, 63, 54), new RGB( 47, 63, 46),
            new RGB( 39, 63, 39), new RGB( 32, 63, 31), new RGB( 24, 63, 23), new RGB( 16, 63, 16), new RGB(  8, 63,  8),
            new RGB(  0, 63,  0), new RGB(  0, 63,  0), new RGB(  0, 59,  0), new RGB(  0, 56,  0), new RGB(  0, 53,  0),
            new RGB(  1, 50,  0), new RGB(  1, 47,  0), new RGB(  1, 44,  0), new RGB(  1, 41,  0), new RGB(  1, 38,  0),
            new RGB(  1, 34,  0), new RGB(  1, 31,  0), new RGB(  1, 28,  0), new RGB(  1, 25,  0), new RGB(  1, 22,  0),
            new RGB(  1, 19,  0), new RGB(  1, 16,  0), new RGB( 54, 63, 63), new RGB( 46, 63, 63), new RGB( 39, 63, 63),
            new RGB( 31, 63, 62), new RGB( 23, 63, 63), new RGB( 16, 63, 63), new RGB(  8, 63, 63), new RGB(  0, 63, 63),
            new RGB(  0, 57, 57), new RGB(  0, 51, 51), new RGB(  0, 45, 45), new RGB(  0, 39, 39), new RGB(  0, 33, 33),
            new RGB(  0, 28, 28), new RGB(  0, 22, 22), new RGB(  0, 16, 16), new RGB( 23, 47, 63), new RGB( 16, 44, 63),
            new RGB(  8, 42, 63), new RGB(  0, 39, 63), new RGB(  0, 35, 57), new RGB(  0, 31, 51), new RGB(  0, 27, 45),
            new RGB(  0, 23, 39), new RGB( 54, 54, 63), new RGB( 46, 47, 63), new RGB( 39, 39, 63), new RGB( 31, 32, 63),
            new RGB( 23, 24, 63), new RGB( 16, 16, 63), new RGB(  8,  9, 63), new RGB(  0,  1, 63), new RGB(  0,  0, 63),
            new RGB(  0,  0, 59), new RGB(  0,  0, 56), new RGB(  0,  0, 53), new RGB(  0,  0, 50), new RGB(  0,  0, 47),
            new RGB(  0,  0, 44), new RGB(  0,  0, 41), new RGB(  0,  0, 38), new RGB(  0,  0, 34), new RGB(  0,  0, 31),
            new RGB(  0,  0, 28), new RGB(  0,  0, 25), new RGB(  0,  0, 22), new RGB(  0,  0, 19), new RGB(  0,  0, 16),
            new RGB( 10, 10, 10), new RGB( 63, 56, 13), new RGB( 63, 53,  9), new RGB( 63, 51,  6), new RGB( 63, 48,  2),
            new RGB( 63, 45,  0), new RGB( 45,  8, 63), new RGB( 42,  0, 63), new RGB( 38,  0, 57), new RGB( 32,  0, 51),
            new RGB( 29,  0, 45), new RGB( 24,  0, 39), new RGB( 20,  0, 33), new RGB( 17,  0, 28), new RGB( 13,  0, 22),
            new RGB( 10,  0, 16), new RGB( 63, 54, 63), new RGB( 63, 46, 63), new RGB( 63, 39, 63), new RGB( 63, 31, 63),
            new RGB( 63, 23, 63), new RGB( 63, 16, 63), new RGB( 63,  8, 63), new RGB( 63,  0, 63), new RGB( 56,  0, 57),
            new RGB( 50,  0, 51), new RGB( 45,  0, 45), new RGB( 39,  0, 39), new RGB( 33,  0, 33), new RGB( 27,  0, 28),
            new RGB( 22,  0, 22), new RGB( 16,  0, 16), new RGB( 63, 58, 55), new RGB( 63, 56, 52), new RGB( 63, 54, 49),
            new RGB( 63, 53, 47), new RGB( 63, 51, 44), new RGB( 63, 49, 41), new RGB( 63, 47, 39), new RGB( 63, 46, 36),
            new RGB( 63, 44, 32), new RGB( 63, 41, 28), new RGB( 63, 39, 24), new RGB( 60, 37, 23), new RGB( 58, 35, 22),
            new RGB( 55, 34, 21), new RGB( 52, 32, 20), new RGB( 50, 31, 19), new RGB( 47, 30, 18), new RGB( 45, 28, 17),
            new RGB( 42, 26, 16), new RGB( 40, 25, 15), new RGB( 39, 24, 14), new RGB( 36, 23, 13), new RGB( 34, 22, 12),
            new RGB( 32, 20, 11), new RGB( 29, 19, 10), new RGB( 27, 18,  9), new RGB( 23, 16,  8), new RGB( 21, 15,  7),
            new RGB( 18, 14,  6), new RGB( 16, 12,  6), new RGB( 14, 11,  5), new RGB( 10,  8,  3), new RGB( 24,  0, 25),
            new RGB(  0, 25, 25), new RGB(  0, 24, 24), new RGB(  0,  0,  7), new RGB(  0,  0, 11), new RGB( 12,  9,  4),
            new RGB( 18,  0, 18), new RGB( 20,  0, 20), new RGB(  0,  0, 13), new RGB(  7,  7,  7), new RGB( 19, 19, 19),
            new RGB( 23, 23, 23), new RGB( 16, 16, 16), new RGB( 12, 12, 12), new RGB( 13, 13, 13), new RGB( 54, 61, 61),
            new RGB( 46, 58, 58), new RGB( 39, 55, 55), new RGB( 29, 50, 50), new RGB( 18, 48, 48), new RGB(  8, 45, 45),
            new RGB(  8, 44, 44), new RGB(  0, 41, 41), new RGB(  0, 38, 38), new RGB(  0, 35, 35), new RGB(  0, 33, 33),
            new RGB(  0, 31, 31), new RGB(  0, 30, 30), new RGB(  0, 29, 29), new RGB(  0, 28, 28), new RGB(  0, 27, 27),
            new RGB( 38,  0, 34)
        };
    }
}
