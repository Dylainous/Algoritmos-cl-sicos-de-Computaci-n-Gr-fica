namespace Graficación_Lineas
{
    partial class MenuLineas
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
            bresenhamToolStripMenuItem = new ToolStripMenuItem();
            dDAToolStripMenuItem = new ToolStripMenuItem();
            wuToolStripMenuItem = new ToolStripMenuItem();
            incrementalToolStripMenuItem = new ToolStripMenuItem();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { bresenhamToolStripMenuItem, dDAToolStripMenuItem, wuToolStripMenuItem, incrementalToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(800, 28);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // bresenhamToolStripMenuItem
            // 
            bresenhamToolStripMenuItem.Name = "bresenhamToolStripMenuItem";
            bresenhamToolStripMenuItem.Size = new Size(96, 24);
            bresenhamToolStripMenuItem.Text = "Bresenham";
            bresenhamToolStripMenuItem.Click += bresenhamToolStripMenuItem_Click;
            // 
            // dDAToolStripMenuItem
            // 
            dDAToolStripMenuItem.Name = "dDAToolStripMenuItem";
            dDAToolStripMenuItem.Size = new Size(55, 24);
            dDAToolStripMenuItem.Text = "DDA";
            dDAToolStripMenuItem.Click += dDAToolStripMenuItem_Click;
            // 
            // wuToolStripMenuItem
            // 
            wuToolStripMenuItem.Name = "wuToolStripMenuItem";
            wuToolStripMenuItem.Size = new Size(45, 24);
            wuToolStripMenuItem.Text = "Wu";
            wuToolStripMenuItem.Click += wuToolStripMenuItem_Click;
            // 
            // incrementalToolStripMenuItem
            // 
            incrementalToolStripMenuItem.Name = "incrementalToolStripMenuItem";
            incrementalToolStripMenuItem.Size = new Size(101, 24);
            incrementalToolStripMenuItem.Text = "Incremental";
            incrementalToolStripMenuItem.Click += incrementalToolStripMenuItem_Click;
            // 
            // MenuLineas
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 543);
            Controls.Add(menuStrip1);
            IsMdiContainer = true;
            MainMenuStrip = menuStrip1;
            Name = "MenuLineas";
            Text = "Menu Lineas";
            Load += MenuPrincipal_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem bresenhamToolStripMenuItem;
        private ToolStripMenuItem dDAToolStripMenuItem;
        private ToolStripMenuItem wuToolStripMenuItem;
        private ToolStripMenuItem incrementalToolStripMenuItem;
    }
}