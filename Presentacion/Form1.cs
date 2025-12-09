using ProyectoFinalRadio.Services.Presentacion.Canciones;
using ProyectoFinalRadio.Presentacion.Programas;
using ProyectoFinalRadio.Presentacion.Bloques;
using ProyectoFinalRadio.Presentacion.Reportes;
using ProyectoFinalRadio.Presentacion.Reacciones;

namespace ProyectoFinalRadio;

public partial class Form1 : Form
{
    public Form1()
    {
        InitializeComponent();
    }


    private void cancionesToolStripMenuItem_Click(object sender, EventArgs e)
    {

        new FrmCancionesLista().ShowDialog();
    }

    private void programasToolStripMenuItem_Click(object sender, EventArgs e)
    {
        new FrmProgramasLista().ShowDialog();
    }

    private void bloquesMusicalesToolStripMenuItem_Click(object sender, EventArgs e)
    {
        new FrmBloquesLista().ShowDialog();
    }

    private void reportesToolStripMenuItem_Click(object sender, EventArgs e)
    {
        new FrmReportes().ShowDialog();
    }

    private void reaccionesToolStripMenuItem_Click(object sender, EventArgs e)
    {
        new FrmReaccionesListas().ShowDialog();
    }

    private void salirToolStripMenuItem_Click(object? sender,EventArgs e)
    {
        this.Close();
    }
}


