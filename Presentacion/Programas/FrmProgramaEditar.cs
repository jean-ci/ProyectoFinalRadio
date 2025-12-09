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
    public partial class FrmProgramaEditar : Form
    {
        private int? id;

        public FrmProgramaEditar(int? id = null)
        {
            InitializeComponent();
            this.id = id;

            CargarDias();

            if (id != null)
                CargarDatos();
        }

        private void CargarDias()
        {
            clbDias.Items.Add("Lunes");
            clbDias.Items.Add("Martes");
            clbDias.Items.Add("Miércoles");
            clbDias.Items.Add("Jueves");
            clbDias.Items.Add("Viernes");
            clbDias.Items.Add("Sábado");
            clbDias.Items.Add("Domingo");
        }

        private void CargarDatos()
        {
            var p = Program.ProgramaRadioService.ObtenerPorId(id.Value);

            txtNombre.Text = p.Nombre;
            dtInicio.Value = DateTime.Today + p.HoraInicio;
            dtFin.Value = DateTime.Today + p.HoraFin;
            txtLocutor.Text = p.LocutorResponsable;

            foreach (var dia in p.DiasEmision)
            {
                int index = clbDias.Items.IndexOf(dia);
                if (index >= 0) clbDias.SetItemChecked(index, true);
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                var dias = clbDias.CheckedItems.Cast<string>().ToList();

                var programa = new ProgramaRadio
                {
                    Nombre = txtNombre.Text,
                    HoraInicio = dtInicio.Value.TimeOfDay,
                    HoraFin = dtFin.Value.TimeOfDay,
                    LocutorResponsable = txtLocutor.Text,
                    DiasEmision = dias
                };

                if (id == null)
                    Program.ProgramaRadioService.Crear(programa);
                else
                {
                    programa.Id = id.Value;
                    Program.ProgramaRadioService.Actualizar(programa);
                }

                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error");
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

