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
    public partial class Wu : Form
    {
        Bitmap lienzo;
        int pixel = 15; // tamaño ampliado del píxel

        public Wu()
        {
            InitializeComponent();
            lienzo = new Bitmap(600, 600);
            picCanvas.Image = lienzo;
        }

        private async void btnGraficar_Click(object sender, EventArgs e)
        {
            if (!ValidarEntradas(out int x1, out int y1, out int x2, out int y2))
                return;

            GraficarCuadricula();

            var lista = AlgoritmoWU.GenerarLineaWu(x1, y1, x2, y2);

            foreach (var p in lista)
            {
                DibujarPixel(p.X, p.Y, p.Intensidad);

                picCanvas.Refresh();          // actualizar dibujo
                await Task.Delay(60);         // ⏱ velocidad del paso a paso
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            Graphics g = Graphics.FromImage(lienzo);
            g.Clear(Color.White);
            picCanvas.Refresh();
        }

        private void GraficarCuadricula()
        {
            Graphics g = Graphics.FromImage(lienzo);
            g.Clear(Color.White);

            Pen pluma = new Pen(Color.LightGray);

            for (int x = 0; x < lienzo.Width; x += pixel)
                g.DrawLine(pluma, x, 0, x, lienzo.Height);

            for (int y = 0; y < lienzo.Height; y += pixel)
                g.DrawLine(pluma, 0, y, lienzo.Width, y);
        }

        private void DibujarPixel(int x, int y, float intensidad)
        {
            if (x < 0 || y < 0) return;
            if (x * pixel >= lienzo.Width || y * pixel >= lienzo.Height) return;

            int yInvertida = ((lienzo.Height / pixel) - 1 - y);

            int alpha = (int)(intensidad * 255);
            Color color = Color.FromArgb(alpha, 0, 0, 0);

            Graphics g = Graphics.FromImage(lienzo);
            g.FillRectangle(new SolidBrush(color), x * pixel, y * pixel, pixel, pixel);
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
