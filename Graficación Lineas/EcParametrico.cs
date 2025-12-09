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
    public partial class EcParametrico : Form
    {
        Bitmap lienzo;

        public EcParametrico()
        {
            InitializeComponent();
            lienzo = new Bitmap(picCanvas.Width, picCanvas.Height);
            picCanvas.Image = lienzo;
        }

        private void btnDibujar_Click(object sender, EventArgs e)
        {
            // Validación del centro
            if (!int.TryParse(textBoxX.Text, out int xc) ||
                !int.TryParse(textBoxY.Text, out int yc))
            {
                MessageBox.Show("Ingrese valores numéricos válidos para X y Y.");
                return;
            }

            // Validación del radio
            if (!int.TryParse(textBoxRadio.Text, out int r))
            {
                MessageBox.Show("El radio debe ser un número entero.");
                return;
            }

            if (r <= 0)
            {
                MessageBox.Show("El radio debe ser mayor que cero.");
                return;
            }

            // Limpiar lienzo
            Graphics g = Graphics.FromImage(lienzo);
            g.Clear(Color.White);


            Parametrico.DibujarCircunferencia(lienzo, xc, yc, r, Color.Blue);

            picCanvas.Image = lienzo;
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            Graphics g = Graphics.FromImage(lienzo);
            g.Clear(Color.White);
            picCanvas.Image = lienzo;

            textBoxX.Clear();
            textBoxY.Clear();
            textBoxRadio.Clear();
        }
    }
}
