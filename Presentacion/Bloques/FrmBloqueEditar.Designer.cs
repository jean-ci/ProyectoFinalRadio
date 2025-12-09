namespace ProyectoFinalRadio.Presentacion.Bloques
{
    partial class FrmBloqueEditar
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
            cmbProgramas = new ComboBox();
            label1 = new Label();
            label2 = new Label();
            btnGuardar = new Button();
            btnCerrar = new Button();
            dtFecha = new DateTimePicker();
            SuspendLayout();
            // 
            // cmbProgramas
            // 
            cmbProgramas.FormattingEnabled = true;
            cmbProgramas.Location = new Point(173, 35);
            cmbProgramas.Margin = new Padding(3, 2, 3, 2);
            cmbProgramas.Name = "cmbProgramas";
            cmbProgramas.Size = new Size(238, 23);
            cmbProgramas.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(33, 38);
            label1.Name = "label1";
            label1.Size = new Size(114, 15);
            label1.TabIndex = 1;
            label1.Text = "Programa de Radio :";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(33, 84);
            label2.Name = "label2";
            label2.Size = new Size(103, 15);
            label2.TabIndex = 2;
            label2.Text = "Fecha del Bloque :";
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(173, 131);
            btnGuardar.Margin = new Padding(3, 2, 3, 2);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(105, 27);
            btnGuardar.TabIndex = 3;
            btnGuardar.Text = "GUARDAR";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnCerrar
            // 
            btnCerrar.Location = new Point(305, 131);
            btnCerrar.Margin = new Padding(3, 2, 3, 2);
            btnCerrar.Name = "btnCerrar";
            btnCerrar.Size = new Size(105, 27);
            btnCerrar.TabIndex = 4;
            btnCerrar.Text = "CERRAR";
            btnCerrar.UseVisualStyleBackColor = true;
            btnCerrar.Click += btnCerrar_Click;
            // 
            // dtFecha
            // 
            dtFecha.Location = new Point(173, 78);
            dtFecha.Margin = new Padding(3, 2, 3, 2);
            dtFecha.Name = "dtFecha";
            dtFecha.Size = new Size(238, 23);
            dtFecha.TabIndex = 5;
            // 
            // FrmBloqueEditar
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(458, 196);
            Controls.Add(dtFecha);
            Controls.Add(btnCerrar);
            Controls.Add(btnGuardar);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(cmbProgramas);
            Margin = new Padding(3, 2, 3, 2);
            Name = "FrmBloqueEditar";
            Text = "FrmBloquesLista";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cmbProgramas;
        private Label label1;
        private Label label2;
        private Button btnGuardar;
        private Button btnCerrar;
        private DateTimePicker dtFecha;
    }
}