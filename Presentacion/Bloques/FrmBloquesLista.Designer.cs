namespace ProyectoFinalRadio.Presentacion.Bloques
{
    partial class FrmBloquesLista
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
            dgvBloques = new DataGridView();
            btnNuevo = new Button();
            btnEditar = new Button();
            btnEliminar = new Button();
            btnAsignarCanciones = new Button();
            btnCerrar = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvBloques).BeginInit();
            SuspendLayout();
            // 
            // dgvBloques
            // 
            dgvBloques.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvBloques.Location = new Point(12, 11);
            dgvBloques.Margin = new Padding(3, 2, 3, 2);
            dgvBloques.Name = "dgvBloques";
            dgvBloques.RowHeadersWidth = 51;
            dgvBloques.Size = new Size(565, 265);
            dgvBloques.TabIndex = 0;
            // 
            // btnNuevo
            // 
            btnNuevo.Location = new Point(12, 287);
            btnNuevo.Margin = new Padding(3, 2, 3, 2);
            btnNuevo.Name = "btnNuevo";
            btnNuevo.Size = new Size(128, 34);
            btnNuevo.TabIndex = 1;
            btnNuevo.Text = "NUEVO";
            btnNuevo.UseVisualStyleBackColor = true;
            btnNuevo.Click += btnNuevo_Click;
            // 
            // btnEditar
            // 
            btnEditar.Location = new Point(146, 288);
            btnEditar.Margin = new Padding(3, 2, 3, 2);
            btnEditar.Name = "btnEditar";
            btnEditar.Size = new Size(128, 34);
            btnEditar.TabIndex = 2;
            btnEditar.Text = "EDITAR";
            btnEditar.UseVisualStyleBackColor = true;
            btnEditar.Click += btnEditar_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.Location = new Point(280, 287);
            btnEliminar.Margin = new Padding(3, 2, 3, 2);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(128, 34);
            btnEliminar.TabIndex = 3;
            btnEliminar.Text = "ELIMINAR";
            btnEliminar.UseVisualStyleBackColor = true;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // btnAsignarCanciones
            // 
            btnAsignarCanciones.Location = new Point(414, 285);
            btnAsignarCanciones.Margin = new Padding(3, 2, 3, 2);
            btnAsignarCanciones.Name = "btnAsignarCanciones";
            btnAsignarCanciones.Size = new Size(128, 40);
            btnAsignarCanciones.TabIndex = 4;
            btnAsignarCanciones.Text = "ASIGNAR CANCIONES";
            btnAsignarCanciones.UseVisualStyleBackColor = true;
            btnAsignarCanciones.Click += btnAsignarCanciones_Click;
            // 
            // btnCerrar
            // 
            btnCerrar.Location = new Point(548, 287);
            btnCerrar.Margin = new Padding(3, 2, 3, 2);
            btnCerrar.Name = "btnCerrar";
            btnCerrar.Size = new Size(128, 34);
            btnCerrar.TabIndex = 5;
            btnCerrar.Text = "CERRAR";
            btnCerrar.UseVisualStyleBackColor = true;
            btnCerrar.Click += btnCerrar_Click;
            // 
            // FrmBloquesLista
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(681, 338);
            Controls.Add(btnCerrar);
            Controls.Add(btnAsignarCanciones);
            Controls.Add(btnEliminar);
            Controls.Add(btnEditar);
            Controls.Add(btnNuevo);
            Controls.Add(dgvBloques);
            Margin = new Padding(3, 2, 3, 2);
            Name = "FrmBloquesLista";
            Text = "FrmBloqueEditar";
            ((System.ComponentModel.ISupportInitialize)dgvBloques).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvBloques;
        private Button btnNuevo;
        private Button btnEditar;
        private Button btnEliminar;
        private Button btnAsignarCanciones;
        private Button btnCerrar;
    }
}