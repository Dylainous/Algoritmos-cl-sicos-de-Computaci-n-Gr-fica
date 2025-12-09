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
    public partial class Circunferencia : Form
    {
        Bitmap lienzo;
        public Circunferencia()
        {
            InitializeComponent();
            lienzo = new Bitmap(picCanvas.Width, picCanvas.Height);
            picCanvas.Image = lienzo;
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void btnDibujar_Click(object sender, EventArgs e)
        {
            try
            {
                int xc = int.Parse(textBoxX.Text);
                int yc = int.Parse(textBoxY.Text);

                // Validación estricta del radio
                if (!int.TryParse(textBoxRadio.Text, out int r))
                {
                    MessageBox.Show("El radio debe ser un número entero.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (r <= 0)
                {
                    MessageBox.Show("El radio debe ser un número positivo mayor a cero.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Limpiar el canvas
                Graphics g = Graphics.FromImage(lienzo);
                g.Clear(Color.White);

                // Dibujar
                AlgoritmoCircunferencia.DibujarCircunferencia(lienzo, xc, yc, r, Color.Black);
                picCanvas.Image = lienzo;
            }
            catch
            {
                MessageBox.Show("Verifique los valores ingresados.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {

        }
    }
}
