namespace ProyectoFinalRadio.Presentacion.Reacciones
{
    partial class FrmReaccionEditar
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
            btnCerrar = new Button();
            btnGuardar = new Button();
            numMensajes = new NumericUpDown();
            numRating = new NumericUpDown();
            cmbCanciones = new ComboBox();
            cmbTipo = new ComboBox();
            cmbBloques = new ComboBox();
            cmbProgramas = new ComboBox();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numMensajes).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numRating).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btnCerrar);
            groupBox1.Controls.Add(btnGuardar);
            groupBox1.Controls.Add(numMensajes);
            groupBox1.Controls.Add(numRating);
            groupBox1.Controls.Add(cmbCanciones);
            groupBox1.Controls.Add(cmbTipo);
            groupBox1.Controls.Add(cmbBloques);
            groupBox1.Controls.Add(cmbProgramas);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(12, 11);
            groupBox1.Margin = new Padding(3, 2, 3, 2);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(3, 2, 3, 2);
            groupBox1.Size = new Size(619, 231);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "CREAR / EDITAR REACCION";
            // 
            // btnCerrar
            // 
            btnCerrar.Location = new Point(271, 200);
            btnCerrar.Margin = new Padding(3, 2, 3, 2);
            btnCerrar.Name = "btnCerrar";
            btnCerrar.Size = new Size(122, 29);
            btnCerrar.TabIndex = 13;
            btnCerrar.Text = "CERRAR";
            btnCerrar.UseVisualStyleBackColor = true;
            btnCerrar.Click += btnCerrar_Click;
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(117, 200);
            btnGuardar.Margin = new Padding(3, 2, 3, 2);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(122, 29);
            btnGuardar.TabIndex = 12;
            btnGuardar.Text = "GUARDAR";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // numMensajes
            // 
            numMensajes.Location = new Point(370, 135);
            numMensajes.Margin = new Padding(3, 2, 3, 2);
            numMensajes.Name = "numMensajes";
            numMensajes.Size = new Size(176, 23);
            numMensajes.TabIndex = 11;
            // 
            // numRating
            // 
            numRating.Location = new Point(93, 135);
            numRating.Margin = new Padding(3, 2, 3, 2);
            numRating.Name = "numRating";
            numRating.Size = new Size(176, 23);
            numRating.TabIndex = 10;
            // 
            // cmbCanciones
            // 
            cmbCanciones.FormattingEnabled = true;
            cmbCanciones.Location = new Point(93, 87);
            cmbCanciones.Margin = new Padding(3, 2, 3, 2);
            cmbCanciones.Name = "cmbCanciones";
            cmbCanciones.Size = new Size(178, 23);
            cmbCanciones.TabIndex = 9;
            // 
            // cmbTipo
            // 
            cmbTipo.FormattingEnabled = true;
            cmbTipo.Location = new Point(399, 87);
            cmbTipo.Margin = new Padding(3, 2, 3, 2);
            cmbTipo.Name = "cmbTipo";
            cmbTipo.Size = new Size(178, 23);
            cmbTipo.TabIndex = 8;
            // 
            // cmbBloques
            // 
            cmbBloques.FormattingEnabled = true;
            cmbBloques.Location = new Point(370, 39);
            cmbBloques.Margin = new Padding(3, 2, 3, 2);
            cmbBloques.Name = "cmbBloques";
            cmbBloques.Size = new Size(178, 23);
            cmbBloques.TabIndex = 7;
            // 
            // cmbProgramas
            // 
            cmbProgramas.FormattingEnabled = true;
            cmbProgramas.Location = new Point(93, 42);
            cmbProgramas.Margin = new Padding(3, 2, 3, 2);
            cmbProgramas.Name = "cmbProgramas";
            cmbProgramas.Size = new Size(178, 23);
            cmbProgramas.TabIndex = 6;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(294, 143);
            label6.Name = "label6";
            label6.Size = new Size(70, 15);
            label6.TabIndex = 5;
            label6.Text = "MENSAJES :";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(6, 137);
            label5.Name = "label5";
            label5.Size = new Size(81, 15);
            label5.TabIndex = 4;
            label5.Text = "RATING (1-5) :";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(277, 90);
            label4.Name = "label4";
            label4.Size = new Size(116, 15);
            label4.TabIndex = 3;
            label4.Text = "TIPO DE REACCION :";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(6, 90);
            label3.Name = "label3";
            label3.Size = new Size(70, 15);
            label3.TabIndex = 2;
            label3.Text = "CANCION : ";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(303, 42);
            label2.Name = "label2";
            label2.Size = new Size(61, 15);
            label2.TabIndex = 1;
            label2.Text = "BLOQUE : ";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(6, 42);
            label1.Name = "label1";
            label1.Size = new Size(81, 15);
            label1.TabIndex = 0;
            label1.Text = "PROGRAMA : ";
            // 
            // FrmReaccionEditar
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(631, 253);
            Controls.Add(groupBox1);
            Margin = new Padding(3, 2, 3, 2);
            Name = "FrmReaccionEditar";
            Text = "FormReacciones";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numMensajes).EndInit();
            ((System.ComponentModel.ISupportInitialize)numRating).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private NumericUpDown numMensajes;
        private NumericUpDown numRating;
        private ComboBox cmbCanciones;
        private ComboBox cmbTipo;
        private ComboBox cmbBloques;
        private ComboBox cmbProgramas;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private Button btnCerrar;
        private Button btnGuardar;
    }
}