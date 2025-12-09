using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Graficación_Lineas;

namespace Graficación_Lineas
{
    public partial class SutherlandHogman : Form
    {
        List<PointF> poligonoOriginal;
        List<PointF> poligonoRecortado;
        ClipWindow ventana;

        bool poligonoGraficado = false;

        public SutherlandHogman()
        {
            InitializeComponent();

            poligonoOriginal = new List<PointF>()
            {
                new PointF(50, 50),
                new PointF(200, 80),
                new PointF(250, 200),
                new PointF(180, 250),
                new PointF(80, 180)
            };

            ventana = new ClipWindow(100, 100, 300, 300);
        }

        private void btnGraficar_Click(object sender, EventArgs e)
        {
            // Generar un polígono aleatorio entre 5 y 10 vértices
            Random rnd = new Random();
            int numVertices = rnd.Next(5, 10);

            poligonoOriginal = GenerarPoligonoAleatorio(
                numVertices,
                picCanvas.Width,
                picCanvas.Height
            );

            poligonoGraficado = true;
            poligonoRecortado = null;

            picCanvas.Invalidate();

            // Aleatorizar la ventana de recorte
            int x1 = rnd.Next(50, picCanvas.Width - 200);
            int y1 = rnd.Next(50, picCanvas.Height - 200);
            int x2 = x1 + rnd.Next(100, 250);
            int y2 = y1 + rnd.Next(100, 250);

            ventana = new ClipWindow(x1, y1, x2, y2);

        }

        private void btnAlgoritmo_Click(object sender, EventArgs e)
        {
            if (!poligonoGraficado)
            {
                MessageBox.Show("Primero haga clic en GRAFICAR para ver el polígono.");
                return;
            }

            poligonoRecortado = AlgoritmoSutherlandHodgman.RecortarPoligono(poligonoOriginal, ventana);
            picCanvas.Invalidate();
        }

        private void picCanvas_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;

            using (Pen p = new Pen(Color.Red, 2))
                g.DrawRectangle(p, ventana.GetRect());

            if (poligonoGraficado)
            {
                using (Pen p = new Pen(Color.Blue, 2))
                    DibujarPoligono(g, poligonoOriginal, p);
            }

            if (poligonoRecortado != null)
            {
                using (Pen p = new Pen(Color.Green, 3))
                    DibujarPoligono(g, poligonoRecortado, p);
            }
        }

        private void DibujarPoligono(Graphics g, List<PointF> pts, Pen p)
        {
            if (pts.Count > 1)
                g.DrawPolygon(p, pts.ToArray());
        }

        private List<PointF> GenerarPoligonoAleatorio(int cantidadPuntos, int ancho, int alto)
        {
            Random rnd = new Random();
            List<PointF> pts = new List<PointF>();

            // Generar puntos aleatorios
            for (int i = 0; i < cantidadPuntos; i++)
            {
                float x = rnd.Next(20, ancho - 20);
                float y = rnd.Next(20, alto - 20);
                pts.Add(new PointF(x, y));
            }

            // Ordenarlos angularmente para formar un polígono correcto
            float cx = 0, cy = 0;
            foreach (var p in pts)
            {
                cx += p.X;
                cy += p.Y;
            }
            cx /= cantidadPuntos;
            cy /= cantidadPuntos;

            pts.Sort((a, b) =>
            {
                double angA = Math.Atan2(a.Y - cy, a.X - cx);
                double angB = Math.Atan2(b.Y - cy, b.X - cx);
                return angA.CompareTo(angB);
            });

            return pts;
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {

        }
    }
}
