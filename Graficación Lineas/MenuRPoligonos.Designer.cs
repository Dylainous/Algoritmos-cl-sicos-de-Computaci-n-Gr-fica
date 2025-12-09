namespace Graficación_Lineas
{
    partial class MenuRPoligonos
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
            sutherlandHodgmanToolStripMenuItem = new ToolStripMenuItem();
            weilerAthertonToolStripMenuItem = new ToolStripMenuItem();
            liangBarskyToolStripMenuItem = new ToolStripMenuItem();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { sutherlandHodgmanToolStripMenuItem, weilerAthertonToolStripMenuItem, liangBarskyToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(800, 28);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // sutherlandHodgmanToolStripMenuItem
            // 
            sutherlandHodgmanToolStripMenuItem.Name = "sutherlandHodgmanToolStripMenuItem";
            sutherlandHodgmanToolStripMenuItem.Size = new Size(167, 24);
            sutherlandHodgmanToolStripMenuItem.Text = "Sutherland-Hodgman";
            sutherlandHodgmanToolStripMenuItem.Click += sutherlandHodgmanToolStripMenuItem_Click;
            // 
            // weilerAthertonToolStripMenuItem
            // 
            weilerAthertonToolStripMenuItem.Name = "weilerAthertonToolStripMenuItem";
            weilerAthertonToolStripMenuItem.Size = new Size(131, 24);
            weilerAthertonToolStripMenuItem.Text = "Weiler–Atherton";
            weilerAthertonToolStripMenuItem.Click += weilerAthertonToolStripMenuItem_Click;
            // 
            // liangBarskyToolStripMenuItem
            // 
            liangBarskyToolStripMenuItem.Name = "liangBarskyToolStripMenuItem";
            liangBarskyToolStripMenuItem.Size = new Size(172, 24);
            liangBarskyToolStripMenuItem.Text = "Liang–Barsky Polígono";
            liangBarskyToolStripMenuItem.Click += liangBarskyToolStripMenuItem_Click;
            // 
            // MenuRPoligonos
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 543);
            Controls.Add(menuStrip1);
            IsMdiContainer = true;
            MainMenuStrip = menuStrip1;
            Name = "MenuRPoligonos";
            Text = "Menú Recorte Polígonos";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem sutherlandHodgmanToolStripMenuItem;
        private ToolStripMenuItem weilerAthertonToolStripMenuItem;
        private ToolStripMenuItem liangBarskyToolStripMenuItem;
    }
}