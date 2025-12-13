using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Graficación_Lineas
{
    internal class AlgoritmoCircleDDA
    {
        public struct Punto
        {
            public int X;
            public int Y;

            public Punto(int x, int y)
            {
                X = x;
                Y = y;
            }
        }

        public static void Dibujar(Bitmap bmp, int xc, int yc, int r, Color color)
        {
            double x = r;
            double y = 0;
            double step = 1.0 / r;      // Incremento angular
            double theta = 0;

            while (theta <= 2 * Math.PI)
            {
                int px = (int)Math.Round(xc + r * Math.Cos(theta));
                int py = (int)Math.Round(yc + r * Math.Sin(theta));

                Plot(bmp, px, py, color);

                theta += step;
            }
        }

        public static List<Punto> ObtenerPasos(int xc, int yc, int r)
        {
            List<Punto> puntos = new List<Punto>();

            double step = 1.0 / r;      // Incremento angular
            double theta = 0;

            while (theta <= 2 * Math.PI)
            {
                int px = (int)Math.Round(xc + r * Math.Cos(theta));
                int py = (int)Math.Round(yc + r * Math.Sin(theta));

                puntos.Add(new Punto(px, py));

                theta += step;
            }

            return puntos;
        }

        private static void Plot(Bitmap bmp, int x, int y, Color color)
        {
            if (x >= 0 && x < bmp.Width && y >= 0 && y < bmp.Height)
                bmp.SetPixel(x, y, color);
        }
    }
}
