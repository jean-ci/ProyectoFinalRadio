using ProyectoFinalRadio.Domain;
using ProyectoFinalRadio.Domain.Enums;
using ProyectoFinalRadio.Presentation;
using System;

namespace ProyectoFinalRadio.Services.Presentacion.Canciones
{
    public partial class FrmCancionEditar : Form
    {
        private int? _id;

        public FrmCancionEditar(int? id = null)
        {
            InitializeComponent();
            _id = id;

           
            numAnio.Minimum = 1900;
            numAnio.Maximum = DateTime.Now.Year;
            numAnio.Value = DateTime.Now.Year;

            CargarGeneros();

            if (_id != null)
                CargarDatos();
        }

        private void CargarGeneros()
        {
            cboGenero.DataSource = Enum.GetValues(typeof(GeneroMusical));
        }

        private void CargarDatos()
        {
            var c = Program.CancionService.ObtenerPorId(_id.Value);

            txtTitulo.Text = c.Titulo;
            txtArtista.Text = c.Artista;
            numAnio.Value = c.Anio;
            cboGenero.SelectedItem = c.Genero;
            txtDuracion.Text = c.Duracion.ToString(@"mm\:ss");
            numSufrimiento.Value = c.NivelSufrimiento;
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnGuardar_Click_1(object sender, EventArgs e)
        {
            try
            {
                var cancion = new Cancion
                {
                    Titulo = txtTitulo.Text,
                    Artista = txtArtista.Text,
                    Anio = (int)numAnio.Value,
                    Genero = (GeneroMusical)cboGenero.SelectedItem,
                    Duracion = TimeSpan.ParseExact(txtDuracion.Text, @"mm\:ss", null),
                    NivelSufrimiento = (int)numSufrimiento.Value
                };

                if (_id == null)
                    Program.CancionService.Crear(cancion);
                else
                {
                    cancion.Id = _id.Value;
                    Program.CancionService.Actualizar(cancion);
                }

                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error");
            }
        }
    }
}
