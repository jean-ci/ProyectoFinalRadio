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

namespace ProyectoFinalRadio.Presentacion.Bloques
{
    public partial class FrmBloqueEditar : Form
    {
        private int? id;

        //Constructor Normal (Para Lista General)
        public FrmBloqueEditar(int? id = null)
        {
            InitializeComponent();
            this.id = id;

            CargarProgramas();

            if (id != null)
                CargarDatos();
        }

        //Constructor para la creacion desde FrmBloquesDelPrograma
        public FrmBloqueEditar(int? id, int programaId)
        {
            InitializeComponent();
            this.id = id;

            CargarProgramas();

            //Selecciona el programa correcto
            cmbProgramas.SelectedValue = programaId;

            if (id != null)
                CargarDatos();
        }



        private void CargarProgramas()
        {
            var lista = Program.ProgramaRadioService.ObtenerTodos().ToList();

            cmbProgramas.DataSource = lista;
            cmbProgramas.DisplayMember = "Nombre";
            cmbProgramas.ValueMember = "Id";
        }

        private void CargarDatos()
        {
            var b = Program.BloqueMusicalService.ObtenerPorId(id.Value);

            if (b == null)
            {
                MessageBox.Show("El bloque no existe.");
                this.Close();
                return;
            }

            // Seleccionar programa en ComboBox
            if (Program.ProgramaRadioService.ObtenerPorId(b.ProgramaRadioId) != null)
            {
                cmbProgramas.SelectedValue = b.ProgramaRadioId;
            }
            else
            {
                MessageBox.Show("El programa asociado a este bloque ya no existe.");
            }

            // Fecha
            dtFecha.Value = b.Fecha;
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                // Validación básica
                if (cmbProgramas.SelectedValue == null)
                {
                    MessageBox.Show("Debe seleccionar un programa.");
                    return;
                }

                var bloque = new BloqueMusical
                {
                    ProgramaRadioId = (int)cmbProgramas.SelectedValue,
                    Fecha = dtFecha.Value
                };

                if (id == null)
                {
                    Program.BloqueMusicalService.Crear(bloque);
                }
                else
                {
                    bloque.Id = id.Value;
                    Program.BloqueMusicalService.Actualizar(bloque);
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
