namespace Graficación_Lineas
{
    partial class CircunferenciaExplicita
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CircunferenciaExplicita));
            groupBox1 = new GroupBox();
            textBoxRadio = new TextBox();
            textBoxY = new TextBox();
            textBoxX = new TextBox();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            groupBox2 = new GroupBox();
            btnLimpiar = new Button();
            btnDibujar = new Button();
            groupBox3 = new GroupBox();
            picCanvas = new PictureBox();
            richTextBox1 = new RichTextBox();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picCanvas).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(textBoxRadio);
            groupBox1.Controls.Add(textBoxY);
            groupBox1.Controls.Add(textBoxX);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(12, 220);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(232, 130);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Datos";
            // 
            // textBoxRadio
            // 
            textBoxRadio.Location = new Point(77, 92);
            textBoxRadio.Name = "textBoxRadio";
            textBoxRadio.Size = new Size(125, 27);
            textBoxRadio.TabIndex = 5;
            textBoxRadio.TextChanged += textBoxRadio_TextChanged;
            // 
            // textBoxY
            // 
            textBoxY.Location = new Point(77, 60);
            textBoxY.Name = "textBoxY";
            textBoxY.Size = new Size(125, 27);
            textBoxY.TabIndex = 4;
            // 
            // textBoxX
            // 
            textBoxX.Location = new Point(78, 29);
            textBoxX.Name = "textBoxX";
            textBoxX.Size = new Size(125, 27);
            textBoxX.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(6, 63);
            label3.Name = "label3";
            label3.Size = new Size(65, 20);
            label3.TabIndex = 2;
            label3.Text = "Centro Y";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(6, 32);
            label2.Name = "label2";
            label2.Size = new Size(66, 20);
            label2.TabIndex = 1;
            label2.Text = "Centro X";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(6, 95);
            label1.Name = "label1";
            label1.Size = new Size(48, 20);
            label1.TabIndex = 0;
            label1.Text = "Radio";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(btnLimpiar);
            groupBox2.Controls.Add(btnDibujar);
            groupBox2.Location = new Point(12, 356);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(232, 76);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "Acciones";
            // 
            // btnLimpiar
            // 
            btnLimpiar.Location = new Point(122, 26);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(94, 29);
            btnLimpiar.TabIndex = 1;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = true;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // btnDibujar
            // 
            btnDibujar.Location = new Point(6, 26);
            btnDibujar.Name = "btnDibujar";
            btnDibujar.Size = new Size(94, 29);
            btnDibujar.TabIndex = 0;
            btnDibujar.Text = "Dibujar";
            btnDibujar.UseVisualStyleBackColor = true;
            btnDibujar.Click += btnDibujar_Click;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(picCanvas);
            groupBox3.Location = new Point(267, 12);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(521, 426);
            groupBox3.TabIndex = 2;
            groupBox3.TabStop = false;
            groupBox3.Text = "Gráfico";
            // 
            // picCanvas
            // 
            picCanvas.Location = new Point(18, 29);
            picCanvas.Name = "picCanvas";
            picCanvas.Size = new Size(497, 391);
            picCanvas.TabIndex = 0;
            picCanvas.TabStop = false;
            picCanvas.MouseClick += picCanvas_MouseClick;
            // 
            // richTextBox1
            // 
            richTextBox1.Location = new Point(12, 12);
            richTextBox1.Name = "richTextBox1";
            richTextBox1.ReadOnly = true;
            richTextBox1.Size = new Size(232, 202);
            richTextBox1.TabIndex = 3;
            richTextBox1.Text = resources.GetString("richTextBox1.Text");
            // 
            // CircunferenciaExplicita
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Silver;
            ClientSize = new Size(800, 450);
            Controls.Add(richTextBox1);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Name = "CircunferenciaExplicita";
            Text = "Ecuación Explícita";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)picCanvas).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private Label label2;
        private Label label1;
        private TextBox textBoxRadio;
        private TextBox textBoxY;
        private TextBox textBoxX;
        private Label label3;
        private GroupBox groupBox2;
        private Button btnLimpiar;
        private Button btnDibujar;
        private GroupBox groupBox3;
        private PictureBox picCanvas;
        private RichTextBox richTextBox1;
    }
}