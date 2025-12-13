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
    public partial class CircleDDA : Form
    {
        private bool centroSeleccionado = false;
        private int centroX = 0;
        private int centroY = 0;
        private List<Point[]> pasosCircunferencia = null;
        private int pasoActual = 0;

        private System.Windows.Forms.Timer pasoTimer;

        Bitmap lienzo;

        public CircleDDA()
        {
            InitializeComponent();
            lienzo = new Bitmap(picCanvas.Width, picCanvas.Height);
            picCanvas.Image = lienzo;

            pasoTimer = new System.Windows.Forms.Timer();
            pasoTimer.Interval = 5;
            pasoTimer.Tick += PasoTimer_Tick;
            btnDibujar.Enabled = false;
            picCanvas.MouseClick += picCanvas_MouseClick;
            textBoxRadio.TextChanged += textBoxRadio_TextChanged;
        }

        private void btnDibujar_Click(object sender, EventArgs e)
        {
            if (!PrepararPasos())
                return;

            btnDibujar.Enabled = false;
            picCanvas.Enabled = false;
            pasoTimer.Start();
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            pasoTimer.Stop();
            pasosCircunferencia = null;
            pasoActual = 0;
            centroSeleccionado = false;
            textBoxX.Text = "";
            textBoxY.Text = "";
            textBoxRadio.Text = "";

            using (Graphics g = Graphics.FromImage(lienzo))
            {
                g.Clear(Color.White);
            }
            picCanvas.Image = lienzo;
            picCanvas.Enabled = true;
            ValidarBotonDibujar();
        }

        private void picCanvas_MouseClick(object sender, MouseEventArgs e)
        {
            if (!picCanvas.Enabled) return;

            centroX = e.X;
            centroY = e.Y;

            textBoxX.Text = centroX.ToString();
            textBoxY.Text = centroY.ToString();

            centroSeleccionado = true;

            DibujarMarcaCentro();

            ValidarBotonDibujar();
        }

        private void ValidarBotonDibujar()
        {
            bool radioValido = int.TryParse(textBoxRadio.Text, out int r) && r > 0;

            btnDibujar.Enabled = centroSeleccionado && radioValido && !pasoTimer.Enabled;
        }

        private void textBoxRadio_TextChanged(object sender, EventArgs e)
        {
            ValidarBotonDibujar();
        }

        private void DibujarMarcaCentro()
        {
            using (Graphics g = Graphics.FromImage(lienzo))
            {
                int size = 5;
                g.DrawLine(Pens.Red, centroX - size, centroY, centroX + size, centroY);
                g.DrawLine(Pens.Red, centroX, centroY - size, centroX, centroY + size);
                g.DrawEllipse(Pens.Red, centroX - 2, centroY - 2, 4, 4);
            }
            picCanvas.Image = lienzo;
        }

        private bool PrepararPasos()
        {
            if (!centroSeleccionado)
            {
                MessageBox.Show("Debes seleccionar el centro dando click en el canvas.");
                return false;
            }

            if (!int.TryParse(textBoxRadio.Text, out int r) || r <= 0)
            {
                MessageBox.Show("Ingresa un radio válido.");
                return false;
            }

            var listaPuntosDDA = AlgoritmoCircleDDA.ObtenerPasos(centroX, centroY, r);
            pasosCircunferencia = new List<Point[]>();
            Point? ultimo = null;
            foreach (var p in listaPuntosDDA)
            {
                var pt = new Point(p.X, p.Y);
                if (ultimo == null || pt != ultimo.Value)
                {
                    pasosCircunferencia.Add(new Point[] { pt });
                    ultimo = pt;
                }
            }

            pasoActual = 0;

            using (Graphics g = Graphics.FromImage(lienzo))
                g.Clear(Color.White);

            DibujarMarcaCentro();

            return true;
        }

        private void DibujarSiguientePaso()
        {
            if (pasosCircunferencia == null) return;
            if (pasoActual >= pasosCircunferencia.Count) return;

            var pts = pasosCircunferencia[pasoActual];

            using (Graphics g = Graphics.FromImage(lienzo))
            {
                foreach (var p in pts)
                {
                    if (p.X >= 0 && p.X < lienzo.Width && p.Y >= 0 && p.Y < lienzo.Height)
                        g.FillRectangle(Brushes.DarkSeaGreen, p.X, p.Y, 1, 1);
                }
            }

            picCanvas.Image = lienzo;
            pasoActual++;
        }

        private void PasoTimer_Tick(object sender, EventArgs e)
        {
            if (pasosCircunferencia == null)
                return;

            if (pasoActual < pasosCircunferencia.Count)
            {
                DibujarSiguientePaso();
            }
            else
            {
                pasoTimer.Stop();
                btnDibujar.Enabled = true;
                picCanvas.Enabled = true;
                ValidarBotonDibujar();
            }
        }

    }
}