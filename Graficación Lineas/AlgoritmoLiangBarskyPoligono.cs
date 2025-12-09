using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Graficación_Lineas
{
    internal class AlgoritmoLiangBarskyPoligono
    {
        public static List<PointF> RecortarPoligono(List<PointF> poligono, ClipWindow w)
        {
            List<PointF> resultado = new List<PointF>();

            for (int i = 0; i < poligono.Count; i++)
            {
                PointF p0 = poligono[i];
                PointF p1 = poligono[(i + 1) % poligono.Count];

                List<PointF> clippedSeg = RecortarSegmento(p0, p1, w);

                foreach (var p in clippedSeg)
                    resultado.Add(p);
            }

            return resultado;
        }

        private static List<PointF> RecortarSegmento(PointF p0, PointF p1, ClipWindow w)
        {
            float x0 = p0.X, y0 = p0.Y;
            float x1 = p1.X, y1 = p1.Y;

            float dx = x1 - x0;
            float dy = y1 - y0;

            float u1 = 0.0f;
            float u2 = 1.0f;

            bool aceptar = ClipPrueba(-dx, x0 - w.Xmin, ref u1, ref u2)
                        && ClipPrueba(dx, w.Xmax - x0, ref u1, ref u2)
                        && ClipPrueba(-dy, y0 - w.Ymin, ref u1, ref u2)
                        && ClipPrueba(dy, w.Ymax - y0, ref u1, ref u2);

            if (!aceptar)
                return new List<PointF>(); // nada del segmento está dentro

            List<PointF> list = new List<PointF>();

            // nuevo punto inicial
            if (u2 < 1)
            {
                x1 = x0 + u2 * dx;
                y1 = y0 + u2 * dy;
            }
            if (u1 > 0)
            {
                x0 = x0 + u1 * dx;
                y0 = y0 + u1 * dy;
            }

            list.Add(new PointF(x0, y0));
            list.Add(new PointF(x1, y1));

            return list;
        }

        private static bool ClipPrueba(float p, float q, ref float u1, ref float u2)
        {
            if (p == 0)
            {
                if (q < 0) return false;
                return true;
            }

            float r = q / p;

            if (p < 0)
            {
                if (r > u2) return false;
                if (r > u1) u1 = r;
            }
            else if (p > 0)
            {
                if (r < u1) return false;
                if (r < u2) u2 = r;
            }

            return true;
        }
    }
}
