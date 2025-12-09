namespace ProyectoFinalRadio.Presentacion.Programas
{
    partial class FrmProgramaEditar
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
            label3 = new Label();
            label4 = new Label();
            txtNombre = new TextBox();
            txtLocutor = new TextBox();
            label5 = new Label();
            dtInicio = new DateTimePicker();
            label2 = new Label();
            dtFin = new DateTimePicker();
            clbDias = new CheckedListBox();
            btnGuardar = new Button();
            btnCancelar = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(29, 28);
            label1.Name = "label1";
            label1.Size = new Size(57, 15);
            label1.TabIndex = 0;
            label1.Text = "Nombre :";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(29, 164);
            label3.Name = "label3";
            label3.Size = new Size(74, 15);
            label3.TabIndex = 2;
            label3.Text = "Hora de Fin :";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(29, 213);
            label4.Name = "label4";
            label4.Size = new Size(35, 15);
            label4.TabIndex = 3;
            label4.Text = "Dias :";
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(189, 28);
            txtNombre.Margin = new Padding(3, 2, 3, 2);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(177, 23);
            txtNombre.TabIndex = 5;
            // 
            // txtLocutor
            // 
            txtLocutor.Location = new Point(189, 75);
            txtLocutor.Margin = new Padding(3, 2, 3, 2);
            txtLocutor.Name = "txtLocutor";
            txtLocutor.Size = new Size(177, 23);
            txtLocutor.TabIndex = 16;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(29, 75);
            label5.Name = "label5";
            label5.Size = new Size(54, 15);
            label5.TabIndex = 15;
            label5.Text = "Locutor :";
            // 
            // dtInicio
            // 
            dtInicio.Format = DateTimePickerFormat.Time;
            dtInicio.Location = new Point(189, 116);
            dtInicio.Margin = new Padding(3, 2, 3, 2);
            dtInicio.MinDate = new DateTime(1800, 1, 1, 0, 0, 0, 0);
            dtInicio.Name = "dtInicio";
            dtInicio.ShowUpDown = true;
            dtInicio.Size = new Size(246, 23);
            dtInicio.TabIndex = 18;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(29, 122);
            label2.Name = "label2";
            label2.Size = new Size(87, 15);
            label2.TabIndex = 17;
            label2.Text = "Hora de Inicio :";
            // 
            // dtFin
            // 
            dtFin.Format = DateTimePickerFormat.Time;
            dtFin.Location = new Point(189, 164);
            dtFin.Margin = new Padding(3, 2, 3, 2);
            dtFin.MinDate = new DateTime(1800, 1, 1, 0, 0, 0, 0);
            dtFin.Name = "dtFin";
            dtFin.ShowUpDown = true;
            dtFin.Size = new Size(246, 23);
            dtFin.TabIndex = 19;
            // 
            // clbDias
            // 
            clbDias.FormattingEnabled = true;
            clbDias.Location = new Point(189, 202);
            clbDias.Margin = new Padding(3, 2, 3, 2);
            clbDias.Name = "clbDias";
            clbDias.Size = new Size(168, 58);
            clbDias.TabIndex = 20;
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(119, 267);
            btnGuardar.Margin = new Padding(3, 2, 3, 2);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(135, 34);
            btnGuardar.TabIndex = 21;
            btnGuardar.Text = "GUARDAR";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnCancelar
            // 
            btnCancelar.Location = new Point(284, 267);
            btnCancelar.Margin = new Padding(3, 2, 3, 2);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(135, 34);
            btnCancelar.TabIndex = 22;
            btnCancelar.Text = "CERRAR";
            btnCancelar.UseVisualStyleBackColor = true;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // FrmProgramaEditar
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(524, 345);
            Controls.Add(btnCancelar);
            Controls.Add(btnGuardar);
            Controls.Add(clbDias);
            Controls.Add(dtFin);
            Controls.Add(dtInicio);
            Controls.Add(label2);
            Controls.Add(txtLocutor);
            Controls.Add(label5);
            Controls.Add(txtNombre);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label1);
            Margin = new Padding(3, 2, 3, 2);
            Name = "FrmProgramaEditar";
            Text = "FrmProgramaEditar";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label3;
        private Label label4;
        private TextBox txtNombre;
        private TextBox textBox2;
        private DateTimePicker dtFin;
        private DateTimePicker dateTimePicker2;
        private CheckedListBox clbDias;
        private Button btnGuardar;
        private Button btnCancelar;
        private TextBox txtLocutor;
        private Label label5;
        private DateTimePicker dtInicio;
        private Label label2;
    }
}