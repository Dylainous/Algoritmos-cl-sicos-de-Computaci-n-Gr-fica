using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing;

namespace Graficación_Lineas
{
    public partial class Principal : Form
    {
        public Principal()
        {
            InitializeComponent();
        }

        private void Principal_Load(object sender, EventArgs e)
        {

        }

        private void btnRelleno_Click(object sender, EventArgs e)
        {
            MenuRelleno f = new MenuRelleno();
            f.FormClosed += (s, args) => this.Show();
            f.Show();
            this.Hide();
        }

        private void btnRLineas_Click(object sender, EventArgs e)
        {
            MenuRLineas f = new MenuRLineas();
            f.FormClosed += (s, args) => this.Show();
            f.Show();
            this.Hide();
        }

        private void btnRPoligonos_Click(object sender, EventArgs e)
        {
            MenuRPoligonos f = new MenuRPoligonos();
            f.FormClosed += (s, args) => this.Show();
            f.Show();
            this.Hide();
        }

        private void btnLineas_Click(object sender, EventArgs e)
        {
            MenuLineas f = new MenuLineas();
            f.FormClosed += (s, args) => this.Show();
            f.Show();
            this.Hide();
        }

        private void btnCirculos_Click(object sender, EventArgs e)
        {
            MenuCirculos f = new MenuCirculos();
            f.FormClosed += (s, args) => this.Show();
            f.Show();
            this.Hide();
        }
    }
}
