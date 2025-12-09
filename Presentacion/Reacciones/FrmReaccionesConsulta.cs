using ProyectoFinalRadio.Domain;
using ProyectoFinalRadio.Presentation;
using ProyectoFinalRadio.Services.Interfaces;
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
    public partial class FrmReaccionesConsulta : Form
    {
        public FrmReaccionesConsulta()
        {
            InitializeComponent();
            ConfigurarLayout();
            CargarTipoConsulta();
            CargarProgramas();
        }

        // ---------------------- CONFIGURAR VISIBILIDAD ----------------------
        private void ConfigurarLayout()
        {
            cmbBloques.Visible = true;
            cmbCanciones.Visible = false;
        }

        private void CargarTipoConsulta()
        {
            cmbTipoConsulta.Items.Clear();
            cmbTipoConsulta.Items.Add("Por Bloque");
            cmbTipoConsulta.Items.Add("Por Canción");
            cmbTipoConsulta.SelectedIndex = 0;

            cmbTipoConsulta.SelectedIndexChanged += (s, e) =>
            {
                if (cmbTipoConsulta.SelectedIndex == 0)
                {
                    cmbBloques.Visible = true;
                    cmbCanciones.Visible = false;
                }
                else
                {
                    cmbBloques.Visible = true;
                    cmbCanciones.Visible = true;
                }
            };
        }

        // ---------------------- CARGA DE PROGRAMAS ----------------------
        private void CargarProgramas()
        {
            cmbProgramas.DataSource = null;
            cmbProgramas.DataSource = Program.ProgramaRadioService.ObtenerTodos().ToList();
            cmbProgramas.DisplayMember = "Nombre";
            cmbProgramas.ValueMember = "Id";

            cmbProgramas.SelectedIndexChanged += (s, e) => CargarBloques();
            CargarBloques();
        }

        // ---------------------- CARGA DE BLOQUES ----------------------
        private void CargarBloques()
        {
            if (cmbProgramas.SelectedValue == null) return;

            int programaId = (int)cmbProgramas.SelectedValue;

            var lista = Program.BloqueMusicalService.ObtenerTodos()
                .Where(b => b.ProgramaRadioId == programaId)
                .ToList();

            cmbBloques.DataSource = null;
            cmbBloques.DataSource = lista;
            cmbBloques.DisplayMember = "Fecha";
            cmbBloques.ValueMember = "Id";

            if (cmbTipoConsulta.SelectedItem!.ToString() == "Por Canción")
                CargarCanciones();
        }

        // ---------------------- CARGA DE CANCIONES ----------------------
        private void CargarCanciones()
        {
            if (cmbBloques.SelectedValue == null) return;

            int bloqueId = (int)cmbBloques.SelectedValue;

            var canciones = Program.BloqueCancionService.ObtenerPorBloque(bloqueId)
                .Select(bc => Program.CancionService.ObtenerPorId(bc.CancionId))
                .Where(c => c != null)
                .ToList();

            cmbCanciones.DataSource = null;
            cmbCanciones.DataSource = canciones;
            cmbCanciones.DisplayMember = "Titulo";
            cmbCanciones.ValueMember = "Id";
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            dgvReacciones.DataSource = null;

            if (cmbTipoConsulta.SelectedItem!.ToString() == "Por Bloque")
                BuscarPorBloque();
            else
                BuscarPorCancion();
        }

        private void BuscarPorBloque()
        {
            if (cmbBloques.SelectedValue == null) return;

            int bloqueId = (int)cmbBloques.SelectedValue;

            var lista = Program.ReaccionAudienciaService.ObtenerPorBloque(bloqueId)
                .Select(r => new
                {
                    r.Id,
                    Bloque = r.BloqueMusicalId,
                    Cancion = r.CancionId != null ? Program.CancionService.ObtenerPorId(r.CancionId.Value)?.Titulo : "(General)",
                    r.TipoReaccion,
                    r.NumeroMensajes,
                    r.Rating,
                    Fecha = r.FechaHora
                })
                .ToList();

            dgvReacciones.DataSource = lista;
        }

        private void BuscarPorCancion()
        {
            if (cmbCanciones.SelectedValue == null) return;

            int cancionId = (int)cmbCanciones.SelectedValue;

            var lista = Program.ReaccionAudienciaService.ObtenerPorCancion(cancionId)
                .Select(r => new
                {
                    r.Id,
                    Bloque = r.BloqueMusicalId,
                    Cancion = Program.CancionService.ObtenerPorId(r.CancionId!.Value)?.Titulo,
                    r.TipoReaccion,
                    r.NumeroMensajes,
                    r.Rating,
                    Fecha = r.FechaHora
                })
                .ToList();

            dgvReacciones.DataSource = lista;
        }
    }
}

