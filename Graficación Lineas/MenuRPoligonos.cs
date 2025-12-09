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
    public partial class MenuRPoligonos : Form
    {
        public MenuRPoligonos()
        {
            InitializeComponent();
        }

        private void AbrirFormularioHijo(Form frmHijo)
        {
            // Evitar duplicados
            foreach (Form frm in this.MdiChildren)
            {
                if (frm.GetType() == frmHijo.GetType())
                {
                    frm.Activate();
                    return;
                }
            }

            frmHijo.MdiParent = this;
            frmHijo.Dock = DockStyle.Fill; // OPCIONAL: ocupa todo el espacio
            frmHijo.Show();
        }

        private void sutherlandHodgmanToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AbrirFormularioHijo(new SutherlandHogman());
        }

        private void weilerAthertonToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AbrirFormularioHijo(new WeilerAtherton());
        }

        private void liangBarskyToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AbrirFormularioHijo(new LiangBarskyPoligono());
        }
    }
}
