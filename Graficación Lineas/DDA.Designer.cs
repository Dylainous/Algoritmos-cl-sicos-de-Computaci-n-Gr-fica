namespace Graficación_Lineas
{
    partial class DDA
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(DDA));
            groupBox1 = new GroupBox();
            textBoxY2 = new TextBox();
            textBoxY1 = new TextBox();
            label4 = new Label();
            label3 = new Label();
            textBoxX2 = new TextBox();
            textBoxX1 = new TextBox();
            label2 = new Label();
            label1 = new Label();
            groupBox2 = new GroupBox();
            picCanvas = new PictureBox();
            groupBox3 = new GroupBox();
            btnLimpiar = new Button();
            btnGraficar = new Button();
            richTextBox1 = new RichTextBox();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picCanvas).BeginInit();
            groupBox3.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(textBoxY2);
            groupBox1.Controls.Add(textBoxY1);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(textBoxX2);
            groupBox1.Controls.Add(textBoxX1);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(18, 233);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(296, 124);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Coordenadas";
            groupBox1.Enter += groupBox1_Enter;
            // 
            // textBoxY2
            // 
            textBoxY2.Location = new Point(183, 67);
            textBoxY2.Name = "textBoxY2";
            textBoxY2.Size = new Size(85, 27);
            textBoxY2.TabIndex = 7;
            textBoxY2.TextChanged += textBoxY2_TextChanged;
            // 
            // textBoxY1
            // 
            textBoxY1.Location = new Point(183, 31);
            textBoxY1.Name = "textBoxY1";
            textBoxY1.Size = new Size(85, 27);
            textBoxY1.TabIndex = 6;
            textBoxY1.TextChanged += textBoxY1_TextChanged;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(152, 70);
            label4.Name = "label4";
            label4.Size = new Size(25, 20);
            label4.TabIndex = 5;
            label4.Text = "Y2";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(152, 34);
            label3.Name = "label3";
            label3.Size = new Size(25, 20);
            label3.TabIndex = 4;
            label3.Text = "Y1";
            // 
            // textBoxX2
            // 
            textBoxX2.Location = new Point(38, 67);
            textBoxX2.Name = "textBoxX2";
            textBoxX2.Size = new Size(85, 27);
            textBoxX2.TabIndex = 3;
            textBoxX2.TextChanged += textBoxX2_TextChanged;
            // 
            // textBoxX1
            // 
            textBoxX1.Location = new Point(38, 30);
            textBoxX1.Name = "textBoxX1";
            textBoxX1.Size = new Size(85, 27);
            textBoxX1.TabIndex = 2;
            textBoxX1.TextChanged += textBoxX1_TextChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(6, 70);
            label2.Name = "label2";
            label2.Size = new Size(26, 20);
            label2.TabIndex = 1;
            label2.Text = "X2";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(6, 33);
            label1.Name = "label1";
            label1.Size = new Size(26, 20);
            label1.TabIndex = 0;
            label1.Text = "X1";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(picCanvas);
            groupBox2.Location = new Point(325, 12);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(463, 426);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "Gráfico";
            // 
            // picCanvas
            // 
            picCanvas.Location = new Point(6, 26);
            picCanvas.Name = "picCanvas";
            picCanvas.Size = new Size(451, 394);
            picCanvas.TabIndex = 0;
            picCanvas.TabStop = false;
            picCanvas.Click += picCanvas_Click;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(btnLimpiar);
            groupBox3.Controls.Add(btnGraficar);
            groupBox3.Location = new Point(18, 363);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(296, 69);
            groupBox3.TabIndex = 2;
            groupBox3.TabStop = false;
            groupBox3.Text = "Acciones";
            // 
            // btnLimpiar
            // 
            btnLimpiar.Location = new Point(116, 26);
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
            richTextBox1.Location = new Point(8, 12);
            richTextBox1.Name = "richTextBox1";
            richTextBox1.ReadOnly = true;
            richTextBox1.Size = new Size(306, 215);
            richTextBox1.TabIndex = 3;
            richTextBox1.Text = resources.GetString("richTextBox1.Text");
            // 
            // DDA
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Silver;
            ClientSize = new Size(800, 450);
            Controls.Add(richTextBox1);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Name = "DDA";
            Text = "Algoritmo DDA";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)picCanvas).EndInit();
            groupBox3.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private Label label3;
        private TextBox textBoxX2;
        private TextBox textBoxX1;
        private Label label2;
        private Label label1;
        private TextBox textBoxY2;
        private TextBox textBoxY1;
        private Label label4;
        private GroupBox groupBox2;
        private PictureBox picCanvas;
        private GroupBox groupBox3;
        private Button btnLimpiar;
        private Button btnGraficar;
        private RichTextBox richTextBox1;
    }
}
