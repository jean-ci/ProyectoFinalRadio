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

namespace ProyectoFinalRadio.Services.Presentacion.Canciones
{
    public partial class FrmCancionesLista : Form
    {
        public FrmCancionesLista()
        {
            InitializeComponent();
            CargarCanciones();
        }

        private void CargarCanciones()
        {
            dgvCanciones.DataSource = null;
            dgvCanciones.DataSource = Program.CancionService.ObtenerTodas().ToList();
            dgvCanciones.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }


       

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (dgvCanciones.CurrentRow == null)
                return;

            var cancion = (Cancion)dgvCanciones.CurrentRow.DataBoundItem;

            new FrmCancionEditar(cancion.Id).ShowDialog();
            CargarCanciones();
        }


        private void btnEditar_Click_2(object sender, EventArgs e)
        {
            if (dgvCanciones.CurrentRow == null)
            {
                MessageBox.Show("Seleccione una canción.");
                return;
            }

            var cancion = (Cancion)dgvCanciones.CurrentRow.DataBoundItem;

            var form = new FrmCancionEditar(cancion.Id);
            form.ShowDialog();

            CargarCanciones();
        }

        private void btnNuevo_Click_1(object sender, EventArgs e)
        {
            var form = new FrmCancionEditar();
            form.ShowDialog();

            CargarCanciones();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvCanciones.CurrentRow == null)
            {
                MessageBox.Show("Seleccione una canción.");
                return;
            }

            var cancion = (Cancion)dgvCanciones.CurrentRow.DataBoundItem;

            if (MessageBox.Show(
                $"¿Eliminar la canción '{cancion.Titulo}'?",
                "Confirmación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                Program.CancionService.Eliminar(cancion.Id);
                CargarCanciones();
            }
        }
        

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
