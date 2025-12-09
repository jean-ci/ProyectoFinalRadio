using ProyectoFinalRadio.Presentation;
using ProyectoFinalRadio.Domain;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProyectoFinalRadio.Presentacion.Reacciones
{
    public partial class FrmReaccionesListas : Form
    {
        public FrmReaccionesListas()
        {
            InitializeComponent();
            CargarReacciones();
        }

        private void CargarReacciones()
        {
            var datos = Program.ReaccionAudienciaService.ObtenerTodas()
        .Select(r =>
        {
            // obtener datos auxiliares a partir de IDs
            string programaNombre = "N/A";
            string bloqueFecha = "N/A";
            string cancionTitulo = "(Reacción general)";

            try
            {
                var bloque = Program.BloqueMusicalService.ObtenerPorId(r.BloqueMusicalId);
                bloqueFecha = bloque.Fecha.ToShortDateString();

                var programa = Program.ProgramaRadioService.ObtenerPorId(bloque.ProgramaRadioId);
                programaNombre = programa.Nombre;
            }
            catch { }

            if (r.CancionId != null)
            {
                try
                {
                    var cancion = Program.CancionService.ObtenerPorId(r.CancionId.Value);
                    cancionTitulo = cancion.Titulo;
                }
                catch { }
            }

            return new
            {
                r.Id,
                Programa = programaNombre,
                Bloque = bloqueFecha,
                Cancion = cancionTitulo,
                Tipo = r.TipoReaccion.ToString(),
                Rating = r.Rating,
                Mensajes = r.NumeroMensajes,
                Fecha = r.FechaHora
            };
        })
        .ToList();

            dgvReacciones.DataSource = datos;
            dgvReacciones.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private int? ObtenerIdSeleccionado()
        {
            if (dgvReacciones.CurrentRow == null)
                return null;

            return (int?)dgvReacciones.CurrentRow.Cells["Id"].Value;
        }



        private void btnNuevo_Click(object sender, EventArgs e)
        {
            var frm = new FrmReaccionEditar();
            frm.FormClosed += (s, args) => CargarReacciones();
            frm.ShowDialog();
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            var id = ObtenerIdSeleccionado();
            if (id == null)
            {
                MessageBox.Show("Debe seleccionar una reacción para editar.");
                return;
            }

            var frm = new FrmReaccionEditar(id.Value);
            frm.FormClosed += (s, args) => CargarReacciones();
            frm.ShowDialog();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            var id = ObtenerIdSeleccionado();
            if (id == null)
            {
                MessageBox.Show("Seleccione una reacción para eliminar.");
                return;
            }

            if (MessageBox.Show("¿Seguro que desea eliminar la reacción?",
                "Confirmación", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                Program.ReaccionAudienciaService.Eliminar(id.Value);
                CargarReacciones();
            }
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
