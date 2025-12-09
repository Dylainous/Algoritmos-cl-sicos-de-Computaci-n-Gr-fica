using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Graficación_Lineas
{
    internal class AlgoritmoWeilerAtherton
    {
        public static List<PointF> RecortarPoligono(List<PointF> poligono, ClipWindow w)
        {
            List<PointF> salida = new List<PointF>(poligono);

            // Recortar arista por arista como Sutherland-Hodgman
            salida = RecortarContraBorde(salida, w, Borde.Left);
            salida = RecortarContraBorde(salida, w, Borde.Right);
            salida = RecortarContraBorde(salida, w, Borde.Top);
            salida = RecortarContraBorde(salida, w, Borde.Bottom);

            return salida;
        }

        private static List<PointF> RecortarContraBorde(List<PointF> entrada, ClipWindow w, Borde borde)
        {
            List<PointF> outList = new List<PointF>();

            for (int i = 0; i < entrada.Count; i++)
            {
                PointF a = entrada[i];
                PointF b = entrada[(i + 1) % entrada.Count];

                bool Ain = Dentro(a, w, borde);
                bool Bin = Dentro(b, w, borde);

                if (Ain && Bin)
                {
                    outList.Add(b);
                }
                else if (Ain && !Bin)
                {
                    outList.Add(Interseccion(a, b, w, borde));
                }
                else if (!Ain && Bin)
                {
                    outList.Add(Interseccion(a, b, w, borde));
                    outList.Add(b);
                }
            }

            return outList;
        }

        private static bool Dentro(PointF p, ClipWindow w, Borde b)
        {
            return b switch
            {
                Borde.Left => p.X >= w.Xmin,
                Borde.Right => p.X <= w.Xmax,
                Borde.Top => p.Y >= w.Ymin,
                Borde.Bottom => p.Y <= w.Ymax,
                _ => false
            };
        }

        private static PointF Interseccion(PointF p1, PointF p2, ClipWindow w, Borde borde)
        {
            float x1 = p1.X, y1 = p1.Y;
            float x2 = p2.X, y2 = p2.Y;

            float dx = x2 - x1;
            float dy = y2 - y1;

            switch (borde)
            {
                case Borde.Left:
                    return new PointF(
                        w.Xmin,
                        y1 + dy * ((w.Xmin - x1) / dx)
                    );

                case Borde.Right:
                    return new PointF(
                        w.Xmax,
                        y1 + dy * ((w.Xmax - x1) / dx)
                    );

                case Borde.Top:
                    return new PointF(
                        x1 + dx * ((w.Ymin - y1) / dy),
                        w.Ymin
                    );

                case Borde.Bottom:
                    return new PointF(
                        x1 + dx * ((w.Ymax - y1) / dy),
                        w.Ymax
                    );
            }

            return p1;
        }
    }
}
