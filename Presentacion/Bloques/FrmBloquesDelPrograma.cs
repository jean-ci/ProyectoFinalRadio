using ProyectoFinalRadio.Presentacion.Bloques;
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
    public partial class FrmBloquesDelPrograma : Form
    {
        private int programaId;

        public FrmBloquesDelPrograma(int programaId)
        {
            InitializeComponent();
            this.programaId = programaId;

            CargarPrograma();
            CargarBloques();
        }

        // Mostrar nombre del programa
        private void CargarPrograma()
        {
            var p = Program.ProgramaRadioService.ObtenerPorId(programaId);

            if (p != null)
                lblPrograma.Text = $"Programa: {p.Nombre}";
        }

        // Cargar solo los bloques del programa actual
        private void CargarBloques()
        {
            var lista = Program.BloqueMusicalService.ObtenerTodos()
                .Where(b => b.ProgramaRadioId == programaId)
                .Select(b => new
                {
                    b.Id,
                    b.Fecha,
                    Duracion = Program.BloqueCancionService.ObtenerDuracionTotal(b.Id)
                })
                .ToList();

            dgvBloquesPrograma.DataSource = null;
            dgvBloquesPrograma.DataSource = lista;
            dgvBloquesPrograma.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            var frm = new FrmBloqueEditar(null, programaId);
            frm.ShowDialog();
            CargarBloques();
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (dgvBloquesPrograma.CurrentRow == null)
                return;

            int id = (int)dgvBloquesPrograma.CurrentRow.Cells["Id"].Value;

            var frm = new FrmBloqueEditar(id);
            frm.ShowDialog();
            CargarBloques();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvBloquesPrograma.CurrentRow == null)
                return;

            int id = (int)dgvBloquesPrograma.CurrentRow.Cells["Id"].Value;

            if (MessageBox.Show("¿Eliminar este bloque?", "Confirmar",
                MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                Program.BloqueMusicalService.Eliminar(id);
                CargarBloques();
            }


        }

        private void btnAsignarCanciones_Click(object sender, EventArgs e)
        {
            if (dgvBloquesPrograma.CurrentRow == null)
                return;

            int bloqueId = (int)dgvBloquesPrograma.CurrentRow.Cells["Id"].Value;

            var frm = new FrmBloqueAsignarCanciones(bloqueId);
            frm.ShowDialog();

            CargarBloques();
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Saliendo......");
            this.Close();
        }
    }
}
