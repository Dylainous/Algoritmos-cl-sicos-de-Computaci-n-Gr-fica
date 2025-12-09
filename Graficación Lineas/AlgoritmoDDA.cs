using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Graficación_Lineas
{
    internal class AlgoritmoDDA
    {
        public static List<Point> GenerarLineaDDA(int x1, int y1, int x2, int y2)
        {
            List<Point> pixeles = new List<Point>();

            int dx = x2 - x1;
            int dy = y2 - y1;

            int pasos = Math.Abs(dx) > Math.Abs(dy) ? Math.Abs(dx) : Math.Abs(dy);

            float xIncremento = dx / (float)pasos;
            float yIncremento = dy / (float)pasos;

            float x = x1;
            float y = y1;

            pixeles.Add(new Point((int)Math.Round(x), (int)Math.Round(y)));

            for (int i = 0; i < pasos; i++)
            {
                x += xIncremento;
                y += yIncremento;
                pixeles.Add(new Point((int)Math.Round(x), (int)Math.Round(y)));
            }

            return pixeles;
        }
    }
}
