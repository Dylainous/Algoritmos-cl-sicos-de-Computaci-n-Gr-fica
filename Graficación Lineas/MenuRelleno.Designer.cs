namespace Graficación_Lineas
{
    partial class MenuRelleno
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
            floodFillToolStripMenuItem = new ToolStripMenuItem();
            fillScanlineToolStripMenuItem = new ToolStripMenuItem();
            boundaryFillToolStripMenuItem = new ToolStripMenuItem();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { floodFillToolStripMenuItem, fillScanlineToolStripMenuItem, boundaryFillToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(800, 28);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // floodFillToolStripMenuItem
            // 
            floodFillToolStripMenuItem.Name = "floodFillToolStripMenuItem";
            floodFillToolStripMenuItem.Size = new Size(80, 24);
            floodFillToolStripMenuItem.Text = "FloodFill";
            floodFillToolStripMenuItem.Click += floodFillToolStripMenuItem_Click;
            // 
            // fillScanlineToolStripMenuItem
            // 
            fillScanlineToolStripMenuItem.Name = "fillScanlineToolStripMenuItem";
            fillScanlineToolStripMenuItem.Size = new Size(97, 24);
            fillScanlineToolStripMenuItem.Text = "FillScanline";
            fillScanlineToolStripMenuItem.Click += fillScanlineToolStripMenuItem_Click;
            // 
            // boundaryFillToolStripMenuItem
            // 
            boundaryFillToolStripMenuItem.Name = "boundaryFillToolStripMenuItem";
            boundaryFillToolStripMenuItem.Size = new Size(105, 24);
            boundaryFillToolStripMenuItem.Text = "BoundaryFill";
            boundaryFillToolStripMenuItem.Click += boundaryFillToolStripMenuItem_Click;
            // 
            // MenuRelleno
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 543);
            Controls.Add(menuStrip1);
            IsMdiContainer = true;
            MainMenuStrip = menuStrip1;
            Name = "MenuRelleno";
            Text = "Menu Relleno";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem floodFillToolStripMenuItem;
        private ToolStripMenuItem fillScanlineToolStripMenuItem;
        private ToolStripMenuItem boundaryFillToolStripMenuItem;
    }
}