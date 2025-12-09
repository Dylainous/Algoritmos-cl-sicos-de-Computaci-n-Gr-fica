using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;

namespace Graficación_Lineas
{
    internal class AlgoritmoCircunferencia
    {
        public static void DibujarCircunferencia(Bitmap bmp, int xc, int yc, int r, Color color)
        {
            int x = 0;
            int y = r;
            int d = 1 - r;  

            while (x <= y)
            {
                // Simetría de 8 lados
                Plot(bmp, xc + x, yc + y, color);
                Plot(bmp, xc - x, yc + y, color);
                Plot(bmp, xc + x, yc - y, color);
                Plot(bmp, xc - x, yc - y, color);

                Plot(bmp, xc + y, yc + x, color);
                Plot(bmp, xc - y, yc + x, color);
                Plot(bmp, xc + y, yc - x, color);
                Plot(bmp, xc - y, yc - x, color);

                x++;

                if (d < 0)
                {
                    d += 2 * x + 1;        
                }
                else
                {
                    y--;
                    d += 2 * (x - y) + 1;  
                }
            }
        }

        private static void Plot(Bitmap bmp, int x, int y, Color c)
        {
            if (x >= 0 && x < bmp.Width && y >= 0 && y < bmp.Height)
                bmp.SetPixel(x, y, c);
        }

    }
}
