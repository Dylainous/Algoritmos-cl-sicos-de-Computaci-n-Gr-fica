using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Graficación_Lineas
{
    public partial class FloodFill : Form
    {
        int filas = 20;
        int columnas = 20;
        int tamaño = 20;
        int cellSize = 20;

        int[,] grid;   // 0 vacío, 1 borde, 2 relleno
        int celdaSeleccionadaX = -1;
        int celdaSeleccionadaY = -1;
        List<Point> pasosFlood = new List<Point>();
        System.Windows.Forms.Timer floodTimer = new System.Windows.Forms.Timer();

        public FloodFill()
        {
            InitializeComponent();

            comboBoxFiguras.Items.Clear();
            comboBoxFiguras.Items.Add("Cuadrado");           
            comboBoxFiguras.SelectedIndex = 0;
            grid = new int[filas, columnas];
            picCanvas.Paint += picCanvas_Paint;
            picCanvas.MouseClick += picCanvas_MouseClick;
            floodTimer.Interval = 1000; 
            floodTimer.Tick += FloodTimer_Tick;
        }

        private void btnGraficar_Click(object sender, EventArgs e)
        {
            if (comboBoxFiguras.SelectedItem == null)
                return;

            string figura = comboBoxFiguras.SelectedItem.ToString();

            if (figura == "Cuadrado")
                DibujarFiguraCuadrado();
        }


        private void btnRellenar_Click(object sender, EventArgs e)
        {
            if (celdaSeleccionadaX == -1)
                return;

            pasosFlood = AlgoritmoFloodFill.FloodFill(grid, celdaSeleccionadaX, celdaSeleccionadaY);
            floodTimer.Start();
        }

        private void picCanvas_MouseClick(object sender, MouseEventArgs e)
        {
            int c = e.X / tamaño;
            int f = e.Y / tamaño;

            if (f >= 0 && f < filas && c >= 0 && c < columnas)
            {
                celdaSeleccionadaX = f;
                celdaSeleccionadaY = c;
                picCanvas.Invalidate();
            }
        }

        private void picCanvas_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;

            for (int f = 0; f < filas; f++)
            {
                for (int c = 0; c < columnas; c++)
                {
                    Rectangle r = new Rectangle(c * tamaño, f * tamaño, tamaño, tamaño);

                    if (grid[f, c] == 1)
                        g.FillRectangle(Brushes.Black, r);  // borde
                    else if (grid[f, c] == 2)
                        g.FillRectangle(Brushes.Blue, r);   // relleno

                    g.DrawRectangle(Pens.Gray, r);
                }
            }

            // Marca de celda seleccionada
            if (celdaSeleccionadaX != -1)
            {
                Rectangle r = new Rectangle(celdaSeleccionadaY * tamaño, celdaSeleccionadaX * tamaño, tamaño, tamaño);
                g.DrawRectangle(new Pen(Color.Red, 2), r);
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            // Detener animación si está corriendo
            floodTimer.Stop();

            // Reiniciar la matriz
            Array.Clear(grid, 0, grid.Length);

            // Reiniciar selección de celda
            celdaSeleccionadaX = -1;
            celdaSeleccionadaY = -1;

            // Limpiar los pasos del floodfill
            pasosFlood.Clear();

            // Redibujar
            picCanvas.Invalidate();
        }

        private void picCanvas_Click(object sender, EventArgs e)
        {

        }

        private void DibujarFiguraCuadrado()
        {
            Array.Clear(grid, 0, grid.Length);

            for (int i = 5; i <= 14; i++)
            {
                grid[5, i] = 1;
                grid[14, i] = 1;
                grid[i, 5] = 1;
                grid[i, 14] = 1;
            }

            picCanvas.Invalidate();
        }

        private void FloodTimer_Tick(object sender, EventArgs e)
        {
            if (pasosFlood.Count == 0)
            {
                floodTimer.Stop();
                return;
            }

            // Tomamos el primer paso
            Point p = pasosFlood[0];
            pasosFlood.RemoveAt(0);

            // Pinta esa celda
            grid[p.Y, p.X] = 2;

            // Se vuelve a dibujar
            picCanvas.Invalidate();
        }
    }
}
