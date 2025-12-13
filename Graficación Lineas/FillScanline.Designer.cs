namespace Graficación_Lineas
{
    partial class FillScanline
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FillScanline));
            groupBox1 = new GroupBox();
            picCanvas = new PictureBox();
            comboBoxFiguras = new ComboBox();
            groupBox2 = new GroupBox();
            groupBox3 = new GroupBox();
            btnRellenar = new Button();
            btnLimpiar = new Button();
            btnGraficar = new Button();
            richTextBox1 = new RichTextBox();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picCanvas).BeginInit();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(picCanvas);
            groupBox1.Location = new Point(228, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(560, 426);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Grafico";
            // 
            // picCanvas
            // 
            picCanvas.Location = new Point(6, 26);
            picCanvas.Name = "picCanvas";
            picCanvas.Size = new Size(548, 394);
            picCanvas.TabIndex = 0;
            picCanvas.TabStop = false;
            picCanvas.Paint += picCanvas_Paint;
            picCanvas.MouseClick += picCanvas_MouseClick;
            // 
            // comboBoxFiguras
            // 
            comboBoxFiguras.FormattingEnabled = true;
            comboBoxFiguras.Location = new Point(6, 26);
            comboBoxFiguras.Name = "comboBoxFiguras";
            comboBoxFiguras.Size = new Size(151, 28);
            comboBoxFiguras.TabIndex = 1;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(comboBoxFiguras);
            groupBox2.Location = new Point(12, 250);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(210, 61);
            groupBox2.TabIndex = 2;
            groupBox2.TabStop = false;
            groupBox2.Text = "Opciones de figura";
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(btnRellenar);
            groupBox3.Controls.Add(btnLimpiar);
            groupBox3.Controls.Add(btnGraficar);
            groupBox3.Location = new Point(12, 317);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(210, 115);
            groupBox3.TabIndex = 3;
            groupBox3.TabStop = false;
            groupBox3.Text = "Acciones";
            // 
            // btnRellenar
            // 
            btnRellenar.Location = new Point(63, 61);
            btnRellenar.Name = "btnRellenar";
            btnRellenar.Size = new Size(94, 29);
            btnRellenar.TabIndex = 2;
            btnRellenar.Text = "Rellenar";
            btnRellenar.UseVisualStyleBackColor = true;
            btnRellenar.Click += btnRellenar_Click;
            // 
            // btnLimpiar
            // 
            btnLimpiar.Location = new Point(106, 26);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(94, 29);
            btnLimpiar.TabIndex = 1;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = true;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // btnGraficar
            // 
            btnGraficar.Location = new Point(6, 26);
            btnGraficar.Name = "btnGraficar";
            btnGraficar.Size = new Size(94, 29);
            btnGraficar.TabIndex = 0;
            btnGraficar.Text = "Graficar";
            btnGraficar.UseVisualStyleBackColor = true;
            btnGraficar.Click += btnGraficar_Click;
            // 
            // richTextBox1
            // 
            richTextBox1.Location = new Point(12, 12);
            richTextBox1.Name = "richTextBox1";
            richTextBox1.ReadOnly = true;
            richTextBox1.Size = new Size(210, 232);
            richTextBox1.TabIndex = 4;
            richTextBox1.Text = resources.GetString("richTextBox1.Text");
            // 
            // FillScanline
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Silver;
            ClientSize = new Size(800, 450);
            Controls.Add(richTextBox1);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Name = "FillScanline";
            Text = "FillScanline";
            groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)picCanvas).EndInit();
            groupBox2.ResumeLayout(false);
            groupBox3.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private ComboBox comboBoxFiguras;
        private GroupBox groupBox2;
        private GroupBox groupBox3;
        private Button btnLimpiar;
        private Button btnGraficar;
        private PictureBox picCanvas;
        private Button btnRellenar;
        private RichTextBox richTextBox1;
    }
}