using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Graficación_Lineas
{
    internal class AlgoritmoSutherlandHodgman
    {
        public static List<PointF> RecortarPoligono(List<PointF> poligono, ClipWindow ventana)
        {
            List<PointF> salida = poligono;

            // Recortar contra cada borde del rectángulo
            salida = RecortarContraBorde(salida, ventana, Borde.Left);
            salida = RecortarContraBorde(salida, ventana, Borde.Right);
            salida = RecortarContraBorde(salida, ventana, Borde.Top);
            salida = RecortarContraBorde(salida, ventana, Borde.Bottom);

            return salida;
        }

        private static List<PointF> RecortarContraBorde(List<PointF> entrada, ClipWindow ventana, Borde borde)
        {
            List<PointF> L = new List<PointF>();

            for (int i = 0; i < entrada.Count; i++)
            {
                PointF pi = entrada[i];
                PointF pj = entrada[(i + 1) % entrada.Count];  // Siguiente vértice (ciclo cerrado)

                bool dentro_i = Dentro(pi, ventana, borde);
                bool dentro_j = Dentro(pj, ventana, borde);

                // Caso 1: fuera - fuera → No agregar nada
                if (!dentro_i && !dentro_j)
                    continue;

                // Caso 2: dentro - dentro → agregar pj
                if (dentro_i && dentro_j)
                {
                    L.Add(pj);
                }

                // Caso 3: dentro - fuera → agregar intersección
                else if (dentro_i && !dentro_j)
                {
                    var pk = Interseccion(pi, pj, ventana, borde);
                    L.Add(pk);
                }

                // Caso 4: fuera - dentro → agregar intersección + pj
                else if (!dentro_i && dentro_j)
                {
                    var pk = Interseccion(pi, pj, ventana, borde);
                    L.Add(pk);
                    L.Add(pj);
                }
            }

            return L;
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

            float m = (x2 - x1 != 0) ? (y2 - y1) / (x2 - x1) : float.MaxValue;

            switch (borde)
            {
                case Borde.Left:
                    return new PointF(
                        w.Xmin,
                        y1 + m * (w.Xmin - x1)
                    );

                case Borde.Right:
                    return new PointF(
                        w.Xmax,
                        y1 + m * (w.Xmax - x1)
                    );

                case Borde.Top:
                    if (m == float.MaxValue)
                        return new PointF(x1, w.Ymin);

                    return new PointF(
                        x1 + (w.Ymin - y1) / m,
                        w.Ymin
                    );

                case Borde.Bottom:
                    if (m == float.MaxValue)
                        return new PointF(x1, w.Ymax);

                    return new PointF(
                        x1 + (w.Ymax - y1) / m,
                        w.Ymax
                    );

                default:
                    return PointF.Empty;
            }
        }
    }

    public enum Borde
    {
        Left,
        Right,
        Top,
        Bottom
    }

    public class ClipWindow
    {
        public float Xmin, Xmax, Ymin, Ymax;

        public ClipWindow(float xmin, float ymin, float xmax, float ymax)
        {
            Xmin = xmin;
            Xmax = xmax;
            Ymin = ymin;
            Ymax = ymax;
        }

        public RectangleF GetRect()
        {
            return new RectangleF(Xmin, Ymin, Xmax - Xmin, Ymax - Ymin);
        }
    }
}
