namespace Graficación_Lineas
{
    partial class MenuRLineas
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
            cohenSutherlandToolStripMenuItem = new ToolStripMenuItem();
            liangBarskyToolStripMenuItem = new ToolStripMenuItem();
            nichollLeeNichollToolStripMenuItem = new ToolStripMenuItem();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { cohenSutherlandToolStripMenuItem, liangBarskyToolStripMenuItem, nichollLeeNichollToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(800, 28);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // cohenSutherlandToolStripMenuItem
            // 
            cohenSutherlandToolStripMenuItem.Name = "cohenSutherlandToolStripMenuItem";
            cohenSutherlandToolStripMenuItem.Size = new Size(142, 24);
            cohenSutherlandToolStripMenuItem.Text = "Cohen-Sutherland";
            cohenSutherlandToolStripMenuItem.Click += cohenSutherlandToolStripMenuItem_Click;
            // 
            // liangBarskyToolStripMenuItem
            // 
            liangBarskyToolStripMenuItem.Name = "liangBarskyToolStripMenuItem";
            liangBarskyToolStripMenuItem.Size = new Size(109, 24);
            liangBarskyToolStripMenuItem.Text = "Liang–Barsky";
            liangBarskyToolStripMenuItem.Click += liangBarskyToolStripMenuItem_Click;
            // 
            // nichollLeeNichollToolStripMenuItem
            // 
            nichollLeeNichollToolStripMenuItem.Name = "nichollLeeNichollToolStripMenuItem";
            nichollLeeNichollToolStripMenuItem.Size = new Size(156, 24);
            nichollLeeNichollToolStripMenuItem.Text = "Nicholl–Lee–Nicholl";
            nichollLeeNichollToolStripMenuItem.Click += nichollLeeNichollToolStripMenuItem_Click;
            // 
            // MenuRLineas
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 543);
            Controls.Add(menuStrip1);
            IsMdiContainer = true;
            MainMenuStrip = menuStrip1;
            Name = "MenuRLineas";
            Text = "Menú Recorte de Líneas";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem cohenSutherlandToolStripMenuItem;
        private ToolStripMenuItem liangBarskyToolStripMenuItem;
        private ToolStripMenuItem nichollLeeNichollToolStripMenuItem;
    }
}