using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Graficación_Lineas
{
    internal class AlgoritmoLiangBarsky
    {
        public List<(PointF p1, PointF p2)> Lineas = new();
        public List<(PointF p1, PointF p2)> LineasRecortadas = new();

        public Rectangle VentanaRecorte;

        public AlgoritmoLiangBarsky(Rectangle ventana)
        {
            VentanaRecorte = ventana;
        }

        public void GenerarLineasAleatorias(int cantidad, int width, int height)
        {
            Random r = new();
            Lineas.Clear();

            for (int i = 0; i < cantidad; i++)
            {
                PointF p1 = new(r.Next(width), r.Next(height));
                PointF p2 = new(r.Next(width), r.Next(height));
                Lineas.Add((p1, p2));
            }
        }

        public bool RecortarLinea(PointF p1, PointF p2, out PointF np1, out PointF np2)
        {
            float dx = p2.X - p1.X;
            float dy = p2.Y - p1.Y;

            float u1 = 0f, u2 = 1f;

            bool ClipTest(float p, float q)
            {
                if (p == 0)
                    return q >= 0;  // Línea paralela dentro o fuera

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

            // Izquierda
            if (!ClipTest(-dx, p1.X - VentanaRecorte.Left)) goto fuera;

            // Derecha
            if (!ClipTest(dx, VentanaRecorte.Right - p1.X)) goto fuera;

            // Abajo
            if (!ClipTest(-dy, p1.Y - VentanaRecorte.Top)) goto fuera;

            // Arriba
            if (!ClipTest(dy, VentanaRecorte.Bottom - p1.Y)) goto fuera;

            // Si pasó las pruebas…
            np1 = new PointF(p1.X + u1 * dx, p1.Y + u1 * dy);
            np2 = new PointF(p1.X + u2 * dx, p1.Y + u2 * dy);
            return true;

        fuera:
            np1 = p1;
            np2 = p2;
            return false;
        }

        public void AplicarAlgoritmo()
        {
            LineasRecortadas.Clear();

            foreach (var L in Lineas)
            {
                if (RecortarLinea(L.p1, L.p2, out var np1, out var np2))
                    LineasRecortadas.Add((np1, np2));
            }
        }

        public void Dibujar(Graphics g)
        {
            // Ventana
            g.DrawRectangle(new Pen(Color.Blue, 3), VentanaRecorte);

            // Líneas originales
            foreach (var L in Lineas)
                g.DrawLine(new Pen(Color.Gray, 2), L.p1, L.p2);

            // Líneas recortadas
            foreach (var L in LineasRecortadas)
                g.DrawLine(new Pen(Color.Red, 3), L.p1, L.p2);
        }
    }
}
