using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Graficación_Lineas
{
    internal class AlgoritmoWU
    {
        public struct PixelWu
        {
            public int X;
            public int Y;
            public float Intensidad;

            public PixelWu(int x, int y, float intensidad)
            {
                X = x;
                Y = y;
                Intensidad = intensidad;
            }
        }

        public static List<PixelWu> GenerarLineaWu(int x1, int y1, int x2, int y2)
        {
            List<PixelWu> pixeles = new List<PixelWu>();

            bool steep = Math.Abs(y2 - y1) > Math.Abs(x2 - x1);

            if (steep)
            {
                (x1, y1) = (y1, x1);
                (x2, y2) = (y2, x2);
            }

            if (x1 > x2)
            {
                (x1, x2) = (x2, x1);
                (y1, y2) = (y2, y1);
            }

            float dx = x2 - x1;
            float dy = y2 - y1;

            float gradient = (dx == 0) ? 0 : dy / dx;

            float y = y1;

            for (int x = x1; x <= x2; x++)
            {
                int yInt = (int)Math.Floor(y);
                float intensidad = 1 - (y - yInt);

                if (steep)
                    pixeles.Add(new PixelWu(yInt, x, intensidad));
                else
                    pixeles.Add(new PixelWu(x, yInt, intensidad));

                if (steep)
                    pixeles.Add(new PixelWu(yInt + 1, x, 1 - intensidad));
                else
                    pixeles.Add(new PixelWu(x, yInt + 1, 1 - intensidad));

                y += gradient;
            }

            return pixeles;
        }
    }
}

