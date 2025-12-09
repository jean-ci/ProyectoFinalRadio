using ProyectoFinalRadio.Domain;
using ProyectoFinalRadio.Domain.Enums;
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

namespace ProyectoFinalRadio.Presentacion.Reacciones
{
    public partial class FrmReaccionEditar : Form
    {
        private int? id;

        public FrmReaccionEditar(int? id = null)
        {
            InitializeComponent();
            this.id = id;

            CargarProgramas();
            CargarTiposReaccion();

            if (id != null)
                CargarDatos();
        }

        // ======================= CARGA DE DATOS ======================= //

        private void CargarProgramas()
        {
            var lista = Program.ProgramaRadioService.ObtenerTodos().ToList();

            cmbProgramas.DataSource = lista;
            cmbProgramas.DisplayMember = "Nombre";
            cmbProgramas.ValueMember = "Id";
        }

        private void CargarBloques(int programaId)
        {
            var lista = Program.BloqueMusicalService.ObtenerTodos()
                .Where(b => b.ProgramaRadioId == programaId)
                .ToList();

            cmbBloques.DataSource = lista;
            cmbBloques.DisplayMember = "Fecha";
            cmbBloques.ValueMember = "Id";
        }

        private void CargarCanciones(int bloqueId)
        {
            var asignadas = Program.BloqueCancionService.ObtenerPorBloque(bloqueId)
                .Select(bc => bc.CancionId)
                .ToList();

            var canciones = Program.CancionService.ObtenerTodas()
                .Where(c => asignadas.Contains(c.Id))
                .ToList();

            cmbCanciones.DataSource = canciones;
            cmbCanciones.DisplayMember = "Titulo";
            cmbCanciones.ValueMember = "Id";
        }

        private void CargarTiposReaccion()
        {
            cmbTipo.DataSource = Enum.GetValues(typeof(TipoReaccion));
        }

        // ======================= EVENTOS ======================= //

        private void cmbProgramas_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbProgramas.SelectedValue == null)
                return;

            try
            {
                int programaId = Convert.ToInt32(cmbProgramas.SelectedValue);
                CargarBloques(programaId);
                cmbCanciones.DataSource = null;
            }
            catch
            {
                // Ignorar cambios mientras se está llenando el combo
            }
        }

        private void cmbBloques_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbBloques.SelectedValue == null)
                return;

            try
            {
                int bloqueId = Convert.ToInt32(cmbBloques.SelectedValue);
                CargarCanciones(bloqueId);
            }
            catch
            {
                // Ignorar cambios mientras se está llenando el combo
            }
        }

        // ======================= CARGAR DATOS PARA EDICIÓN ======================= //

        private void CargarDatos()
        {
            var r = Program.ReaccionAudienciaService.ObtenerPorId(id.Value);

            if (r == null)
            {
                MessageBox.Show("La reacción no existe.");
                this.Close();
                return;
            }

            // 1) OBTENER EL BLOQUE DESDE EL SERVICE
            var bloque = Program.BloqueMusicalService.ObtenerPorId(r.BloqueMusicalId);

            // 2) SELECCIONAR PROGRAMA
            cmbProgramas.SelectedValue = bloque.ProgramaRadioId;

            // 3) CARGAR BLOQUES DE ESE PROGRAMA Y SELECCIONAR EL BLOQUE
            CargarBloques(bloque.ProgramaRadioId);
            cmbBloques.SelectedValue = r.BloqueMusicalId;

            // 4) CARGAR CANCIONES DEL BLOQUE Y SELECCIONAR, SI TIENE
            if (r.CancionId != null)
            {
                CargarCanciones(r.BloqueMusicalId);
                cmbCanciones.SelectedValue = r.CancionId.Value;
            }
            else
            {
                cmbCanciones.DataSource = null;
            }

            // 5) OTROS CAMPOS
            cmbTipo.SelectedItem = r.TipoReaccion;
            numRating.Value = r.Rating;
            numMensajes.Value = r.NumeroMensajes;
        }



        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbProgramas.SelectedValue == null ||
                    cmbBloques.SelectedValue == null ||
                    cmbTipo.SelectedItem == null)
                {
                    MessageBox.Show("Debe completar los campos obligatorios.");
                    return;
                }

                var reaccion = new ReaccionAudiencia
                {
                    BloqueMusicalId = (int)cmbBloques.SelectedValue,
                    CancionId = cmbCanciones.SelectedValue is int cid ? cid : (int?)null,
                    NumeroMensajes = (int)numMensajes.Value,
                    Rating = (int)numRating.Value,
                    TipoReaccion = (TipoReaccion)cmbTipo.SelectedItem,
                    FechaHora = DateTime.Now
                };

                if (id == null)
                {
                    Program.ReaccionAudienciaService.Crear(reaccion);
                }
                else
                {
                    reaccion.Id = id.Value;
                    Program.ReaccionAudienciaService.Actualizar(reaccion);
                }

                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar:\n" + ex.Message);
            }
            try
            {
                if (cmbProgramas.SelectedValue == null ||
                    cmbBloques.SelectedValue == null ||
                    cmbTipo.SelectedItem == null)
                {
                    MessageBox.Show("Debe completar los campos obligatorios.");
                    return;
                }

                var reaccion = new ReaccionAudiencia
                {
                    BloqueMusicalId = (int)cmbBloques.SelectedValue,
                    CancionId = cmbCanciones.SelectedValue is int cid ? cid : (int?)null,
                    NumeroMensajes = (int)numMensajes.Value,
                    Rating = (int)numRating.Value,
                    TipoReaccion = (TipoReaccion)cmbTipo.SelectedItem,
                    FechaHora = DateTime.Now
                };

                if (id == null)
                {
                    Program.ReaccionAudienciaService.Crear(reaccion);
                }
                else
                {
                    reaccion.Id = id.Value;
                    Program.ReaccionAudienciaService.Actualizar(reaccion);
                }

                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar:\n" + ex.Message);
            }
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
