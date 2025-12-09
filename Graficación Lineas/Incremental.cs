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
    public partial class Incremental : Form
    {
        AlgoritmoIncremental alg = new AlgoritmoIncremental();
        public Incremental()
        {
            InitializeComponent();
        }

        private async void btnGraficar_Click(object sender, EventArgs e)
        {

            if (!ValidarEntradas(out int x1, out int y1, out int x2, out int y2))
                return;

            await alg.DibujarLineaPasoAPaso(picCanvas, x1, y1, x2, y2);
           
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            if (picCanvas.Image != null)
            {
                picCanvas.Image.Dispose();
                picCanvas.Image = null;
            }

            textBoxX1.Clear();
            textBoxY1.Clear();
            textBoxX2.Clear();
            textBoxY2.Clear();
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
