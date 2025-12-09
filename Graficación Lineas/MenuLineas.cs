using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Graficación_Lineas
{
    public partial class MenuLineas : Form
    {
        public MenuLineas()
        {
            InitializeComponent();
        }

        private void MenuPrincipal_Load(object sender, EventArgs e)
        {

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


        private void bresenhamToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AbrirFormularioHijo(new Bresenham());
        }

        private void dDAToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AbrirFormularioHijo(new DDA());
        }

        private void wuToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AbrirFormularioHijo(new Wu());
        }

        private void incrementalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AbrirFormularioHijo(new Incremental());
        }
    }
}
