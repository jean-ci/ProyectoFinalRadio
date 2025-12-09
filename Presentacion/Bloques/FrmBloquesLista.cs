
using ProyectoFinalRadio.Presentation;

using System.Data;


namespace ProyectoFinalRadio.Presentacion.Bloques
{
    public partial class FrmBloquesLista : Form
    {
        public FrmBloquesLista()
        {
            InitializeComponent();
            CargarBloques();
        }

        private void CargarBloques()
        {
            dgvBloques.DataSource = null;

            var lista = Program.BloqueMusicalService.ObtenerTodos()
                .Select(b => new
                {
                    Id = b.Id,   // renombrada explicitamente
                    Programa = Program.ProgramaRadioService.ObtenerPorId(b.ProgramaRadioId)?.Nombre,
                    Fecha = b.Fecha
                })
                .ToList();

            dgvBloques.DataSource = lista;
            dgvBloques.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }


        private void btnNuevo_Click(object sender, EventArgs e)
        {
            new FrmBloqueEditar().ShowDialog();
            CargarBloques();
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (dgvBloques.CurrentRow == null)
            {
                MessageBox.Show("Seleccione un bloque primero.");
                return;
            }
            try
            {
                int id = Convert.ToInt32(dgvBloques.CurrentRow.Cells["Id"].Value);

                FrmBloqueEditar frm = new FrmBloqueEditar(id);
                frm.ShowDialog();

                CargarBloques();
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo editar el bloque.\n" + ex.Message);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvBloques.CurrentRow == null)
            {
                MessageBox.Show("Seleccione un bloque primero.");
                return;
            }

            try
            {
                int id = Convert.ToInt32(dgvBloques.CurrentRow.Cells["Id"].Value);

                if (MessageBox.Show("¿Eliminar este bloque?", "Confirmar",
                    MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    Program.BloqueMusicalService.Eliminar(id);
                    CargarBloques();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al eliminar el bloque.\n" + ex.Message);
            }
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnAsignarCanciones_Click(object sender, EventArgs e)
        {
            if (dgvBloques.CurrentRow == null)
            {
                MessageBox.Show("Seleccione un bloque.");
                return;
            }

            int bloqueId = (int)dgvBloques.CurrentRow.Cells["Id"].Value;

            var frm = new FrmBloqueAsignarCanciones(bloqueId);
            frm.ShowDialog();

            // Recargar lista por si hubo cambios
            CargarBloques();

        }
    }
}
    

