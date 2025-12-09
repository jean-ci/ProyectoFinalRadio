namespace ProyectoFinalRadio.Presentacion.Bloques
{
    partial class FrmBloqueAsignarCanciones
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
            groupBox1 = new GroupBox();
            lstDisponibles = new ListBox();
            groupBox2 = new GroupBox();
            lstBloque = new ListBox();
            btnAgregar = new Button();
            btnQuitar = new Button();
            label1 = new Label();
            lblDuracion = new Label();
            btnGuardar = new Button();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(lstDisponibles);
            groupBox1.Location = new Point(12, 148);
            groupBox1.Margin = new Padding(3, 2, 3, 2);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(3, 2, 3, 2);
            groupBox1.Size = new Size(308, 140);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Canciones Disponibles";
            // 
            // lstDisponibles
            // 
            lstDisponibles.FormattingEnabled = true;
            lstDisponibles.Location = new Point(13, 31);
            lstDisponibles.Margin = new Padding(3, 2, 3, 2);
            lstDisponibles.Name = "lstDisponibles";
            lstDisponibles.Size = new Size(174, 94);
            lstDisponibles.TabIndex = 0;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(lstBloque);
            groupBox2.Location = new Point(12, 11);
            groupBox2.Margin = new Padding(3, 2, 3, 2);
            groupBox2.Name = "groupBox2";
            groupBox2.Padding = new Padding(3, 2, 3, 2);
            groupBox2.Size = new Size(308, 133);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "Canciones de Bloque";
            // 
            // lstBloque
            // 
            lstBloque.FormattingEnabled = true;
            lstBloque.Location = new Point(13, 25);
            lstBloque.Margin = new Padding(3, 2, 3, 2);
            lstBloque.Name = "lstBloque";
            lstBloque.Size = new Size(174, 94);
            lstBloque.TabIndex = 0;
            // 
            // btnAgregar
            // 
            btnAgregar.Location = new Point(391, 70);
            btnAgregar.Margin = new Padding(3, 2, 3, 2);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(109, 29);
            btnAgregar.TabIndex = 2;
            btnAgregar.Text = "AGREGAR";
            btnAgregar.UseVisualStyleBackColor = true;
            btnAgregar.Click += btnAgregar_Click;
            // 
            // btnQuitar
            // 
            btnQuitar.Location = new Point(391, 131);
            btnQuitar.Margin = new Padding(3, 2, 3, 2);
            btnQuitar.Name = "btnQuitar";
            btnQuitar.Size = new Size(109, 29);
            btnQuitar.TabIndex = 3;
            btnQuitar.Text = "QUITAR";
            btnQuitar.UseVisualStyleBackColor = true;
            btnQuitar.Click += btnQuitar_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 302);
            label1.Name = "label1";
            label1.Size = new Size(151, 15);
            label1.TabIndex = 4;
            label1.Text = "Duración Total del Bloque : ";
            // 
            // lblDuracion
            // 
            lblDuracion.AutoSize = true;
            lblDuracion.Location = new Point(169, 302);
            lblDuracion.Name = "lblDuracion";
            lblDuracion.Size = new Size(69, 15);
            lblDuracion.TabIndex = 5;
            lblDuracion.Text = "duracion.....";
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(355, 208);
            btnGuardar.Margin = new Padding(3, 2, 3, 2);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(169, 29);
            btnGuardar.TabIndex = 6;
            btnGuardar.Text = "GUARDAR CAMBIOS";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // FrmBloqueAsignarCanciones
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(547, 330);
            Controls.Add(btnGuardar);
            Controls.Add(lblDuracion);
            Controls.Add(label1);
            Controls.Add(btnQuitar);
            Controls.Add(btnAgregar);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Margin = new Padding(3, 2, 3, 2);
            Name = "FrmBloqueAsignarCanciones";
            Text = "FrmBloqueAsignarCanciones";
            groupBox1.ResumeLayout(false);
            groupBox2.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private Button btnAgregar;
        private Button btnQuitar;
        private ListBox lstDisponibles;
        private Label label1;
        private Label lblDuracion;
        private Button btnGuardar;
        private ListBox lstBloque;
    }
}