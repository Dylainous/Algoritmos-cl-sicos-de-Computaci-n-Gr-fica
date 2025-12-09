using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Graficación_Lineas
{
    internal class Explicita
    {
        public static void DibujarCircunferencia(Bitmap bmp, int xc, int yc, int r, Color color)
        {
            for (int x = -r; x <= r; x++)
            {
                int y = (int)Math.Round(Math.Sqrt(r * r - x * x));

                // Simetrías
                Plot(bmp, xc + x, yc + y, color);
                Plot(bmp, xc + x, yc - y, color);
            }

            for (int y = -r; y <= r; y++)
            {
                int x = (int)Math.Round(Math.Sqrt(r * r - y * y));

                // Simetrías
                Plot(bmp, xc + x, yc + y, color);
                Plot(bmp, xc - x, yc + y, color);
            }
        }

        private static void Plot(Bitmap bmp, int x, int y, Color color)
        {
            if (x >= 0 && x < bmp.Width && y >= 0 && y < bmp.Height)
                bmp.SetPixel(x, y, color);
        }
    }
}
