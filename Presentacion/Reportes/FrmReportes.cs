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

namespace ProyectoFinalRadio.Presentacion.Reportes
{
    public partial class FrmReportes : Form
    {
        public FrmReportes()
        {
            InitializeComponent();
        }

        private void FrmReportes_Load(object sender, EventArgs e)
        {
            cmbReportes.Items.Clear();

            cmbReportes.Items.Add("Programas con duración");
            cmbReportes.Items.Add("Rating promedio por programa");
            cmbReportes.Items.Add("Canciones más populares");
            cmbReportes.Items.Add("Actividad del público por día");

            cmbReportes.SelectedIndex = 0;
        }

        private void btnGenerar_Click(object sender, EventArgs e)
        {
            dgvDatos.DataSource = null;
            lblInfoPrograma.Text = "";

            if (cmbReportes.SelectedItem == null)
            {
                MessageBox.Show("Debe seleccionar un tipo de reporte.");
                return;
            }

            switch (cmbReportes.SelectedItem.ToString())
            {
                case "Programas con duración":
                    MostrarDuracionProgramas();
                    break;

                case "Rating promedio por programa":
                    dgvDatos.DataSource = Program.ReportesSqlService
                                                   .GetPromedioRatingPorPrograma();
                    lblInfoPrograma.Text = "Promedio de rating basado en las reacciones registradas.";
                    break;

                case "Canciones más populares":
                    dgvDatos.DataSource = Program.ReportesSqlService
                                                   .GetTop5CancionesUltimoMes();
                    lblInfoPrograma.Text = "Top 5 canciones más usadas en bloques durante el último mes.";
                    break;

                case "Actividad del público por día":
                    dgvDatos.DataSource = Program.ReportesSqlService
                                   .GetActividadPorDia();
                    lblInfoPrograma.Text = "Cantidad de reacciones registradas por día.";
                    break;
            }

            dgvDatos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void MostrarDuracionProgramas()
        {
            var lista = Program.ProgramaRadioService.ObtenerTodos()
        .Select(p => new
        {
            p.Nombre,
            p.HoraInicio,
            p.HoraFin,
            Duración = Program.ProgramaRadioService.CalcularDuracion(p.HoraInicio, p.HoraFin).ToString(@"hh\:mm")
        })
        .ToList();

            dgvDatos.DataSource = lista;
            lblInfoPrograma.Text = "Duración mostrada en formato HH:mm";
        }
        private void btnVolver_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
