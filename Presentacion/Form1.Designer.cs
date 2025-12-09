namespace ProyectoFinalRadio
{
    partial class Form1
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            menuStrip1 = new MenuStrip();
            gestionToolStripMenuItem = new ToolStripMenuItem();
            cancionesToolStripMenuItem = new ToolStripMenuItem();
            bloquesMusicalesToolStripMenuItem = new ToolStripMenuItem();
            programasToolStripMenuItem = new ToolStripMenuItem();
            reaccionesToolStripMenuItem = new ToolStripMenuItem();
            analisisToolStripMenuItem = new ToolStripMenuItem();
            reportesToolStripMenuItem = new ToolStripMenuItem();
            archivoToolStripMenuItem = new ToolStripMenuItem();
            salirToolStripMenuItem = new ToolStripMenuItem();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { gestionToolStripMenuItem, analisisToolStripMenuItem, archivoToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Padding = new Padding(5, 2, 0, 2);
            menuStrip1.Size = new Size(543, 24);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // gestionToolStripMenuItem
            // 
            gestionToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { cancionesToolStripMenuItem, bloquesMusicalesToolStripMenuItem, programasToolStripMenuItem, reaccionesToolStripMenuItem });
            gestionToolStripMenuItem.Name = "gestionToolStripMenuItem";
            gestionToolStripMenuItem.Size = new Size(53, 20);
            gestionToolStripMenuItem.Text = "Gestor";
            // 
            // cancionesToolStripMenuItem
            // 
            cancionesToolStripMenuItem.Name = "cancionesToolStripMenuItem";
            cancionesToolStripMenuItem.Size = new Size(180, 22);
            cancionesToolStripMenuItem.Text = "Canciones";
            cancionesToolStripMenuItem.Click += cancionesToolStripMenuItem_Click;
            // 
            // bloquesMusicalesToolStripMenuItem
            // 
            bloquesMusicalesToolStripMenuItem.Name = "bloquesMusicalesToolStripMenuItem";
            bloquesMusicalesToolStripMenuItem.Size = new Size(180, 22);
            bloquesMusicalesToolStripMenuItem.Text = "Bloques";
            bloquesMusicalesToolStripMenuItem.Click += bloquesMusicalesToolStripMenuItem_Click;
            // 
            // programasToolStripMenuItem
            // 
            programasToolStripMenuItem.Name = "programasToolStripMenuItem";
            programasToolStripMenuItem.Size = new Size(180, 22);
            programasToolStripMenuItem.Text = "Programas";
            programasToolStripMenuItem.Click += programasToolStripMenuItem_Click;
            // 
            // reaccionesToolStripMenuItem
            // 
            reaccionesToolStripMenuItem.Name = "reaccionesToolStripMenuItem";
            reaccionesToolStripMenuItem.Size = new Size(180, 22);
            reaccionesToolStripMenuItem.Text = "Reacciones";
            reaccionesToolStripMenuItem.Click += reaccionesToolStripMenuItem_Click;
            // 
            // analisisToolStripMenuItem
            // 
            analisisToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { reportesToolStripMenuItem });
            analisisToolStripMenuItem.Name = "analisisToolStripMenuItem";
            analisisToolStripMenuItem.Size = new Size(59, 20);
            analisisToolStripMenuItem.Text = "Análisis";
            // 
            // reportesToolStripMenuItem
            // 
            reportesToolStripMenuItem.Name = "reportesToolStripMenuItem";
            reportesToolStripMenuItem.Size = new Size(180, 22);
            reportesToolStripMenuItem.Text = "Reportes";
            reportesToolStripMenuItem.Click += reportesToolStripMenuItem_Click;
            // 
            // archivoToolStripMenuItem
            // 
            archivoToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { salirToolStripMenuItem });
            archivoToolStripMenuItem.Name = "archivoToolStripMenuItem";
            archivoToolStripMenuItem.Size = new Size(53, 20);
            archivoToolStripMenuItem.Text = "Ayuda";
            // 
            // salirToolStripMenuItem
            // 
            salirToolStripMenuItem.Name = "salirToolStripMenuItem";
            salirToolStripMenuItem.Size = new Size(96, 22);
            salirToolStripMenuItem.Text = "Salir";
            salirToolStripMenuItem.Click += salirToolStripMenuItem_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Zoom;
            ClientSize = new Size(543, 317);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Margin = new Padding(3, 2, 3, 2);
            Name = "Form1";
            Text = "Form1";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem archivoToolStripMenuItem;
        private ToolStripMenuItem salirToolStripMenuItem;
        private ToolStripMenuItem gestionToolStripMenuItem;
        private ToolStripMenuItem cancionesToolStripMenuItem;
        private ToolStripMenuItem programasToolStripMenuItem;
        private ToolStripMenuItem bloquesMusicalesToolStripMenuItem;
        private ToolStripMenuItem reaccionesToolStripMenuItem;
        private ToolStripMenuItem analisisToolStripMenuItem;
        private ToolStripMenuItem reportesToolStripMenuItem;
    }
}
