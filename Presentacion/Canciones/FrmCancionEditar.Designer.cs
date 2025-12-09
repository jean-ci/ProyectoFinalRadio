namespace ProyectoFinalRadio.Services.Presentacion.Canciones
{
    partial class FrmCancionEditar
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
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            txtTitulo = new TextBox();
            txtArtista = new TextBox();
            txtDuracion = new TextBox();
            numAnio = new NumericUpDown();
            cboGenero = new ComboBox();
            numSufrimiento = new NumericUpDown();
            btnGuardar = new Button();
            btnCancelar = new Button();
            ((System.ComponentModel.ISupportInitialize)numAnio).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numSufrimiento).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(40, 32);
            label1.Name = "label1";
            label1.Size = new Size(51, 15);
            label1.TabIndex = 0;
            label1.Text = "TITULO :";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(40, 81);
            label2.Name = "label2";
            label2.Size = new Size(55, 15);
            label2.TabIndex = 1;
            label2.Text = "ARTISTA :";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(40, 133);
            label3.Name = "label3";
            label3.Size = new Size(39, 15);
            label3.TabIndex = 2;
            label3.Text = "AÑO :";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(40, 178);
            label4.Name = "label4";
            label4.Size = new Size(58, 15);
            label4.TabIndex = 3;
            label4.Text = "GENERO :";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(40, 222);
            label5.Name = "label5";
            label5.Size = new Size(73, 15);
            label5.TabIndex = 4;
            label5.Text = "DURACION :";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(40, 266);
            label6.Name = "label6";
            label6.Size = new Size(113, 15);
            label6.TabIndex = 5;
            label6.Text = "# DE SUFRIMIENTO :";
            // 
            // txtTitulo
            // 
            txtTitulo.Location = new Point(175, 32);
            txtTitulo.Margin = new Padding(3, 2, 3, 2);
            txtTitulo.Name = "txtTitulo";
            txtTitulo.Size = new Size(193, 23);
            txtTitulo.TabIndex = 6;
            // 
            // txtArtista
            // 
            txtArtista.Location = new Point(175, 79);
            txtArtista.Margin = new Padding(3, 2, 3, 2);
            txtArtista.Name = "txtArtista";
            txtArtista.Size = new Size(193, 23);
            txtArtista.TabIndex = 7;
            // 
            // txtDuracion
            // 
            txtDuracion.Location = new Point(175, 222);
            txtDuracion.Margin = new Padding(3, 2, 3, 2);
            txtDuracion.Name = "txtDuracion";
            txtDuracion.Size = new Size(193, 23);
            txtDuracion.TabIndex = 10;
            // 
            // numAnio
            // 
            numAnio.Location = new Point(178, 131);
            numAnio.Margin = new Padding(3, 2, 3, 2);
            numAnio.Maximum = new decimal(new int[] { 2025, 0, 0, 0 });
            numAnio.Minimum = new decimal(new int[] { 1900, 0, 0, 0 });
            numAnio.Name = "numAnio";
            numAnio.Size = new Size(102, 23);
            numAnio.TabIndex = 12;
            numAnio.Value = new decimal(new int[] { 2025, 0, 0, 0 });
            // 
            // cboGenero
            // 
            cboGenero.FormattingEnabled = true;
            cboGenero.Location = new Point(175, 178);
            cboGenero.Margin = new Padding(3, 2, 3, 2);
            cboGenero.Name = "cboGenero";
            cboGenero.Size = new Size(141, 23);
            cboGenero.TabIndex = 13;
            // 
            // numSufrimiento
            // 
            numSufrimiento.Location = new Point(178, 266);
            numSufrimiento.Margin = new Padding(3, 2, 3, 2);
            numSufrimiento.Name = "numSufrimiento";
            numSufrimiento.Size = new Size(102, 23);
            numSufrimiento.TabIndex = 14;
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(445, 100);
            btnGuardar.Margin = new Padding(3, 2, 3, 2);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(130, 28);
            btnGuardar.TabIndex = 15;
            btnGuardar.Text = "GUARDAR";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click_1;
            // 
            // btnCancelar
            // 
            btnCancelar.Location = new Point(445, 153);
            btnCancelar.Margin = new Padding(3, 2, 3, 2);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(130, 28);
            btnCancelar.TabIndex = 16;
            btnCancelar.Text = "CANCELAR";
            btnCancelar.UseVisualStyleBackColor = true;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // FrmCancionEditar
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(603, 303);
            Controls.Add(btnCancelar);
            Controls.Add(btnGuardar);
            Controls.Add(numSufrimiento);
            Controls.Add(cboGenero);
            Controls.Add(numAnio);
            Controls.Add(txtDuracion);
            Controls.Add(txtArtista);
            Controls.Add(txtTitulo);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Margin = new Padding(3, 2, 3, 2);
            Name = "FrmCancionEditar";
            Text = "FrmCancionEditar";
            ((System.ComponentModel.ISupportInitialize)numAnio).EndInit();
            ((System.ComponentModel.ISupportInitialize)numSufrimiento).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private TextBox txtTitulo;
        private TextBox txtArtista;
        private TextBox textBox4;
        private TextBox txtDuracion;
        private NumericUpDown numAnio;
        private ComboBox cboGenero;
        private NumericUpDown numSufrimiento;
        private Button btnGuardar;
        private Button btnCancelar;
    }
}