using ProyectoFinalRadio.Domain;
using ProyectoFinalRadio.Presentation;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProyectoFinalRadio.Presentacion.Programas
{
    public partial class FrmProgramasLista : Form
    {
        public FrmProgramasLista()
        {
            InitializeComponent();
            CargarProgramas();
        }

        private void CargarProgramas()
        {
            dgvProgramas.DataSource = null;
            dgvProgramas.DataSource = Program.ProgramaRadioService.ObtenerTodos().ToList();
            dgvProgramas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            new FrmProgramaEditar().ShowDialog();
            CargarProgramas();
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (dgvProgramas.CurrentRow == null)
                return;

            var programa = (ProgramaRadio)dgvProgramas.CurrentRow.DataBoundItem;
            new FrmProgramaEditar(programa.Id).ShowDialog();
            CargarProgramas();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvProgramas.CurrentRow == null)
                return;

            var programa = (ProgramaRadio)dgvProgramas.CurrentRow.DataBoundItem;

            if (MessageBox.Show("¿Desea eliminar este programa?",
                                "Confirmación",
                                 MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                Program.ProgramaRadioService.Eliminar(programa.Id);
                CargarProgramas();
            }
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnVerBloques_Click(object sender, EventArgs e)
        {
            if (dgvProgramas.CurrentRow == null)
            {
                MessageBox.Show("Seleccione un programa.");
                return;
            }

            var programa = (ProgramaRadio)dgvProgramas.CurrentRow.DataBoundItem;

            new FrmBloquesDelPrograma(programa.Id).ShowDialog();
        }
    }

}
