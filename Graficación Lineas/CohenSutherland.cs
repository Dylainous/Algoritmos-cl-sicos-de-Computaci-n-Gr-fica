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
    public partial class CohenSutherland : Form
    {
        AlgoritmoCohenSutherland algoritmo;

        public CohenSutherland()
        {
            InitializeComponent();
            algoritmo = new AlgoritmoCohenSutherland(new Rectangle(150, 100, 300, 250));
        }

        private void btnGraficar_Click(object sender, EventArgs e)
        {
            algoritmo.GenerarLineasAleatorias(8, picCanvas.Width, picCanvas.Height);
            picCanvas.Invalidate();
        }

        private void btnAlgoritmo_Click(object sender, EventArgs e)
        {
            algoritmo.AplicarAlgoritmo();
            picCanvas.Invalidate();
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {

        }

        private void picCanvas_Paint(object sender, PaintEventArgs e)
        {
            algoritmo.Dibujar(e.Graphics, picCanvas.Width, picCanvas.Height);

        }
    }
}
