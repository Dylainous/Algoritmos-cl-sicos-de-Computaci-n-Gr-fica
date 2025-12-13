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

        public async Task DibujarLineaPasoAPaso(PictureBox canvas, int x1, int y1, int x2, int y2, int delay = 50)
        {
            List<Point> puntos = GenerarLineaDDA(x1, y1, x2, y2);

            // Crear o reutilizar un bitmap
            Bitmap bmp = canvas.Image as Bitmap;
            if (bmp == null)
                bmp = new Bitmap(canvas.Width, canvas.Height);

            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.None;

                foreach (var p in puntos)
                {
                    // Dibujar pixel (cuadradito 1x1 o 3x3 si quieres verlo mejor)
                    g.FillRectangle(Brushes.Black, p.X, p.Y, 1, 1);

                    canvas.Image = bmp;
                    canvas.Refresh();

                    await Task.Delay(delay); // <-- hace que se vea paso a paso
                }
            }
        }

    }
}
