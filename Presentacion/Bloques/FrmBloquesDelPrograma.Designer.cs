namespace ProyectoFinalRadio.Presentacion.Programas
{
    partial class FrmBloquesDelPrograma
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
            lblPrograma = new Label();
            label2 = new Label();
            dgvBloquesPrograma = new DataGridView();
            btnNuevo = new Button();
            btnEditar = new Button();
            btnEliminar = new Button();
            btnAsignarCanciones = new Button();
            btnCerrar = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvBloquesPrograma).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(139, 20);
            label1.Name = "label1";
            label1.Size = new Size(81, 15);
            label1.TabIndex = 0;
            label1.Text = "PROGRAMA : ";
            // 
            // lblPrograma
            // 
            lblPrograma.AutoSize = true;
            lblPrograma.Location = new Point(242, 20);
            lblPrograma.Name = "lblPrograma";
            lblPrograma.Size = new Size(195, 15);
            lblPrograma.TabIndex = 1;
            lblPrograma.Text = "nombre del programa seleccionado";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(232, 46);
            label2.Name = "label2";
            label2.Size = new Size(123, 15);
            label2.TabIndex = 2;
            label2.Text = "Bloques del Programa";
            // 
            // dgvBloquesPrograma
            // 
            dgvBloquesPrograma.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvBloquesPrograma.Location = new Point(12, 72);
            dgvBloquesPrograma.Margin = new Padding(3, 2, 3, 2);
            dgvBloquesPrograma.Name = "dgvBloquesPrograma";
            dgvBloquesPrograma.RowHeadersWidth = 51;
            dgvBloquesPrograma.Size = new Size(579, 153);
            dgvBloquesPrograma.TabIndex = 3;
            // 
            // btnNuevo
            // 
            btnNuevo.Location = new Point(12, 244);
            btnNuevo.Margin = new Padding(3, 2, 3, 2);
            btnNuevo.Name = "btnNuevo";
            btnNuevo.Size = new Size(95, 27);
            btnNuevo.TabIndex = 4;
            btnNuevo.Text = "NUEVO";
            btnNuevo.UseVisualStyleBackColor = true;
            btnNuevo.Click += btnNuevo_Click;
            // 
            // btnEditar
            // 
            btnEditar.Location = new Point(125, 244);
            btnEditar.Margin = new Padding(3, 2, 3, 2);
            btnEditar.Name = "btnEditar";
            btnEditar.Size = new Size(95, 27);
            btnEditar.TabIndex = 5;
            btnEditar.Text = "EDITAR";
            btnEditar.UseVisualStyleBackColor = true;
            btnEditar.Click += btnEditar_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.Location = new Point(232, 244);
            btnEliminar.Margin = new Padding(3, 2, 3, 2);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(95, 27);
            btnEliminar.TabIndex = 6;
            btnEliminar.Text = "ELIMINAR";
            btnEliminar.UseVisualStyleBackColor = true;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // btnAsignarCanciones
            // 
            btnAsignarCanciones.Location = new Point(342, 244);
            btnAsignarCanciones.Margin = new Padding(3, 2, 3, 2);
            btnAsignarCanciones.Name = "btnAsignarCanciones";
            btnAsignarCanciones.Size = new Size(95, 27);
            btnAsignarCanciones.TabIndex = 7;
            btnAsignarCanciones.Text = "ASIGNAR CANCIONES";
            btnAsignarCanciones.UseVisualStyleBackColor = true;
            btnAsignarCanciones.Click += btnAsignarCanciones_Click;
            // 
            // btnCerrar
            // 
            btnCerrar.Location = new Point(452, 244);
            btnCerrar.Margin = new Padding(3, 2, 3, 2);
            btnCerrar.Name = "btnCerrar";
            btnCerrar.Size = new Size(95, 27);
            btnCerrar.TabIndex = 8;
            btnCerrar.Text = "CERRAR";
            btnCerrar.UseVisualStyleBackColor = true;
            btnCerrar.Click += btnCerrar_Click;
            // 
            // FrmBloquesDelPrograma
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(602, 282);
            Controls.Add(btnCerrar);
            Controls.Add(btnAsignarCanciones);
            Controls.Add(btnEliminar);
            Controls.Add(btnEditar);
            Controls.Add(btnNuevo);
            Controls.Add(dgvBloquesPrograma);
            Controls.Add(label2);
            Controls.Add(lblPrograma);
            Controls.Add(label1);
            Margin = new Padding(3, 2, 3, 2);
            Name = "FrmBloquesDelPrograma";
            Text = "FrmBloquesDelPrograma";
            ((System.ComponentModel.ISupportInitialize)dgvBloquesPrograma).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label lblPrograma;
        private Label label2;
        private DataGridView dgvBloquesPrograma;
        private Button btnNuevo;
        private Button btnEditar;
        private Button btnEliminar;
        private Button btnAsignarCanciones;
        private Button btnCerrar;
    }
}