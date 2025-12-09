namespace ProyectoFinalRadio.Presentacion.Reacciones
{
    partial class FrmReaccionesConsulta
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
            dgvReacciones = new DataGridView();
            groupBox1 = new GroupBox();
            btnBuscar = new Button();
            cmbCanciones = new ComboBox();
            cmbBloques = new ComboBox();
            cmbProgramas = new ComboBox();
            cmbTipoConsulta = new ComboBox();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvReacciones).BeginInit();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // dgvReacciones
            // 
            dgvReacciones.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvReacciones.Location = new Point(24, 275);
            dgvReacciones.Name = "dgvReacciones";
            dgvReacciones.RowHeadersWidth = 51;
            dgvReacciones.Size = new Size(753, 354);
            dgvReacciones.TabIndex = 4;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btnBuscar);
            groupBox1.Controls.Add(cmbCanciones);
            groupBox1.Controls.Add(cmbBloques);
            groupBox1.Controls.Add(cmbProgramas);
            groupBox1.Controls.Add(cmbTipoConsulta);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(24, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(753, 236);
            groupBox1.TabIndex = 3;
            groupBox1.TabStop = false;
            groupBox1.Text = "CONSULTA DE REACCIONES";
            // 
            // btnBuscar
            // 
            btnBuscar.Location = new Point(566, 110);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(147, 45);
            btnBuscar.TabIndex = 8;
            btnBuscar.Text = "BUSCAR";
            btnBuscar.UseVisualStyleBackColor = true;
            btnBuscar.Click += btnBuscar_Click;
            // 
            // cmbCanciones
            // 
            cmbCanciones.FormattingEnabled = true;
            cmbCanciones.Location = new Point(315, 187);
            cmbCanciones.Name = "cmbCanciones";
            cmbCanciones.Size = new Size(185, 28);
            cmbCanciones.TabIndex = 7;
            // 
            // cmbBloques
            // 
            cmbBloques.FormattingEnabled = true;
            cmbBloques.Location = new Point(315, 141);
            cmbBloques.Name = "cmbBloques";
            cmbBloques.Size = new Size(185, 28);
            cmbBloques.TabIndex = 6;
            // 
            // cmbProgramas
            // 
            cmbProgramas.FormattingEnabled = true;
            cmbProgramas.Location = new Point(315, 92);
            cmbProgramas.Name = "cmbProgramas";
            cmbProgramas.Size = new Size(185, 28);
            cmbProgramas.TabIndex = 5;
            // 
            // cmbTipoConsulta
            // 
            cmbTipoConsulta.FormattingEnabled = true;
            cmbTipoConsulta.Location = new Point(315, 45);
            cmbTipoConsulta.Name = "cmbTipoConsulta";
            cmbTipoConsulta.Size = new Size(185, 28);
            cmbTipoConsulta.TabIndex = 4;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(50, 195);
            label4.Name = "label4";
            label4.Size = new Size(81, 20);
            label4.TabIndex = 3;
            label4.Text = "CANCION :";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(50, 144);
            label3.Name = "label3";
            label3.Size = new Size(71, 20);
            label3.TabIndex = 2;
            label3.Text = "BLOQUE :";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(50, 100);
            label2.Name = "label2";
            label2.Size = new Size(96, 20);
            label2.TabIndex = 1;
            label2.Text = "PROGRAMA :";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(50, 48);
            label1.Name = "label1";
            label1.Size = new Size(146, 20);
            label1.TabIndex = 0;
            label1.Text = "TIPO DE CONSULTA :";
            // 
            // FrmReaccionesConsulta
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 686);
            Controls.Add(dgvReacciones);
            Controls.Add(groupBox1);
            Name = "FrmReaccionesConsulta";
            Text = "FrmReaccionesConsulta";
            ((System.ComponentModel.ISupportInitialize)dgvReacciones).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvReacciones;
        private GroupBox groupBox1;
        private Button btnBuscar;
        private ComboBox cmbCanciones;
        private ComboBox cmbBloques;
        private ComboBox cmbProgramas;
        private ComboBox cmbTipoConsulta;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
    }
}