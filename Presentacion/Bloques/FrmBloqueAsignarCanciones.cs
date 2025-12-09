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
using Microsoft.Data.SqlClient;
using System.Configuration;

namespace ProyectoFinalRadio.Presentacion.Bloques
{
    public partial class FrmBloqueAsignarCanciones : Form
    {

        private int bloqueId;

        public FrmBloqueAsignarCanciones(int bloqueId)
        {
            InitializeComponent();
            this.bloqueId = bloqueId;

            CargarCancionesDisponibles();
            CargarCancionesDelBloque();
            CalcularDuracion();
        }

        private void CargarCancionesDisponibles()
        {
            var todas = Program.CancionService.ObtenerTodas().ToList();

            var asignadasIds = Program.BloqueCancionService.ObtenerPorBloque(bloqueId)
                               .Select(bc => bc.CancionId)
                               .ToList();

            var disponibles = todas
                .Where(c => !asignadasIds.Contains(c.Id))
                .ToList();

            lstDisponibles.DataSource = null;
            lstDisponibles.DataSource = disponibles;
            lstDisponibles.DisplayMember = "Titulo";
            lstDisponibles.ValueMember = "Id";
        }

        private void CargarCancionesDelBloque()
        {
            var canciones = Program.BloqueCancionService.ObtenerPorBloque(bloqueId)
                             .Select(bc => Program.CancionService.ObtenerPorId(bc.CancionId))
                             .Where(c => c != null)
                             .ToList();

            lstBloque.DataSource = null;
            lstBloque.DataSource = canciones;
            lstBloque.DisplayMember = "Titulo";
            lstBloque.ValueMember = "Id";
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (lstDisponibles.SelectedItem == null)
                return;

            var cancion = (Cancion)lstDisponibles.SelectedItem;

            try
            {
                Program.BloqueCancionService.AgregarCancion(bloqueId, cancion.Id);
                CargarCancionesDisponibles();
                CargarCancionesDelBloque();
                CalcularDuracion();
            }
            catch (Exception ex)
            {
                MessageBox.Show("No debe haber espacios en blanco");
            }
        }

        private void btnQuitar_Click(object sender, EventArgs e)
        {
            if (lstBloque.SelectedItem == null)
                return;

            var cancion = (Cancion)lstBloque.SelectedItem;

            Program.BloqueCancionService.QuitarCancion(bloqueId, cancion.Id);

            CargarCancionesDisponibles();
            CargarCancionesDelBloque();
            CalcularDuracion();
        }
        private void CalcularDuracion()
        {
            var duracion = Program.BloqueCancionService.ObtenerDuracionTotal(bloqueId);
            lblDuracion.Text = $"Duración total del bloque: {duracion:mm\\:ss}";
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                MessageBox.Show("Cambios aplicados correctamente.", "Éxito",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
    }
}
