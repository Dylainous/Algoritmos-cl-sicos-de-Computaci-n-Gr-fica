using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Graficación_Lineas
{
    internal class Parametrico
    {
        public static void DibujarCircunferencia(Bitmap bmp, int xc, int yc, int r, Color color)
        {
            for (double ang = 0; ang <= 2 * Math.PI; ang += 0.01)
            {
                int x = (int)(xc + r * Math.Cos(ang));
                int y = (int)(yc + r * Math.Sin(ang));

                Plot(bmp, x, y, color);
            }
        }

        private static void Plot(Bitmap bmp, int x, int y, Color color)
        {
            if (x >= 0 && x < bmp.Width && y >= 0 && y < bmp.Height)
                bmp.SetPixel(x, y, color);
        }
    }
}
