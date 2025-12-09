namespace Graficación_Lineas
{
    partial class MenuCirculos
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
            menuStrip1 = new MenuStrip();
            circunferenciaToolStripMenuItem = new ToolStripMenuItem();
            ecuaciónParamétricaToolStripMenuItem = new ToolStripMenuItem();
            ecuaciónExplícitaToolStripMenuItem = new ToolStripMenuItem();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { circunferenciaToolStripMenuItem, ecuaciónParamétricaToolStripMenuItem, ecuaciónExplícitaToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(800, 28);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // circunferenciaToolStripMenuItem
            // 
            circunferenciaToolStripMenuItem.Name = "circunferenciaToolStripMenuItem";
            circunferenciaToolStripMenuItem.Size = new Size(117, 24);
            circunferenciaToolStripMenuItem.Text = "Circunferencia";
            circunferenciaToolStripMenuItem.Click += circunferenciaToolStripMenuItem_Click;
            // 
            // ecuaciónParamétricaToolStripMenuItem
            // 
            ecuaciónParamétricaToolStripMenuItem.Name = "ecuaciónParamétricaToolStripMenuItem";
            ecuaciónParamétricaToolStripMenuItem.Size = new Size(164, 24);
            ecuaciónParamétricaToolStripMenuItem.Text = "Ecuación Paramétrica";
            ecuaciónParamétricaToolStripMenuItem.Click += ecuaciónParamétricaToolStripMenuItem_Click;
            // 
            // ecuaciónExplícitaToolStripMenuItem
            // 
            ecuaciónExplícitaToolStripMenuItem.Name = "ecuaciónExplícitaToolStripMenuItem";
            ecuaciónExplícitaToolStripMenuItem.Size = new Size(142, 24);
            ecuaciónExplícitaToolStripMenuItem.Text = "Ecuación Explícita";
            ecuaciónExplícitaToolStripMenuItem.Click += ecuaciónExplícitaToolStripMenuItem_Click;
            // 
            // MenuCirculos
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(800, 543);
            Controls.Add(menuStrip1);
            IsMdiContainer = true;
            MainMenuStrip = menuStrip1;
            Name = "MenuCirculos";
            Text = "Menu Circulos";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem circunferenciaToolStripMenuItem;
        private ToolStripMenuItem ecuaciónParamétricaToolStripMenuItem;
        private ToolStripMenuItem ecuaciónExplícitaToolStripMenuItem;
    }
}