using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Graficación_Lineas
{
    internal class AlgoritmoNichollLee
    {
        public List<(PointF p1, PointF p2)> Lineas = new();
        public List<(PointF p1, PointF p2)> LineasRecortadas = new();

        public Rectangle VentanaRecorte;

        public AlgoritmoNichollLee(Rectangle ventana)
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
            np1 = p1;
            np2 = p2;

            float x1 = p1.X, y1 = p1.Y;
            float x2 = p2.X, y2 = p2.Y;

            float dx = x2 - x1;
            float dy = y2 - y1;

            // Bloques geométricos
            float t0 = 0.0f, t1 = 1.0f;

            float p, q, r;

            // Izquierda
            p = -dx; q = x1 - VentanaRecorte.Left;
            if (p == 0 && q < 0) return false;
            r = q / p;
            if (p < 0) t0 = Math.Max(t0, r); else if (p > 0) t1 = Math.Min(t1, r);
            if (t0 > t1) return false;

            // Derecha
            p = dx; q = VentanaRecorte.Right - x1;
            r = q / p;
            if (p < 0) t0 = Math.Max(t0, r); else if (p > 0) t1 = Math.Min(t1, r);
            if (t0 > t1) return false;

            // Arriba
            p = -dy; q = y1 - VentanaRecorte.Top;
            r = q / p;
            if (p < 0) t0 = Math.Max(t0, r); else if (p > 0) t1 = Math.Min(t1, r);
            if (t0 > t1) return false;

            // Abajo
            p = dy; q = VentanaRecorte.Bottom - y1;
            r = q / p;
            if (p < 0) t0 = Math.Max(t0, r); else if (p > 0) t1 = Math.Min(t1, r);
            if (t0 > t1) return false;

            np1 = new(x1 + t0 * dx, y1 + t0 * dy);
            np2 = new(x1 + t1 * dx, y1 + t1 * dy);
            return true;
        }

        public void AplicarAlgoritmo()
        {
            LineasRecortadas.Clear();

            foreach (var L in Lineas)
                if (RecortarLinea(L.p1, L.p2, out var np1, out var np2))
                    LineasRecortadas.Add((np1, np2));
        }

        public void Dibujar(Graphics g)
        {
            g.DrawRectangle(new Pen(Color.Purple, 3), VentanaRecorte);

            foreach (var L in Lineas)
                g.DrawLine(new Pen(Color.Gray, 2), L.p1, L.p2);

            foreach (var L in LineasRecortadas)
                g.DrawLine(new Pen(Color.Orange, 3), L.p1, L.p2);
        }
    }
}
