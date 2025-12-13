using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Graficación_Lineas
{
    public partial class Bresenham : Form
    {
        private const int pixelSize = 20;

        public Bresenham()
        {
            InitializeComponent();
        }

        private async void btnGraficar_Click(object sender, EventArgs e)
        {
            if (!ValidarEntradas(out int x1, out int y1, out int x2, out int y2))
                return;

            List<Point> puntos = AlgoritmoBresenham.GenerarLineaBresenham(x1, y1, x2, y2);

            Bitmap bmp = new Bitmap(picCanvas.Width, picCanvas.Height);
            Graphics g = Graphics.FromImage(bmp);

            g.Clear(Color.White);
            DibujarCuadricula(g);

            int totalCeldasY = picCanvas.Height / pixelSize;
            int origenPantallaY = (totalCeldasY - 1) * pixelSize;

            // Dibujar origen en rojo
            g.FillRectangle(
                Brushes.Red,
                0 * pixelSize,
                origenPantallaY,
                pixelSize,
                pixelSize
            );

            picCanvas.Image = bmp;
            picCanvas.Refresh();

            // 🔹 Animación pixel por pixel
            foreach (var p in puntos)
            {
                int px = p.X * pixelSize;
                int py = ((picCanvas.Height / pixelSize) - 1 - p.Y) * pixelSize;

                g.FillRectangle(Brushes.Blue, px, py, pixelSize, pixelSize);

                picCanvas.Refresh();        // Actualizar imagen
                await Task.Delay(1000);       // ⏱ Ajusta la velocidad (20 rápido, 150 lento)
            }

            g.Dispose();
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            Bitmap bmp = new Bitmap(picCanvas.Width, picCanvas.Height);
            Graphics g = Graphics.FromImage(bmp);
            DibujarCuadricula(g);
            picCanvas.Image = bmp;
        }

        private void textBoxX1_TextChanged(object sender, EventArgs e)
        {

        }

        private void DibujarCuadricula(Graphics g)
        {
            Pen lapiz = new Pen(Color.LightGray);

            // Líneas verticales
            for (int x = 0; x < picCanvas.Width; x += pixelSize)
                g.DrawLine(lapiz, x, 0, x, picCanvas.Height);

            // Líneas horizontales
            for (int y = 0; y < picCanvas.Height; y += pixelSize)
                g.DrawLine(lapiz, 0, y, picCanvas.Width, y);
        }

        private bool ValidarEntradas(out int x1, out int y1, out int x2, out int y2)
        {
            x1 = y1 = x2 = y2 = 0;

            // Validar vacíos
            if (string.IsNullOrWhiteSpace(textBoxX1.Text) ||
                string.IsNullOrWhiteSpace(textBoxY1.Text) ||
                string.IsNullOrWhiteSpace(textBoxX2.Text) ||
                string.IsNullOrWhiteSpace(textBoxY2.Text))
            {
                MessageBox.Show("Todos los campos deben estar llenos.",
                                "Campos vacíos",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                return false;
            }

            // Validar números enteros
            bool okX1 = int.TryParse(textBoxX1.Text.Trim(), out x1);
            bool okY1 = int.TryParse(textBoxY1.Text.Trim(), out y1);
            bool okX2 = int.TryParse(textBoxX2.Text.Trim(), out x2);
            bool okY2 = int.TryParse(textBoxY2.Text.Trim(), out y2);

            if (!okX1 || !okY1 || !okX2 || !okY2)
            {
                MessageBox.Show("Ingrese solo números enteros.",
                                "Valor inválido",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
                return false;
            }

            // Validar positivos
            if (x1 < 0 || y1 < 0 || x2 < 0 || y2 < 0)
            {
                MessageBox.Show("Ingrese solo números enteros positivos.",
                                "Valor inválido",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
                return false;
            }

            return true;
        }
    }
}
