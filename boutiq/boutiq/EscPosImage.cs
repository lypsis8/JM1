using System;
using System.Collections.Generic;
using System.Drawing;

namespace V1
{
    public static class EscPosImage
    {
        public static byte[] FromBitmap(Bitmap bmp)
        {
            List<byte> data = new List<byte>();

            // Centrar
            data.Add(0x1B);
            data.Add(0x61);
            data.Add(0x01);

            // TAMAÑO DEL LOGO
            int newWidth = 250; // antes 567
            int newHeight = (bmp.Height * newWidth) / bmp.Width;

            bmp = new Bitmap(bmp, new Size(newWidth, newHeight));


            // Espaciado normal
            data.Add(0x1B);
            data.Add(0x33);
            data.Add(24);


            for (int y = 0; y < bmp.Height; y += 24)
            {
                data.Add(0x1B);
                data.Add(0x2A);
                data.Add(33);

                data.Add((byte)(bmp.Width % 256));
                data.Add((byte)(bmp.Width / 256));


                for (int x = 0; x < bmp.Width; x++)
                {
                    for (int k = 0; k < 3; k++)
                    {
                        byte slice = 0;

                        for (int b = 0; b < 8; b++)
                        {
                            int yy = y + (k * 8) + b;

                            if (yy >= bmp.Height)
                                continue;


                            Color c = bmp.GetPixel(x, yy);

                            int gris = (c.R + c.G + c.B) / 3;


                            if (gris < 160)
                                slice |= (byte)(1 << (7 - b));
                        }

                        data.Add(slice);
                    }
                }

                data.Add(0x0A);
            }


            // Quitar centrado para texto
            data.Add(0x1B);
            data.Add(0x61);
            data.Add(0x00);


            return data.ToArray();
        }
    }
}