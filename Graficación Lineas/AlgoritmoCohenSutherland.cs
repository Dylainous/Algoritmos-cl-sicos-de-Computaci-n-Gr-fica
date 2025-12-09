using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Graficación_Lineas
{
    internal class AlgoritmoCohenSutherland
    {
        public List<(PointF p1, PointF p2)> Lineas = new List<(PointF, PointF)>();
        public List<(PointF p1, PointF p2)> LineasRecortadas = new List<(PointF, PointF)>();

        public Rectangle VentanaRecorte;

        // Códigos de región
        private const int INSIDE = 0; // 0000
        private const int LEFT = 1; // 0001
        private const int RIGHT = 2; // 0010
        private const int BOTTOM = 4; // 0100
        private const int TOP = 8; // 1000

        public AlgoritmoCohenSutherland(Rectangle ventana)
        {
            VentanaRecorte = ventana;
        }

        public void GenerarLineasAleatorias(int cantidad, int width, int height)
        {
            Random r = new Random();
            Lineas.Clear();

            for (int i = 0; i < cantidad; i++)
            {
                PointF p1 = new PointF(r.Next(0, width), r.Next(0, height));
                PointF p2 = new PointF(r.Next(0, width), r.Next(0, height));
                Lineas.Add((p1, p2));
            }
        }

        private int CalcularOutcode(float x, float y)
        {
            int code = INSIDE;

            if (x < VentanaRecorte.Left)
                code |= LEFT;
            else if (x > VentanaRecorte.Right)
                code |= RIGHT;

            if (y < VentanaRecorte.Top)
                code |= TOP;
            else if (y > VentanaRecorte.Bottom)
                code |= BOTTOM;

            return code;
        }

        public bool RecortarLinea(PointF p1, PointF p2, out PointF np1, out PointF np2)
        {
            float x1 = p1.X, y1 = p1.Y;
            float x2 = p2.X, y2 = p2.Y;

            int out1 = CalcularOutcode(x1, y1);
            int out2 = CalcularOutcode(x2, y2);

            bool accept = false;

            while (true)
            {
                if ((out1 | out2) == 0)
                {
                    // Ambos dentro
                    accept = true;
                    break;
                }
                else if ((out1 & out2) != 0)
                {
                    // Totalmente fuera
                    break;
                }
                else
                {
                    int outcodeOut = (out1 != 0) ? out1 : out2;

                    float x = 0, y = 0;

                    if ((outcodeOut & TOP) != 0)
                    {
                        x = x1 + (x2 - x1) * (VentanaRecorte.Top - y1) / (y2 - y1);
                        y = VentanaRecorte.Top;
                    }
                    else if ((outcodeOut & BOTTOM) != 0)
                    {
                        x = x1 + (x2 - x1) * (VentanaRecorte.Bottom - y1) / (y2 - y1);
                        y = VentanaRecorte.Bottom;
                    }
                    else if ((outcodeOut & RIGHT) != 0)
                    {
                        y = y1 + (y2 - y1) * (VentanaRecorte.Right - x1) / (x2 - x1);
                        x = VentanaRecorte.Right;
                    }
                    else if ((outcodeOut & LEFT) != 0)
                    {
                        y = y1 + (y2 - y1) * (VentanaRecorte.Left - x1) / (x2 - x1);
                        x = VentanaRecorte.Left;
                    }

                    if (outcodeOut == out1)
                    {
                        x1 = x;
                        y1 = y;
                        out1 = CalcularOutcode(x1, y1);
                    }
                    else
                    {
                        x2 = x;
                        y2 = y;
                        out2 = CalcularOutcode(x2, y2);
                    }
                }
            }

            np1 = new PointF(x1, y1);
            np2 = new PointF(x2, y2);

            return accept;
        }

        public void AplicarAlgoritmo()
        {
            LineasRecortadas.Clear();

            foreach (var L in Lineas)
            {
                if (RecortarLinea(L.p1, L.p2, out PointF np1, out PointF np2))
                {
                    LineasRecortadas.Add((np1, np2));
                }
            }
        }

        private void DibujarOutcode(Graphics g, PointF p, Color color)
        {
            int code = CalcularOutcode(p.X, p.Y);
            string texto = Convert.ToString(code, 2).PadLeft(4, '0');
            g.DrawString(texto, new Font("Arial", 8),
                         new SolidBrush(color), p.X + 5, p.Y + 5);
        }

        private void DibujarRegiones(Graphics g, int width, int height)
        {
            Brush bTop = new SolidBrush(Color.FromArgb(40, Color.Cyan));
            Brush bBottom = new SolidBrush(Color.FromArgb(40, Color.Pink));
            Brush bLeft = new SolidBrush(Color.FromArgb(40, Color.Yellow));
            Brush bRight = new SolidBrush(Color.FromArgb(40, Color.LightGreen));

            Rectangle r = VentanaRecorte;

            g.FillRectangle(bTop, 0, 0, width, r.Top);
            g.FillRectangle(bBottom, 0, r.Bottom, width, height - r.Bottom);
            g.FillRectangle(bLeft, 0, r.Top, r.Left, r.Height);
            g.FillRectangle(bRight, r.Right, r.Top, width - r.Right, r.Height);
        }
        public void Dibujar(Graphics g, int width, int height)
        {
            DibujarRegiones(g, width, height);

            g.DrawRectangle(new Pen(Color.Blue, 3),
                VentanaRecorte.X,
                VentanaRecorte.Y,
                VentanaRecorte.Width,
                VentanaRecorte.Height);

            // Lineas originales
            foreach (var L in Lineas)
            {
                g.DrawLine(new Pen(Color.Gray, 2), L.p1, L.p2);
                DibujarOutcode(g, L.p1, Color.DarkGray);
                DibujarOutcode(g, L.p2, Color.DarkGray);
            }

            // Lineas recortadas
            foreach (var L in LineasRecortadas)
                g.DrawLine(new Pen(Color.Green, 3), L.p1, L.p2);
        }

    }
}
