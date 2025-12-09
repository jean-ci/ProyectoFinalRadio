namespace ProyectoFinalRadio.Presentacion.Programas
{
    partial class FrmProgramasLista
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
            dgvProgramas = new DataGridView();
            btnNuevo = new Button();
            btnEditar = new Button();
            btnEliminar = new Button();
            btnCerrar = new Button();
            label1 = new Label();
            btnVerBloques = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvProgramas).BeginInit();
            SuspendLayout();
            // 
            // dgvProgramas
            // 
            dgvProgramas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvProgramas.Location = new Point(200, 77);
            dgvProgramas.Name = "dgvProgramas";
            dgvProgramas.RowHeadersWidth = 51;
            dgvProgramas.Size = new Size(587, 352);
            dgvProgramas.TabIndex = 0;
            // 
            // btnNuevo
            // 
            btnNuevo.Location = new Point(12, 109);
            btnNuevo.Name = "btnNuevo";
            btnNuevo.Size = new Size(124, 42);
            btnNuevo.TabIndex = 1;
            btnNuevo.Text = "NUEVO";
            btnNuevo.UseVisualStyleBackColor = true;
            btnNuevo.Click += btnNuevo_Click;
            // 
            // btnEditar
            // 
            btnEditar.Location = new Point(12, 176);
            btnEditar.Name = "btnEditar";
            btnEditar.Size = new Size(124, 42);
            btnEditar.TabIndex = 2;
            btnEditar.Text = "EDITAR";
            btnEditar.UseVisualStyleBackColor = true;
            btnEditar.Click += btnEditar_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.Location = new Point(12, 237);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(124, 42);
            btnEliminar.TabIndex = 3;
            btnEliminar.Text = "ELIMINAR";
            btnEliminar.UseVisualStyleBackColor = true;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // btnCerrar
            // 
            btnCerrar.Location = new Point(12, 359);
            btnCerrar.Name = "btnCerrar";
            btnCerrar.Size = new Size(124, 42);
            btnCerrar.TabIndex = 4;
            btnCerrar.Text = "CERRAR";
            btnCerrar.UseVisualStyleBackColor = true;
            btnCerrar.Click += btnCerrar_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(396, 38);
            label1.Name = "label1";
            label1.Size = new Size(182, 20);
            label1.TabIndex = 5;
            label1.Text = "LISTADO DE PROGRAMAS";
            // 
            // btnVerBloques
            // 
            btnVerBloques.Location = new Point(12, 299);
            btnVerBloques.Name = "btnVerBloques";
            btnVerBloques.Size = new Size(124, 42);
            btnVerBloques.TabIndex = 6;
            btnVerBloques.Text = "VER BLOQUES";
            btnVerBloques.UseVisualStyleBackColor = true;
            btnVerBloques.Click += btnVerBloques_Click;
            // 
            // FrmProgramasLista
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnVerBloques);
            Controls.Add(label1);
            Controls.Add(btnCerrar);
            Controls.Add(btnEliminar);
            Controls.Add(btnEditar);
            Controls.Add(btnNuevo);
            Controls.Add(dgvProgramas);
            Name = "FrmProgramasLista";
            Text = "FrmProgramasLista";
            ((System.ComponentModel.ISupportInitialize)dgvProgramas).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvProgramas;
        private Button btnNuevo;
        private Button btnEditar;
        private Button btnEliminar;
        private Button btnCerrar;
        private Label label1;
        private Button btnVerBloques;
    }
}