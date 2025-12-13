using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;
using System.Windows.Forms;

namespace Graficación_Lineas
{
    internal class AlgoritmoIncremental
    {
        private int cellSize = 20;  

        public async Task DibujarLineaPasoAPaso(PictureBox canvas, int x1, int y1, int x2, int y2)
        {
            Bitmap bmp = new Bitmap(canvas.Width, canvas.Height);
            Graphics g = Graphics.FromImage(bmp);

            g.Clear(Color.White);
            DibujarCuadricula(g, canvas.Width, canvas.Height);

            // Pintar origen
            LlenaCelda(g, 0, 0, Brushes.Red);

            canvas.Image = bmp;
            canvas.Refresh();

            float dx = x2 - x1;
            float dy = y2 - y1;

            if (dx == 0)
            {
                int yStart = Math.Min(y1, y2);
                int yEnd = Math.Max(y1, y2);

                for (int y = yStart; y <= yEnd; y++)
                {
                    LlenaCelda(g, x1, y, Brushes.Blue);
                    canvas.Refresh();
                    await Task.Delay(1000);
                }

                return;
            }

            float m = dy / dx;
            float b = y1 - m * x1;

            int xs = Math.Min(x1, x2);
            int xe = Math.Max(x1, x2);

            for (int x = xs; x <= xe; x++)
            {
                int y = (int)(m * x + b);

                LlenaCelda(g, x, y, Brushes.Blue);
                canvas.Refresh();
                await Task.Delay(60);
            }
        }
        private void DibujarCuadricula(Graphics g, int w, int h)
        {
            Pen gridPen = new Pen(Color.LightGray);

            for (int x = 0; x < w; x += cellSize)
                g.DrawLine(gridPen, x, 0, x, h);

            for (int y = 0; y < h; y += cellSize)
                g.DrawLine(gridPen, 0, y, w, y);
        }

        private void LlenaCelda(Graphics g, int x, int y, Brush color)
        {
            int px = x * cellSize;

            // invertir eje Y (más matemático)
            int py = (int)(g.VisibleClipBounds.Height - (y + 1) * cellSize);

            g.FillRectangle(color, px, py, cellSize, cellSize);
        }
    }
}
