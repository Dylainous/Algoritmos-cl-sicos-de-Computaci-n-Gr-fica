namespace Graficación_Lineas
{
    partial class Principal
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
            label1 = new Label();
            label2 = new Label();
            groupBox1 = new GroupBox();
            btnRPoligonos = new Button();
            btnRLineas = new Button();
            btnRelleno = new Button();
            btnCirculos = new Button();
            btnLineas = new Button();
            pictureBoxAnimado = new PictureBox();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxAnimado).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 20F);
            label1.Location = new Point(186, 9);
            label1.Name = "label1";
            label1.Size = new Size(421, 46);
            label1.TabIndex = 0;
            label1.Text = "Algoritmos Fundamentales";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 20F);
            label2.Location = new Point(225, 55);
            label2.Name = "label2";
            label2.Size = new Size(334, 46);
            label2.TabIndex = 1;
            label2.Text = "Computación Gráfica";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btnRPoligonos);
            groupBox1.Controls.Add(btnRLineas);
            groupBox1.Controls.Add(btnRelleno);
            groupBox1.Controls.Add(btnCirculos);
            groupBox1.Controls.Add(btnLineas);
            groupBox1.Location = new Point(12, 304);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(776, 125);
            groupBox1.TabIndex = 2;
            groupBox1.TabStop = false;
            groupBox1.Text = "Opciones";
            // 
            // btnRPoligonos
            // 
            btnRPoligonos.Location = new Point(474, 26);
            btnRPoligonos.Name = "btnRPoligonos";
            btnRPoligonos.Size = new Size(274, 29);
            btnRPoligonos.TabIndex = 4;
            btnRPoligonos.Text = "Algoritmo de recorte de polígonos";
            btnRPoligonos.UseVisualStyleBackColor = true;
            btnRPoligonos.Click += btnRPoligonos_Click;
            // 
            // btnRLineas
            // 
            btnRLineas.Location = new Point(226, 26);
            btnRLineas.Name = "btnRLineas";
            btnRLineas.Size = new Size(228, 29);
            btnRLineas.TabIndex = 3;
            btnRLineas.Text = "Algoritmo de recorte de líneas";
            btnRLineas.UseVisualStyleBackColor = true;
            btnRLineas.Click += btnRLineas_Click;
            // 
            // btnRelleno
            // 
            btnRelleno.Location = new Point(40, 26);
            btnRelleno.Name = "btnRelleno";
            btnRelleno.Size = new Size(163, 29);
            btnRelleno.TabIndex = 2;
            btnRelleno.Text = "Algoritmos de relleno";
            btnRelleno.UseVisualStyleBackColor = true;
            btnRelleno.Click += btnRelleno_Click;
            // 
            // btnCirculos
            // 
            btnCirculos.Location = new Point(401, 74);
            btnCirculos.Name = "btnCirculos";
            btnCirculos.Size = new Size(146, 29);
            btnCirculos.TabIndex = 1;
            btnCirculos.Text = "Trazado de círculos";
            btnCirculos.UseVisualStyleBackColor = true;
            btnCirculos.Click += btnCirculos_Click;
            // 
            // btnLineas
            // 
            btnLineas.Location = new Point(152, 74);
            btnLineas.Name = "btnLineas";
            btnLineas.Size = new Size(143, 29);
            btnLineas.TabIndex = 0;
            btnLineas.Text = "Trazado de líneas";
            btnLineas.UseVisualStyleBackColor = true;
            btnLineas.Click += btnLineas_Click;
            // 
            // pictureBoxAnimado
            // 
            pictureBoxAnimado.Image = Properties.Resources._5_cell;
            pictureBoxAnimado.Location = new Point(300, 118);
            pictureBoxAnimado.Name = "pictureBoxAnimado";
            pictureBoxAnimado.Size = new Size(188, 180);
            pictureBoxAnimado.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBoxAnimado.TabIndex = 3;
            pictureBoxAnimado.TabStop = false;
            // 
            // Principal
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(128, 128, 255);
            ClientSize = new Size(800, 450);
            Controls.Add(pictureBoxAnimado);
            Controls.Add(groupBox1);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Principal";
            Text = "Algoritmos Fundamentales de la Computación Gráfica";
            Load += Principal_Load;
            groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBoxAnimado).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private GroupBox groupBox1;
        private Button btnRPoligonos;
        private Button btnRLineas;
        private Button btnRelleno;
        private Button btnCirculos;
        private Button btnLineas;
        private PictureBox pictureBoxAnimado;
    }
}