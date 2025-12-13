using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Graficación_Lineas
{
    internal class AlgoritmoCircunferenciaExplicita
    {
        public static List<Point[]> GenerarPasos(int xc, int yc, int r)
        {
            List<Point[]> pasos = new List<Point[]>();

            // Primera barrida: x
            for (int x = -r; x <= r; x++)
            {
                int y = (int)Math.Round(Math.Sqrt(r * r - x * x));

                Point[] pts = new Point[]
                {
                new Point(xc + x, yc + y),
                new Point(xc + x, yc - y),
                new Point(xc - x, yc + y),
                new Point(xc - x, yc - y)
                };

                pasos.Add(pts);
            }

            // Segunda barrida: y
            for (int y = -r; y <= r; y++)
            {
                int x = (int)Math.Round(Math.Sqrt(r * r - y * y));

                Point[] pts = new Point[]
                {
                new Point(xc + x, yc + y),
                new Point(xc + x, yc - y),
                new Point(xc - x, yc + y),
                new Point(xc - x, yc - y)
                };

                pasos.Add(pts);
            }

            return pasos;
        }
    }
}
