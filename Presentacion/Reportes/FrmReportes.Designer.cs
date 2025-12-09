namespace ProyectoFinalRadio.Presentacion.Reportes
{
    partial class FrmReportes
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
            lblInfoPrograma = new Label();
            btnVolver = new Button();
            btnGenerar = new Button();
            cmbReportes = new ComboBox();
            label1 = new Label();
            dgvDatos = new DataGridView();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDatos).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(lblInfoPrograma);
            groupBox1.Controls.Add(btnVolver);
            groupBox1.Controls.Add(btnGenerar);
            groupBox1.Controls.Add(cmbReportes);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(dgvDatos);
            groupBox1.Location = new Point(10, 9);
            groupBox1.Margin = new Padding(3, 2, 3, 2);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(3, 2, 3, 2);
            groupBox1.Size = new Size(655, 370);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "GENERACION DE REPORTES";
            // 
            // lblInfoPrograma
            // 
            lblInfoPrograma.AutoSize = true;
            lblInfoPrograma.Location = new Point(292, 38);
            lblInfoPrograma.Name = "lblInfoPrograma";
            lblInfoPrograma.Size = new Size(63, 15);
            lblInfoPrograma.TabIndex = 6;
            lblInfoPrograma.Text = "duracion...";
            // 
            // btnVolver
            // 
            btnVolver.Location = new Point(537, 222);
            btnVolver.Margin = new Padding(3, 2, 3, 2);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(105, 20);
            btnVolver.TabIndex = 4;
            btnVolver.Text = "VOLVER";
            btnVolver.UseVisualStyleBackColor = true;
            btnVolver.Click += btnVolver_Click;
            // 
            // btnGenerar
            // 
            btnGenerar.Location = new Point(537, 139);
            btnGenerar.Margin = new Padding(3, 2, 3, 2);
            btnGenerar.Name = "btnGenerar";
            btnGenerar.Size = new Size(105, 20);
            btnGenerar.TabIndex = 3;
            btnGenerar.Text = "GENERAR REPORTE";
            btnGenerar.UseVisualStyleBackColor = true;
            btnGenerar.Click += btnGenerar_Click;
            // 
            // cmbReportes
            // 
            cmbReportes.FormattingEnabled = true;
            cmbReportes.Location = new Point(80, 38);
            cmbReportes.Margin = new Padding(3, 2, 3, 2);
            cmbReportes.Name = "cmbReportes";
            cmbReportes.Size = new Size(158, 23);
            cmbReportes.TabIndex = 2;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(5, 38);
            label1.Name = "label1";
            label1.Size = new Size(63, 15);
            label1.TabIndex = 1;
            label1.Text = "REPORTE : ";
            // 
            // dgvDatos
            // 
            dgvDatos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDatos.Location = new Point(0, 81);
            dgvDatos.Margin = new Padding(3, 2, 3, 2);
            dgvDatos.Name = "dgvDatos";
            dgvDatos.RowHeadersWidth = 51;
            dgvDatos.Size = new Size(521, 275);
            dgvDatos.TabIndex = 0;
            // 
            // FrmReportes
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(664, 376);
            Controls.Add(groupBox1);
            Margin = new Padding(3, 2, 3, 2);
            Name = "FrmReportes";
            Text = "FrmReportes";
            Load += FrmReportes_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDatos).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private Button btnGenerar;
        private ComboBox cmbReportes;
        private Label label1;
        private DataGridView dgvDatos;
        private Button btnVolver;
        private Label lblInfoPrograma;
    }
}