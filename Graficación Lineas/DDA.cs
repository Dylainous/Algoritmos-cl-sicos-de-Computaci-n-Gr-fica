namespace Graficación_Lineas
{
    public partial class DDA : Form
    {
        private const int pixelSize = 20;

        public DDA()
        {
            InitializeComponent();
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void textBoxX1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBoxX2_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBoxY1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBoxY2_TextChanged(object sender, EventArgs e)
        {

        }

        private void picCanvas_Click(object sender, EventArgs e)
        {

        }

        private async void btnGraficar_Click(object sender, EventArgs e)
        {
            if (!ValidarEntradas(out int x1, out int y1, out int x2, out int y2))
                return;

            List<Point> linea = AlgoritmoDDA.GenerarLineaDDA(x1, y1, x2, y2);

            Bitmap bmp = new Bitmap(picCanvas.Width, picCanvas.Height);
            Graphics g = Graphics.FromImage(bmp);

            g.Clear(Color.White);

            // Dibujar la cuadrícula
            for (int x = 0; x < picCanvas.Width; x += pixelSize)
                g.DrawLine(Pens.LightGray, x, 0, x, picCanvas.Height);

            for (int y = 0; y < picCanvas.Height; y += pixelSize)
                g.DrawLine(Pens.LightGray, 0, y, picCanvas.Width, y);

            int totalCeldasY = picCanvas.Height / pixelSize;
            int origenPantallaY = (totalCeldasY - 1) * pixelSize;

            // Origen en rojo
            g.FillRectangle(
                Brushes.Red,
                0 * pixelSize,
                origenPantallaY,
                pixelSize,
                pixelSize
            );

            picCanvas.Image = bmp;   // Mostrar base (cuadrícula + origen)
            picCanvas.Refresh();

            // 🔹 Dibujar la línea pixel a pixel, con pausa
            foreach (Point p in linea)
            {
                int yInvertida = (picCanvas.Height / pixelSize - 1 - p.Y) * pixelSize;

                g.FillRectangle(
                    Brushes.Black,
                    p.X * pixelSize,
                    yInvertida,
                    pixelSize,
                    pixelSize
                );

                picCanvas.Refresh();     // Actualizar dibujo
                await Task.Delay(1000);    // ⏱ velocidad del paso a paso (ajustable)
            }

            g.Dispose();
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
